using System;
using System.Collections.Generic;
using System.IO;
using XI.Map;
using XI.Persistence;
using XI.Script;

namespace XI.Zone
{
    // NPC interaction: GP_CLI_COMMAND_ACTION Talk runs the NPC's onTrigger through InteractionGlobal (the existing
    // scripts/ tree on the embedded LuaJIT), the script starts events, and GP_CLI_COMMAND_EVENTEND feeds the client's
    // answers back to onEventUpdate / onEventFinish (CCharEntity's event queue and luautils' event entry points).
    public sealed partial class ZoneHost
    {
        private const ushort SpellGeoRegen = 798, SpellGeoGravity = 827;

        private ScriptEngine scripts_;
        private LuaState lua_;

        // the session each loaded char is on, for bindings that push packets
        private readonly Dictionary<CharData, MapSession> charSessions_ = new Dictionary<CharData, MapSession>();

        private const byte AnimationEvent = 4, AnimationOpenDoor = 8, AnimationCloseDoor = 9;
        private const ushort MsgEventSkipped = 117;

        // the cutover seam (quest rework C4): while scripts/globals/roe.lua is in the engine's scripts folder the Lua
        // runs; absent, C# does. A record at a lua-at runs from a temp tree that holds the file, so it records on Lua
        public bool RoeOnLua { get; private set; }

        // luautils::init's part after the engine is up: the C# bindings, then the global scripts and InteractionGlobal
        public void InitScripts(ScriptEngine scripts)
        {
            RoeOnLua = File.Exists(Path.Combine(scripts.ScriptsDir, "globals", "roe.lua"));
            scripts_ = scripts;
            lua_ = scripts.Lua;
            scripts.LuaInit();
            scripts.SettingsInit();
            scripts.LuautilsInit();
            RegisterBindings();
            scripts.OnRoeParseRecords = ParseRoeRecords;
            scripts.OnRoeParseTimed = ParseRoeTimedSchedule;

            var zones = new List<ScriptZone>();
            var r = Exec("SELECT zoneid, name FROM zone_settings ORDER BY zoneid");
            while (r != null && r.Next())
            {
                string name = r.Get<string>("name");
                zones.Add(new ScriptZone { Id = r.Get<ushort>("zoneid"), Name = name, DataFolders = { ZoneInfo.FolderName(name) } });
                zoneNameOf_[r.Get<ushort>("zoneid")] = name;
            }
            zoneNamesRead_ = true;
            scripts.LoadGlobalScripts(zones);
            if (!RoeOnLua) InstallRoe();
            // quest rework C5 K1: the Lua globals the Lua no longer defines get their C# bodies
            // (ZoneHost.LuaGlobalPorts.cs)
            InstallLuaGlobalPorts();
            // luautils.cpp:569-576: the Lua modules init.txt lists, before the containers (platform round P11)
            LoadLuaModules();
            if (loader_ != null)
            {
                loader_.Progress.Registry = BuildQuestKeyRegistry();
                log_($"quests: {loader_.Progress.Registry.Count} quest keys");
            }
            // zoneutils::GetManagedZones: the zones this process serves (its loaded zones, or under --lazy the managed ones)
            var managed = (HashSet<ushort>)ZonesAssignedToThisProcess();
            scripts.InitInteractionGlobal(zones.FindAll(z => managed.Contains((ushort)z.Id)));
            // the xi.cs.quest calls of the real NPC scripts against the registered NPC-call quests
            NpcCallProblems.Clear();
            NpcCallProblems.AddRange(ValidateNpcCallsGuarded(scripts.ScriptsDir, narrow: true));
            RegisterTrialListeners();
            LoadExpTables();
            log_($"lua: {scripts.ScriptsLoaded} global scripts, {scripts.LoadErrors} load errors, {lua_.MemoryKb} KB");
        }

        // itemutils::Initialize: the Magian trial listeners loaded after the items (xi.magian.registerTrialListeners puts
        // xi.magian.onItemEquip / onItemUnequip on xi.items[name] of every kill / experience / weapon skill trial's
        // item). LoadItemList has loaded each item's scripts/items/{name}.lua (update_if_empty) before; the host loads
        // an item's script the first time it is used, so the scripts of those trials' items are loaded here first and
        // keep their own functions under the listeners as in the C++
        private void RegisterTrialListeners()
        {
            int top = lua_.Top;
            try
            {
                lua_.GetPath("xi.magian.trials");
                var itemIds = new List<ushort>();
                if (lua_.IsTable(-1))
                {
                    int trials = lua_.Top;
                    lua_.PushNil();
                    while (lua_.Next(trials))
                    {
                        if (lua_.IsTable(-1))
                        {
                            bool listener = false;
                            foreach (var key in new[] { "defeatMob", "gainExp", "useWeaponskill" })
                            {
                                lua_.GetField(-1, key);
                                listener |= lua_.ToBoolean(-1);
                                lua_.Pop(1);
                            }
                            lua_.GetField(-1, "requiredItem");
                            if (listener && lua_.IsTable(-1))
                            {
                                lua_.GetField(-1, "itemId");
                                if (lua_.IsNumber(-1)) itemIds.Add((ushort)(long)lua_.ToNumber(-1));
                                lua_.Pop(1);
                            }
                            lua_.Pop(1);
                        }
                        lua_.Pop(1);
                    }
                }
                lua_.SetTop(top);
                foreach (var id in itemIds)
                    if (LookupItem(id)?.Name is { } name && itemScripts_.Add($"./scripts/items/{name}.lua"))
                        scripts_.LoadLuaObjectFromFile($"./scripts/items/{name}.lua");

                lua_.GetPath("xi.magian.registerTrialListeners");
                if (!lua_.IsFunction(-1))
                {
                    log_("xi.magians.registerTrialListeners not valid!");
                    return;
                }
                lua_.Call(0, 0);
            }
            catch (LuaException e)
            {
                log_($"lua: xi.magian.registerTrialListeners: {e.Message}");
            }
            finally
            {
                lua_.SetTop(top);
            }
        }

        // luautils::OnEntityLoad for the zone's NPCs, and the zone's own script
        private void LoadZoneScripts(string zoneName)
        {
            if (scripts_ == null || zoneName == "") return;
            string dir = Path.Combine(scripts_.ScriptsDir, "zones", zoneName, "npcs");
            if (Directory.Exists(dir))
            {
                foreach (var file in Directory.GetFiles(dir, "*.lua"))
                    scripts_.LoadLuaObjectFromFile($"./scripts/zones/{zoneName}/npcs/{Path.GetFileName(file)}");
            }
            scripts_.LoadLuaObjectFromFile($"./scripts/zones/{zoneName}/Zone.lua");
        }

        private MapSession SessionOf(CharData c) => charSessions_.TryGetValue(c, out var s) ? s : null;

        private void PushTo(CharData c, BasicPacket p) => SessionOf(c)?.PacketList.AddLast(p);

        // every char in the zone that has the NPC spawned sees its update
        private void BroadcastNpcUpdate(NpcEntity n, byte updatemask)
        {
            foreach (var (c, s) in charSessions_)
                if (c.SpawnNpcList.Contains(n.Id)) UpdateEntityPacket(s, n, EntityUpdate.Update, updatemask);
        }

        // ReportErrorToPlayer is gated on the GM level; the log always gets it
        private void ScriptError(string where, LuaException e) => log_($"lua: {where}: {e.Message}");

        // ---- GP_CLI_COMMAND_ACTION -----------------------------------------------------------------------------------
        // Talk, Attack, AttackOff, ChangeTarget, Help, SendResRdy, Blockaid, Fish, CastMagic, Weaponskill, Shoot,
        // JobAbility, the death menu's Home Point, the raise and tractor menus, Assist, Mount, Dismount and ChocoboDig
        // (ZoneHost.Mounts.cs) and a Monipulator's MonsterSkill (ZoneHost.Monstrosity.cs)

        private const ushort MsgStdCannotUseCommandAtTheMoment = 142, MsgStdBlockaidActivated = 221, MsgStdBlockaidCanceled = 222,
                             MsgStdBlockaidCurrentlyActive = 223, MsgStdBlockaidCurrentlyInactive = 224;

        private void OnAction(MapSession s, CharData c, BasicPacket p)
        {
            var actionId = (ActionId)BitConverter.ToUInt16(p.Buffer, C2sAction.OffActionID);
            // a jailed char's controller calls go nowhere
            if (c.NoController && actionId is ActionId.Attack or ActionId.CastMagic or ActionId.Weaponskill or ActionId.Shoot or
                    ActionId.JobAbility or ActionId.AttackOff or ActionId.ChangeTarget)
                return;
            switch (actionId)
            {
                case ActionId.Talk:
                    OnTalk(s, c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex));
                    break;
                case ActionId.Attack:
                    if (c.StatusEffects.HasStatusEffect(EffectId.Mounted)) c.StatusEffects.DelStatusEffectSilent(EffectId.Mounted);
                    Engage(c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex));
                    break;
                case ActionId.CastMagic:
                {
                    var castTarget = AbilityEntityByTargId(c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex));
                    ushort castSpellId = (ushort)C2sAction.GetSpellId(p.Buffer);
                    PlayerCast(c, castTarget, castSpellId);
                    // a Geo- spell's luopan goes at the target plus the packet's offset (each axis within 19 yalms; the
                    // packet's x / z / y fill x / y / z, as in C++); reset first so no other spell reuses it
                    if (castSpellId >= SpellGeoRegen && castSpellId <= SpellGeoGravity)
                    {
                        (c.ActionOffsetX, c.ActionOffsetY, c.ActionOffsetZ) = (0, 0, 0);
                        if (castTarget != null)
                        {
                            c.ActionOffsetX = castTarget.X + Math.Clamp(C2sAction.GetPosX(p.Buffer), -19.0f, 19.0f);
                            c.ActionOffsetY = castTarget.Y + Math.Clamp(C2sAction.GetPosZ(p.Buffer), -19.0f, 19.0f);
                            c.ActionOffsetZ = castTarget.Z + Math.Clamp(C2sAction.GetPosY(p.Buffer), -19.0f, 19.0f);
                        }
                    }
                    break;
                }
                case ActionId.Weaponskill:
                    OnWeaponSkillAction(s, c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex), (ushort)C2sAction.GetSkillId(p.Buffer));
                    break;
                case ActionId.MonsterSkill:
                    MonsterSkillAction(c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex), (ushort)C2sAction.GetSkillId(p.Buffer));
                    break;
                case ActionId.Shoot:
                    RangedAttack(s, c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex));
                    break;
                case ActionId.JobAbility:
                    OnJobAbilityAction(s, c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex), (ushort)C2sAction.GetSkillId(p.Buffer));
                    break;
                case ActionId.AttackOff:
                    Disengage(c);
                    break;
                case ActionId.ChangeTarget:
                    ChangeTarget(c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex));
                    break;
                case ActionId.Help:
                    // FFXIclopedia: a Monipulator cannot call for help
                    if (c.Monstrosity == null) CallForHelp(s, c);
                    break;
                case ActionId.Fish:
                    if (c.MoghouseId != 0)
                    {
                        log_($"GP_CLI_COMMAND_ACTION: Player {c.Name} trying to fish in Mog House");
                        Push(s, EventPackets.Eventucoff(c, EventucoffMode.Fishing));
                        return;
                    }
                    StartFishing(s, c);
                    break;
                case ActionId.Mount:
                    OnMount(s, c, C2sAction.GetMountId(p.Buffer));
                    break;
                case ActionId.Dismount:
                    OnDismount(c);
                    break;
                case ActionId.ChocoboDig:
                    OnChocoboDig(s, c);
                    break;
                case ActionId.SendResRdy:
                    // a mog house spawns its conditional NPCs; elsewhere the NPCs (and the PCs, the requestedInfoSync),
                    // the mobs, the pets and the trusts
                    if (c.MoghouseId == 0)
                    {
                        SpawnNpcs(s, c);
                        SpawnMobs(s, c);
                        SpawnPets(s, c);
                        SpawnTrusts(s, c);
                        SpawnPcs(s, c);
                    }
                    else SpawnConditionalNpcs(s, c);
                    break;
                case ActionId.Blockaid:
                    OnBlockaid(s, c, (BlockaidStatus)BitConverter.ToUInt32(p.Buffer, C2sAction.OffUnion + ActionBufMenu.OffStatusId));
                    break;
                case ActionId.RaiseMenu:
                    OnRaiseMenu(c, C2sAction.GetHomepointMenuStatus(p.Buffer), NowMs());
                    break;
                case ActionId.TractorMenu:
                    OnTractorMenu(s, c, C2sAction.GetTractorMenuStatus(p.Buffer));
                    break;
                case ActionId.Assist:
                    AssistTarget(c, BitConverter.ToUInt16(p.Buffer, C2sAction.OffActIndex));
                    break;
                case ActionId.HomepointMenu:
                    if (c.Monstrosity != null)
                    {
                        MonstrosityDeathMenu(c, (byte)C2sAction.GetHomepointMenuStatus(p.Buffer));
                        break;
                    }
                    SetCharVar(c, "expLost", 0, 0);
                    c.RequestedWarp = WarpRequest.HomePoint;
                    break;
            }
        }

        // ACTIONID::Blockaid: refused while under ALLIED_TAGS
        private void OnBlockaid(MapSession s, CharData c, BlockaidStatus status)
        {
            if (c.StatusEffects.HasStatusEffect(EffectId.AlliedTags))
                Push(s, SystemMessage(MsgStdCannotUseCommandAtTheMoment));
            else if (status == BlockaidStatus.Disable && c.BlockingAid)
            {
                Push(s, SystemMessage(MsgStdBlockaidCanceled));
                c.BlockingAid = false;
            }
            else if (status == BlockaidStatus.Enable && !c.BlockingAid)
            {
                Push(s, SystemMessage(MsgStdBlockaidActivated));
                c.BlockingAid = true;
            }
            else if (status == BlockaidStatus.Toggle)
            {
                c.BlockingAid = !c.BlockingAid;
                Push(s, SystemMessage(c.BlockingAid ? MsgStdBlockaidCurrentlyActive : MsgStdBlockaidCurrentlyInactive));
            }
        }

        // the talk range of OnTalk: the NPC within 6 yalms of the char (the squared 3D distance 36 at most)
        internal const int TalkRange = 6;
        internal static bool InTalkRange(CharData c, NpcEntity npc)
        {
            float dx = npc.X - c.X, dy = npc.Y - c.Y, dz = npc.Z - c.Z;
            return dx * dx + dy * dy + dz * dz <= TalkRange * TalkRange;
        }

        // ACTIONID::Talk
        private void OnTalk(MapSession s, CharData c, ushort actIndex)
        {
            // talking to an NPC cancels /heal
            c.StatusEffects.DelStatusEffectSilent(EffectId.Healing);
            // talking to an NPC force disengages
            if (c.AttackTarget != null && !c.NoController) Disengage(c);
            // blocked states send a release: a costume, crafting, mounted, dead or fishing
            if (c.Costume != 0 || !Pv(c).BlockedBy(BlockedState.Crafting | BlockedState.Mounted | BlockedState.Dead | BlockedState.Fishing).Valid)
            {
                s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.Standard));
                return;
            }

            // Releasing a trust
            if (actIndex >= ZoneInfo.DynamicTargIdStart && ReleaseTrust(c, actIndex)) return;

            var zone = AreaOf(c);
            NpcEntity npc = null;
            foreach (var n in zone.Npcs)
            {
                if (n.TargId == actIndex)
                {
                    npc = n;
                    break;
                }
            }
            if (npc == null) return;
            // a Monipulator triggers nothing outside the Feretory, doors and levers included (FFXIclopedia, retail)
            if (c.Monstrosity != null && c.Zone != Monstrosity.ZoneFeretory)
            {
                s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.Standard));
                return;
            }
            if (npc.ContentDisabled)
            {
                s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.Standard));
                return;
            }

            // the moogles inside mog houses are the exception to the status check (the own mog house: a visitor gets no
            // response)
            if (InTalkRange(c, npc) && (npc.Status == NpcEntity.StatusNormal || c.MoghouseId == c.Id))
            {
                Trigger(c, npc);
                c.History[HistoryNpcInteractions]++;
            }

            if (!c.IsNpcLocked)
            {
                c.EventPreparation.Reset();
                s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.Standard));
            }
        }

        // CAIContainer::Trigger + CTriggerState: a door's script returns -1 and the door opens for 7s
        private void Trigger(CharData c, NpcEntity npc)
        {
            bool isDoor = OnTrigger(c, npc) == -1;
            TriggerListener(npc, "ON_TRIGGER", c, npc);
            NpcTriggered(npc);
            if (isDoor && npc.Animation == AnimationCloseDoor)
            {
                npc.Animation = AnimationOpenDoor;
                npc.DoorCloseAtMs = NowMs() + 7000;
                BroadcastNpcUpdate(npc, EntityUpdatePacket.UpdateHp);
            }
        }

        // luautils::OnTrigger
        private int OnTrigger(CharData c, NpcEntity npc)
        {
            if (lua_ == null) return 0;
            string zone = AreaOf(c).Name;
            string file = $"./scripts/zones/{zone}/npcs/{npc.Name}.lua";
            c.EventPreparation.TargetEntity = npc;
            c.EventPreparation.ScriptFile = file;

            int top = lua_.Top;
            var outerNpc = c.InteractionNpc;
            c.InteractionNpc = npc;
            try
            {
                lua_.GetPath("InteractionGlobal.onTrigger");
                lua_.PushObject(c);
                lua_.PushObject(npc);
                scripts_.PushFileFunction(file, "onTrigger");
                lua_.Call(3, 1);
                return lua_.IsNumber(-1) ? (int)lua_.ToIntegral(-1) : 0;
            }
            catch (LuaException e)
            {
                ScriptError("onTrigger", e);
                return -1;
            }
            finally
            {
                lua_.SetTop(top);
                c.InteractionNpc = outerNpc;
            }
        }

        // the door swings shut again
        private void TickDoors()
        {
            long now = NowMs();
            foreach (var (_, z) in zones_)
            {
                foreach (var n in z.Info.Npcs)
                {
                    if (n.DoorCloseAtMs == 0 || now <= n.DoorCloseAtMs) continue;
                    n.DoorCloseAtMs = 0;
                    n.Animation = AnimationCloseDoor;
                    BroadcastNpcUpdate(n, EntityUpdatePacket.UpdateHp);
                }
            }
        }

        // ---- GP_CLI_COMMAND_EVENTEND -------------------------------------------------------------------------------

        private void OnEventEnd(MapSession s, CharData c, BasicPacket p)
        {
            uint endPara = BitConverter.ToUInt32(p.Buffer, 0x08);
            ushort mode = BitConverter.ToUInt16(p.Buffer, 0x0E);
            ushort eventId = BitConverter.ToUInt16(p.Buffer, 0x12);
            if (mode > 1 || !c.IsInEvent || c.CurrentEvent.EventId != eventId)
            {
                log_($"zone: {c.Name} sent event end {eventId} mode {mode} outside that event");
                return;
            }

            uint result = c.CurrentEvent.Option != 0 ? (uint)c.CurrentEvent.Option : endPara;
            log_($"event: {c.Name} {(mode == 1 ? "update" : "end")} {eventId} result {result}");
            if (mode == 1)
            {
                // an optional cutscene's chosen option locks the char
                if (result != uint.MaxValue && c.CurrentEvent.HasCutsceneOption((int)result))
                {
                    c.Locked = true;
                    c.CurrentEvent.CanSkip = false;
                }
                OnEventUpdate(c, eventId, result);
            }
            else
            {
                // a finish run as the event started (RD1 M3): only its messages are left (retail: before the 0x052)
                if (c.CurrentEvent.FinishedEarly) EndEarlyFinishedEvent(c);
                else OnEventFinish(c, eventId, result);
                // a finish that zones the char (below): a level up in it sends nothing, the zone-in resends it all (as
                // the 0x00C's reset)
                bool zoning = ZoneChangePending(s, c);
                if (zoning)
                {
                    c.LevelUpSetPending = false;
                    c.LevelUpJobInfoSent = false;
                    c.LevelUpMaskDeferred = false;
                    c.LevelUpSetForTags = c.LevelUpCommandSent = false;
                    // the RoE packets as well: none of retail's 294 zoning finishes sends a 0x110 / 0x111 / 0x112
                    // before the 0x00B (the zone-in's set carries them)
                    c.StatusMenusDue = c.RoeUnityDue = c.RoeActiveDue = c.RoeLogsDue = false;
                }
                // retail: a level-up in the finish sends its 0x01B before the release, the rest of its set after
                // (retailtap-20261129-132023 13:23:47: the record's exp lines, the 0x01B, the 0x052, then the status
                // menus ...; 15:09:28: 690, 707, 8, the 0x01B, the 0x052). Before EndCurrentEvent: a next event it
                // starts comes after, as after the C++'s job packets, pushed in the level up
                if (c.LevelUpSetPending && !c.LevelUpJobInfoSent)
                {
                    PushTo(c, GameOkPackets.JobInfo(c, UnixNow()));
                    c.LevelUpJobInfoSent = true;
                }
                // reset if this event did not start another one
                if (c.CurrentEvent.EventId == eventId) EndCurrentEvent(s, c);
                // retail: a finish that zones the char (a setPos to another zone, a home point or survival guide
                // teleport, a mog house exit) ends with the zone change: no release, no deferred key item table, log
                // page or status menus (the zone-in sends them all) and no 0x037 (SendUpdateMask); what the finish
                // sent goes (a fee's 0x01E / 0x01D, a message). 293 of the 294 zoning finishes in the captures of
                // 2026-11-13 to 2026-12-08 (retailtap-20261113-045236 05:15:10 cs 8704: 0x01E, 0x01D x2, 0x00B;
                // -20261115-160607 16:35:16 cs 22, a zone-in cutscene's: 0x00B alone); the C++ sends the release
                if (zoning)
                {
                    RestoreNpcTradePreview(c);
                    c.DeferredLog.Clear();
                    c.ReleaseOwed = true;
                    return;
                }
            }
            s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.EventRecvPending));
            if (mode == 0 && IsConquestGuardMenu(eventId) && endPara != MenuLeft)
            {
                // the map's 0x05E stands for a deferred one (one 0x05E after a CP purchase in retail too)
                c.DeferredLog.Conquest = false;
                SendConquestMap(s, c);
            }
            FlushDeferredState(c); // retail: 0x055/0x056/0x05E/status state packets follow the 0x052 release, folded
        }

        // a zone change the zone tick takes: a setPos's to another zone (or a mog house), a warp's
        private bool ZoneChangePending(MapSession s, CharData c) =>
            zoneChanges_.ContainsKey(s) || c.RequestedWarp != WarpRequest.None;

        // a zoning finish's held release, when its zone change is given up (a warp refused at the player cap, the
        // destination closed): the client still waits for it (the C++ sent it with the finish)
        private void PayOwedRelease(MapSession s, CharData c)
        {
            if (!c.ReleaseOwed) return;
            c.ReleaseOwed = false;
            s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.EventRecvPending));
        }

        // Retail sends the conquest and campaign maps, as it answers a 0x05A (0x05E, CAMPAIGN half 0, COLONIZATION,
        // then half 13), right after the release of a conquest guard's menu, unasked: 39 of the 40 guard menus closed
        // in the RetailTap captures of 2026-11-13 to 2026-11-29 (events 32758, 32759 and 32763; options 0, 1, 2,
        // eight supply-run starts 0x10005-0x10013 and a CP purchase 0x8027), all but the one the client left with
        // 0x40000000 (retailtap-20261121-184455 19:12:24).
        // The C++ sends them only on 0x05A. Events 32758-32763 are xi.conquest's overseer menus (every guardEvent in
        // scripts/zones/*/npcs); 32760 and 32761 are not in a capture and are taken to behave as the others [A];
        // 32762, in a later one, does (retailtap-20261208-062318 06:46:16, a Signet).
        private static bool IsConquestGuardMenu(ushort eventId) => eventId >= 32758 && eventId <= 32763;

        // the option a menu returns when the client leaves it any other way than by a choice (event_storage.lua)
        private const uint MenuLeft = 0x40000000;

        // ---- GP_CLI_COMMAND_EVENTENDXZY -----------------------------------------------------------------------------
        // An event update that carries a position (a telepoint warp and the like). The script's onEventUpdate
        // returning 1 (the default) moves the char there, unless it set the noPosUpdate local var; the client's pending
        // position is cleared either way. A living pet is put where the char is, disengages and loses all enmity.

        private const byte PosModeNormal = 0, PosModeEvent = 1, PosModeClear = 2;

        private void OnEventEndXzy(MapSession s, CharData c, BasicPacket p)
        {
            uint result = BitConverter.ToUInt32(p.Buffer, 20);
            ushort eventId = BitConverter.ToUInt16(p.Buffer, 26);

            log_($"event: {c.Name} update {eventId} result {result} (with a position)");
            int updateResult = OnEventUpdate(c, eventId, result);
            bool updatePosition = c.LocalVars.GetValueOrDefault("noPosUpdate") == 0 && updateResult == 1;
            c.LocalVars["noPosUpdate"] = 0;

            if (updatePosition)
            {
                // GP_SERV_COMMAND_WPOS2 (EVENT) moves the char before it is written
                c.X = BitConverter.ToSingle(p.Buffer, 4);
                c.Y = BitConverter.ToSingle(p.Buffer, 8);
                c.Z = BitConverter.ToSingle(p.Buffer, 12);
                c.Rotation = p.Buffer[31];
                s.PacketList.AddLast(Wpos2(c, PosModeEvent));
                s.PacketList.AddLast(Wpos(c));
            }
            else
            {
                s.PacketList.AddLast(Wpos2(c, PosModeClear));
            }
            // a living pet goes with the char and disengages, and the mobs hating it (its notoriety) forget it
            if (c.PPet is MobEntity pet && pet.IsAlive && !pet.IsDead)
            {
                pet.X = c.X;
                pet.Y = c.Y;
                pet.Z = c.Z;
                pet.Rotation = c.Rotation;
                if (pet.Engaged) MobDisengage(pet, NowMs());
                foreach (var mob in pet.Notoriety) mob.Enmity.Clear(pet.Id);
            }
            s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.EventRecvPending));
            FlushDeferredState(c); // retail: 0x055/0x056/0x05E/status state packets follow the 0x052 release, folded
        }

        // ---- GP_CLI_COMMAND_PASSWARDS ------------------------------------------------------------------------------
        // An event that asked for typed input (a password): the string goes to onEventUpdate in place of the result.

        private void OnPasswards(MapSession s, CharData c, BasicPacket p)
        {
            var span = p.Buffer.AsSpan(12, 16);
            int len = span.IndexOf((byte)0);
            var input = span.Slice(0, len < 0 ? 16 : len).ToArray();

            log_($"event: {c.Name} update {c.CurrentEvent.EventId} string {System.Text.Encoding.Latin1.GetString(input)}");
            RunEventScript(c, "onEventUpdate", (ushort)c.CurrentEvent.EventId, () => lua_.PushBytes(input));
            s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.EventRecvPending));
            FlushDeferredState(c); // retail: 0x055/0x056/0x05E/status state packets follow the 0x052 release, folded
            s.PacketList.AddLast(EventPackets.Eventucoff(c, EventucoffMode.CancelInput));
        }

        // LoadEventScript: the event's script, else (in an instance) the instance's script
        // (./scripts/zones/{the instance's zone}/instances/{its name}), else the zone's. An event an instance's own script
        // starts outside any interaction (onInstanceComplete's exit event) has no script file of its own, so the
        // instance's onEventFinish answers it
        private void PushEventFunction(CharData c, string name)
        {
            scripts_.PushFileFunction(c.CurrentEvent.ScriptFile, name);
            if (!lua_.IsNil(-1)) return;
            lua_.Pop(1);
            if (c.Instance is { } run)
            {
                scripts_.PushFileFunction($"./scripts/zones/{run.Data.ZoneName}/instances/{run.Data.Name}", name);
                if (!lua_.IsNil(-1)) return;
                lua_.Pop(1);
            }
            scripts_.PushFileFunction($"./scripts/zones/{AreaOf(c).Name}/Zone.lua", name);
        }

        // luautils::OnEventUpdate / OnEventFinish: the event is what eventPreparation points at while the script runs
        private int RunEventScript(CharData c, string entry, ushort eventId, uint result) =>
            RunEventScript(c, entry, eventId, () => lua_.Push((double)result));

        private int RunEventScript(CharData c, string entry, ushort eventId, Action pushResult)
        {
            if (lua_ == null) return 0;
            var previous = c.EventPreparation;
            c.EventPreparation = c.CurrentEvent;
            int top = lua_.Top;
            var outerNpc = c.InteractionNpc;
            c.InteractionNpc = c.CurrentEvent.TargetEntity as NpcEntity;
            try
            {
                lua_.GetPath("InteractionGlobal." + entry);
                lua_.PushObject(c);
                lua_.Push((double)eventId);
                pushResult();
                lua_.PushObject(c.CurrentEvent.TargetEntity);
                PushEventFunction(c, entry);
                lua_.Call(5, 1);
                return lua_.IsNumber(-1) ? (int)lua_.ToIntegral(-1) : (entry == "onEventUpdate" ? 1 : 0);
            }
            catch (LuaException e)
            {
                ScriptError(entry, e);
                return -1;
            }
            finally
            {
                lua_.SetTop(top);
                c.EventPreparation = previous;
                c.InteractionNpc = outerNpc;
            }
        }

        private int OnEventUpdate(CharData c, ushort eventId, uint result) => RunEventScript(c, "onEventUpdate", eventId, result);

        private int OnEventFinish(CharData c, ushort eventId, uint result)
        {
            if (c.CurrentEvent.TargetEntity != null) LocalVars(c.CurrentEvent.TargetEntity).Remove("pauseNPCPathing");
            // the C# quests' finish handlers this dispatch runs (RunHandler counts them; carry-harness-2): one quest
            // running two (two of its states both matching, the second once the first changed the status) is logged
            var outer = OpenFinishDispatch();
            try
            {
                return RunEventScript(c, "onEventFinish", eventId, result);
            }
            finally
            {
                CloseFinishDispatch(eventId, outer);
            }
        }

        // a finish dispatch opened: the one open before it (its tally and whether one was open), to put back at its
        // close. The new dispatch's tally is made by RunHandler at its first C# finish handler, so a dispatch that runs none
        // allocates nothing
        private (Dictionary<string, List<string>> Runs, bool Open) OpenFinishDispatch()
        {
            var outer = (finishRuns_, finishOpen_);
            finishRuns_ = null;
            finishOpen_ = true;
            return outer;
        }

        // the dispatch closed: the outer one's state back first, then a line for each quest that ran two finish
        // handlers or more in it
        private void CloseFinishDispatch(int eventId, (Dictionary<string, List<string>> Runs, bool Open) outer)
        {
            var runs = finishRuns_;
            (finishRuns_, finishOpen_) = outer;
            if (runs == null) return;
            foreach (var (key, labels) in runs)
                if (labels.Count > 1) log_(DoubleFinishLine(key, eventId, labels));
        }

        // a finish dispatch around run, as OnEventFinish opens one (a test entry: QuestScripts.Live's nested dispatch)
        internal void FinishDispatchForTest(int eventId, Action run)
        {
            var outer = OpenFinishDispatch();
            try
            {
                run();
            }
            finally
            {
                CloseFinishDispatch(eventId, outer);
            }
        }

        // ---- CCharEntity's event queue -----------------------------------------------------------------------------

        private void QueueEvent(MapSession s, CharData c, EventInfo e)
        {
            foreach (var queued in c.EventQueue)
            {
                if (queued.EventId == e.EventId)
                {
                    log_("zone: CCharEntity::queueEvent: Character attempted to start multiple of the same event.");
                    return;
                }
            }
            c.EventQueue.Add(e);
            TryStartNextEvent(s, c);
        }

        // the chars whose event started or ended in the tick: their 0x037 as their PostTick sends it
        private void FlushServerStatus()
        {
            List<(MapSession S, CharData C)> due = null;
            foreach (var (c, s) in charSessions_)
                // a level up held in an event: FlushLevelUpSets, right after, sends the mark with its set
                if (c.SendServerStatus && !(c.LevelUpSetPending && c.LevelUpMaskDeferred))
                    (due ??= new List<(MapSession, CharData)>()).Add((s, c));
            if (due != null) foreach (var (s, c) in due) SendUpdateMask(s, c);
        }

        // tryStartNextEvent's animation at an event's end: Chocobo for a chocobo or noble chocobo mount, Mount for any
        // other, Death for a dead char (no HP), else None. The C++'s isDead also holds for a char whose status is
        // Disappear (battle_entity.cpp 130-133), which a finish's setPos to another zone sets, so it gives Death at
        // every zoning finish (a 0x037 that clearPacketList drops before the zone change); ours sends none there
        // (SendUpdateMask: retail sends none), so the animation does not show
        private static byte AnimationAfterEvent(CharData c)
        {
            if (c.StatusEffects.GetStatusEffect(EffectId.Mounted) is { } mounted)
                return mounted.Power is MountUtils.MountChocobo or MountUtils.MountNobleChocobo
                    ? Anim.Chocobo : Anim.Mount;
            return StatusEffectContainer.IsDead(c) ? Anim.Death : AnimationNone;
        }

        private void TryStartNextEvent(MapSession s, CharData c)
        {
            if (c.IsInEvent) return;
            if (c.EventQueue.Count == 0)
            {
                // the next update flush's 0x037, with the animation the char goes back to: a mount's (the rental
                // chocobo NPCs add the Mounted effect at the finish, whose script leaves the animation to here
                // while in an event), the death's, else none (char_entity.cpp 3098-3122)
                SetEventAnimation(c, AnimationAfterEvent(c));
                return;
            }

            c.CurrentEvent = c.EventQueue[0];
            c.EventQueue.RemoveAt(0);
            c.EventPreparation = new EventInfo();
            if (c.Animation == AnimationHealing) c.StatusEffects.DelStatusEffect(EffectId.Healing);
            if (c.CurrentEvent.TargetEntity != null) LocalVars(c.CurrentEvent.TargetEntity)["pauseNPCPathing"] = 1;
            c.Locked = c.CurrentEvent.Type == EventType.Cutscene;
            // m_isPCHidden from the event's isHidden; a hidden one marks UPDATE_HP, so the update flush tells the
            // others (the 0x00D's HideFlag) and sends the 0x0DF (the C++; no retail capture has a hidden event start)
            c.PcHidden = c.CurrentEvent.IsHidden;
            if (c.PcHidden) c.UpdateMask |= CharStats.UpdateHp;

            var e = c.CurrentEvent;
            log_($"event: {c.Name} start {e.EventId} ({e.Type}) params [{string.Join(", ", e.Params)}]");
            // retail: an accepted trade's finish does its work before the event it starts (RD1 M3; FinishingAtStart),
            // else its items go before it (RD1 M2; the reply's TakingTrade)
            int mark = -1;
            bool marked = c.InOnTrade && c.TradeMarks.TryGetValue(e.EventId, out mark);
            bool early = marked && mark >= 0;
            var afterEvent = early ? FinishEventAtStart(s, c, e, mark) : null;
            if (marked && !early) PreviewNpcTrade(c);
            if (e.Strings.Count == 0)
                s.PacketList.AddLast(e.Params.Count > 0 || e.TextTable != -1 ? EventPackets.EventNum(c, e) : EventPackets.Event(c, e));
            else
                s.PacketList.AddLast(EventPackets.EventStr(c, e));
            // the early finish's spell lists, key items and log pages while the event plays (retail; the pages again
            // after the release, M1)
            if (early)
            {
                foreach (var p in afterEvent) s.PacketList.AddLast(p);
                PushProgressPages(c, c.DeferredLog);
            }
            SetEventAnimation(c, AnimationEvent);
        }

        // RD1 M3: the event's finish run now, with the option its trade reply gave (FinishingAtStart): what it writes
        // goes before the event packet, as retail's (retailtap-20261115-160607 16:17:09 The Amazin' Scorpio cs 484: the
        // gil and the stinger's 0x01E, then the 0x034, then the log pages); the 0x02A / 0x036 messages it sends are held
        // to its end (16:17:46: the GIL_OBTAINED 0x02A after the 0x05B, before the 0x052), and its messageName 0x027s
        // with them (no capture: a message, as the 0x02A; no marked finish sends one yet). A char dropped mid-cutscene
        // keeps it all, which is the point of the ruling (2026-12-07). The 0x0AA spell lists it sends go just after the
        // event packet (returned: retailtap-20261125-082153 08:48:25, a trust cipher at Gondebaud: the 0x034, then the
        // 0x0AA, the YOU_LEARNED_TRUST 0x02A at the end)
        private List<BasicPacket> FinishEventAtStart(MapSession s, CharData c, EventInfo e, int option)
        {
            c.TradeMarks[e.EventId] = -1; // once
            var before = s.PacketList.Last;
            e.FinishingEarly = true;
            try
            {
                OnEventFinish(c, (ushort)e.EventId, (uint)option);
            }
            finally
            {
                e.FinishingEarly = false;
            }
            e.FinishedEarly = true;
            // OnEventFinish lets the NPC walk again: it waits for the event's end
            if (e.TargetEntity != null) LocalVars(e.TargetEntity)["pauseNPCPathing"] = 1;
            var afterEvent = new List<BasicPacket>();
            for (var node = before == null ? s.PacketList.First : before.Next; node != null;)
            {
                var next = node.Next;
                ushort op = node.Value.GetOpcode();
                if (op == 0x027 || op == 0x02A || op == 0x036 || op == 0x0AA)
                {
                    (op == 0x0AA ? afterEvent : e.HeldMessages).Add(node.Value);
                    s.PacketList.Remove(node);
                }
                node = next;
            }
            return afterEvent;
        }

        // an event's update, string update or release asked by its finish while that finish runs at the event's start
        // (FinishEventAtStart): the event packet is not sent yet, so the client would get them before the event they act
        // on. Refused, with a script error line, so a golden replay of a trade whose marked finish does this fails (no
        // finish marked by FinishingAtStart / finishingAtStart may update or release its event)
        private bool RefusedInEarlyFinish(CharData c, string call)
        {
            if (!c.CurrentEvent.FinishingEarly) return false;
            log_($"lua: {call}: event {c.CurrentEvent.EventId}'s finish runs as the event starts (RD1 M3), before its " +
                 "event packet: refused");
            return true;
        }

        // the end (0x05B) of an event whose finish ran at its start: the held messages, nothing run again
        private void EndEarlyFinishedEvent(CharData c)
        {
            var e = c.CurrentEvent;
            if (e.TargetEntity != null) LocalVars(e.TargetEntity).Remove("pauseNPCPathing");
            foreach (var p in e.HeldMessages) PushTo(c, p);
            e.HeldMessages.Clear();
        }

        private void EndCurrentEvent(MapSession s, CharData c)
        {
            // an event whose finish ran at its start, ended some other way than its 0x05B (a skip, release()): its held
            // messages follow the 0x052 those queue first, not precede it as at the 0x05B
            if (c.CurrentEvent.FinishedEarly) EndEarlyFinishedEvent(c);
            c.CurrentEvent = new EventInfo();
            c.EventPreparation = new EventInfo();
            c.Locked = false;
            // m_isPCHidden cleared. The C++ tells the others at the 0x05B's UPDATE_HP, with a 0x0DF that retail does
            // not send at a hidden zone-in cutscene's end (the 33 in the captures: its 0x052, any pages, the 0x037
            // shown, no 0x0DF); ours sends the others the 0x00D's General block alone, merged with the end's position
            // update, at every end (a release() or a skip too, which in the C++ mark no UPDATE_HP and tell no one)
            if (c.PcHidden)
            {
                c.PcHidden = false;
                if (s.InZone) BroadcastCharUpdate(c, CharStats.UpdateHp);
            }
            TryStartNextEvent(s, c);
        }
    }
}
