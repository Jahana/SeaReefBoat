// The assault framework's hook-side functions, a line-for-line port of scripts/globals/assault/container.lua's
// xi.assault.checkRequirements, onInstanceCreatedCallback, onInstanceSetup, afterInstanceRegistration,
// onInstanceComplete and onInstanceFailure, and of loot.lua's canGetUnappraisedItem, pickUnappraisedItem and
// assaultChestTrigger (quest rework C5 A1). An AssaultScript's hooks call them (AssaultScript, InstanceAssault's
// methods). The entry functions the NPC and mob scripts call by name (onRunicTrigger, onAssaultUpdate, onEventFinish,
// instanceOnEventFinish, runeReleaseFinish, adjustMobLevel, onLockboxTrigger, hasOrders) stay Lua while any assault is
// a Lua file, and read the C# assault's content table (ZoneHost.AssaultScripts).
// Kept as the Lua has it: instance:getTimeLimit() / 60 is a Lua division, here an int one (the limit is the row's
// minutes times 60, so the quotient is whole and the same); content.npcs' NORMAL is xi.status.NORMAL set as an
// animation (setAnimation(xi.status.NORMAL), container.lua:339).
using System;
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults
{
    public static class AssaultFramework
    {
        // xi.status.NORMAL, xi.status.DISAPPEAR (scripts/enum/status.codegen.lua), xi.animation.OPEN_DOOR
        // (scripts/enum/animation.codegen.lua)
        public const int StatusNormal = 0;
        public const int StatusDisappear = 2;
        public const int AnimationOpenDoor = 8;
        // the zone IDs keys of the Rune of Release and the Ancient Lockbox (ID.npc.RUNE_OF_RELEASE, ANCIENT_LOCKBOX)
        public const string RuneOfRelease = "RUNE_OF_RELEASE";
        public const string AncientLockbox = "ANCIENT_LOCKBOX";

        // ---- Entry Prerequisites (container.lua:213-219) ----

        // xi.assault.checkRequirements(player, content)
        public static bool CheckRequirements(IBattlefieldPlayer player, AssaultData content) =>
            player.HasKeyItem(content.RequiredOrders) &&
            player.CurrentAssault == content.AssaultId &&
            player.CharVar("assaultEntered") == 0 &&
            player.CharVar("AssaultFailed") == 0 &&
            player.MainLevel >= 50;

        // ---- Instance Creation (container.lua:300-379) ----

        // xi.assault.onInstanceCreatedCallback(player, instance, content)
        public static void OnInstanceCreatedCallback(IInstanceContext q, AssaultData content)
        {
            var player = q.Player;
            var instance = q.Instance;
            var e = q.Facet<IAssaultEngine>();

            if (instance == null)
            {
                var npc = e.EventTarget(player);
                e.MessageTextSelf(player, Text(q, e.PlayerZoneId(player), "CANNOT_ENTER"));
                e.InstanceEntry(player, npc, 3);
                return;
            }

            instance.SetLevelCap(player.LocalVar("AssaultCap"));
            player.SetLocalVar("AssaultCap", 0);
            player.SetCharVar("Assault_Armband", 1);
            player.DelKeyItem(KeyItem.AssaultArmband);

            if (content != null)
            {
                e.OnInstanceCreatedCallback(player, instance, content.Entrance);
            }
        }

        // xi.assault.onInstanceSetup(instance, content)
        public static void OnInstanceSetup(IInstanceContext q, AssaultData content)
        {
            var e = q.Facet<IAssaultEngine>();
            var instance = q.Instance;
            int zone = content.ZoneId;

            if (content.RuneOfReleasePos is { } rPos)
            {
                e.SetPos(NpcOf(e, zone, RuneOfRelease, instance), rPos.X, rPos.Y, rPos.Z, rPos.Rot);
            }

            if (content.AncientBoxPos is { } aPos)
            {
                e.SetPos(NpcOf(e, zone, AncientLockbox, instance), aPos.X, aPos.Y, aPos.Z, aPos.Rot);
            }

            foreach (var group in content.Mobs)
            {
                int baseId = q.Engine.ZoneMobId(zone, group.Key) ??
                             throw new InvalidOperationException($"ID.mob.{group.Key} is nil");
                for (int mobId = baseId; mobId <= baseId + group.Offset; mobId++)
                {
                    q.Engine.SpawnMob(mobId, instance);
                }
            }

            foreach (var group in content.Npcs)
            {
                int baseId = e.ZoneNpcId(zone, group.Key) ??
                             throw new InvalidOperationException($"ID.npc.{group.Key} is nil");
                for (int npcId = baseId; npcId <= baseId + group.Offset; npcId++)
                {
                    NpcById(e, npcId, instance).SetAnimation(StatusNormal);
                }
            }

            // ipairs over { ID.npc.<a>, ID.npc.<b>, ... }: it stops at the first nil
            foreach (string key in content.WallNpcs)
            {
                if (e.ZoneNpcId(zone, key) is not int npcId)
                {
                    break;
                }

                NpcById(e, npcId, instance).SetAnimation(AnimationOpenDoor);
            }

            if (content.AppraisalReward != null)
            {
                var lockboxNpc = e.ZoneNpcId(zone, AncientLockbox) is int id ? e.Npc(id, instance) : null;
                if (lockboxNpc != null)
                {
                    e.AddLockboxListener(lockboxNpc);
                }
            }
        }

        // xi.assault.afterInstanceRegistration(player, content): runs once for each player as they enter
        public static void AfterInstanceRegistration(IInstanceContext q, AssaultData content)
        {
            var player = q.Player;
            var instance = q.Engine.InstanceOf(player);
            int assaultId = content.AssaultId;
            var e = q.Facet<IAssaultEngine>();
            var tables = q.Facet<IAssaultTables>();

            player.SetCharVar("assaultEntered", assaultId);

            // Players are awarded 100 Assault points for this area upon entering, credited at once with no message.
            if (tables.MissionToArea(assaultId) is int pointsArea)
            {
                e.AddAssaultPoint(player, pointsArea, 100);
            }

            player.MessageSpecial(Text(q, content.ZoneId, "ASSAULT_START_OFFSET") + assaultId, assaultId);
            player.MessageSpecial(Text(q, content.ZoneId, "TIME_TO_COMPLETE"), instance.TimeLimit / 60);

            if (tables.AreaFirefly(content.AssaultArea) is int firefly)
            {
                // Only add firefly if there's no entry event that will give it to prevent double items in inv.
                if (content.Entrance == null || content.Entrance.EntryEvent == null)
                {
                    q.Engine.AddTempItem(player, firefly);
                }
            }
        }

        // ---- Completion / Failure (container.lua:395-422) ----

        // xi.assault.onInstanceComplete(instance, posX, posZ)
        public static void OnInstanceComplete(IInstanceContext q, (int X, int Z)? pos)
        {
            var e = q.Facet<IAssaultEngine>();
            var instance = q.Instance;
            var chars = instance.Chars();
            int zone = instance.ZoneId;

            e.SetStatus(NpcOf(e, zone, RuneOfRelease, instance), StatusNormal);
            e.SetStatus(NpcOf(e, zone, AncientLockbox, instance), StatusNormal);

            foreach (var entity in chars)
            {
                int text = Text(q, zone, "RUNE_UNLOCKED_POS");
                if (pos is { } p)
                {
                    entity.MessageSpecial(text, p.X, p.Z);
                }
                else
                {
                    e.MessageSpecialNil(entity, text);
                }
            }
        }

        // xi.assault.onInstanceFailure(instance)
        public static void OnInstanceFailure(IInstanceContext q)
        {
            var e = q.Facet<IAssaultEngine>();
            var instance = q.Instance;
            var chars = instance.Chars();
            var mobs = instance.Mobs();
            int zone = instance.ZoneId;

            foreach (var entity in mobs)
            {
                e.DespawnMob(entity.Id, instance);
            }

            foreach (var entity in chars)
            {
                entity.MessageSpecial(Text(q, zone, "MISSION_FAILED"), 10, 10);
                entity.SetCharVar("assaultEntered", 0);
                entity.SetCharVar("AssaultFailed", 1);
                entity.StartEvent(102);
            }
        }

        // ---- loot.lua ----

        // xi.assault.canGetUnappraisedItem(player, assaultID)
        public static bool CanGetUnappraisedItem(IInstanceContext q, int assaultId)
        {
            var e = q.Facet<IAssaultEngine>();
            int cap = q.Engine.InstanceOf(q.Player).LevelCap;
            int suggestedLevel = e.SuggestedLevel(assaultId) ?? 0;

            return cap == 0 || cap >= suggestedLevel;
        }

        // xi.assault.pickUnappraisedItem(player, npc, qItemTable)
        public static int PickUnappraisedItem(IInstanceContext q, IReadOnlyList<BattlefieldLootGroup> qItemTable)
        {
            var e = q.Facet<IAssaultEngine>();
            var npc = q.Npc;

            if (e.NpcLocalVar(npc, "UnappraisedItem") == 0)
            {
                var selectedLoot = e.SelectFromLootGroups(q.Player, qItemTable);
                if (selectedLoot.Count > 0)
                {
                    e.SetNpcLocalVar(npc, "UnappraisedItem", selectedLoot[0]);
                }
            }

            return (int)e.NpcLocalVar(npc, "UnappraisedItem");
        }

        // xi.assault.assaultChestTrigger(player, npc, qItemTable, regItemTable)
        public static void AssaultChestTrigger(IInstanceContext q, IReadOnlyList<BattlefieldLootGroup> qItemTable,
                                               IReadOnlyList<BattlefieldLootGroup> regItemTable)
        {
            var e = q.Facet<IAssaultEngine>();
            var player = q.Player;
            var npc = q.Npc;

            // Early return: Chest already opened.
            if (e.NpcLocalVar(npc, "open") != 0)
            {
                return;
            }

            // Early return: No instance.
            var instance = q.Engine.InstanceOf(player);
            if (instance == null)
            {
                return;
            }

            // Early return: Instance is not complete.
            if (!instance.Completed)
            {
                return;
            }

            int assaultId = player.CurrentAssault;
            if (CanGetUnappraisedItem(q, assaultId))
            {
                int unappraisedItem = PickUnappraisedItem(q, qItemTable);
                if (unappraisedItem != 0)
                {
                    int zone = e.PlayerZoneId(player);

                    // Player has full inventory, send message and skip item reward
                    if (player.FreeSlotCount == 0)
                    {
                        player.MessageSpecial(Text(q, zone, "ITEM_CANNOT_BE_OBTAINED"), unappraisedItem);
                        return;
                    }

                    e.AddAppraisedItem(player, unappraisedItem, assaultId);

                    foreach (var member in instance.Chars())
                    {
                        e.MessageName(member, Text(q, zone, "PLAYER_OBTAINS_ITEM"), player, unappraisedItem);
                    }
                }
            }

            e.EntityAnimationPacket(npc, "OPEN_CRATE_GLOW");
            e.SetNpcLocalVar(npc, "open", 1);
            e.SetUntargetable(npc, true);
            e.TimerAnimation(npc, 15000, "STATUS_DISAPPEAR");
            e.TimerStatus(npc, 16000, StatusDisappear);

            var selectedLoot = e.SelectFromLootGroups(player, regItemTable);
            foreach (int itemId in selectedLoot)
            {
                // regItemTable is guaranteed to not have xi.item.GIL in the table
                player.AddTreasure(itemId, npc);
            }
        }

        // ---- helpers ----

        // zones[zone].text[name]; nil raises, as the Lua's use of it (arithmetic, a message id) does
        internal static int Text(IInstanceContext q, int zone, string name) =>
            q.Engine.Text(zone, name) ?? throw new InvalidOperationException($"zones[{zone}].text.{name} is nil");

        // GetNPCByID(ID.npc.<key>, instance); a nil id or NPC raises, as the Lua's method call on nil does
        internal static IBattlefieldNpc NpcOf(IAssaultEngine e, int zone, string key, IInstanceRun instance) =>
            NpcById(e, NpcId(e, zone, key), instance);

        internal static IBattlefieldNpc NpcById(IAssaultEngine e, int id, IInstanceRun instance) =>
            e.Npc(id, instance) ?? throw new InvalidOperationException($"attempt to index a nil value (npc {id})");

        // GetNPCByID(ID.npc.<key>, instance), null for a nil NPC (the Lua's `if not npc then return end`); a nil id
        // raises
        internal static IBattlefieldNpc NpcOrNil(IAssaultEngine e, int zone, string key, IInstanceRun instance) =>
            e.Npc(NpcId(e, zone, key), instance);

        // ID.npc.<key>; nil raises
        internal static int NpcId(IAssaultEngine e, int zone, string key) =>
            e.ZoneNpcId(zone, key) ?? throw new InvalidOperationException($"ID.npc.{key} is nil");

        // ID.mob.<key>; nil raises (the Lua's arithmetic on it)
        internal static int MobId(IInstanceContext q, int zone, string key) =>
            q.Engine.ZoneMobId(zone, key) ?? throw new InvalidOperationException($"ID.mob.{key} is nil");

        // GetMobByID(mobId, instance):getMaster() ~= nil; a nil mob raises, as the Lua's method call on nil does
        internal static bool HasMaster(IAssaultEngine e, int mobId, IInstanceRun instance) =>
            e.HasMaster(e.Mob(mobId, instance) ??
                        throw new InvalidOperationException($"attempt to index a nil value (mob {mobId})"));

        // utils.shuffle(inputTable) (scripts/utils/utils.lua:159): each value inserted at math.randomInt(1, #shuffled
        // + 1) of the result, in the input's order
        public static List<T> Shuffle<T>(IAssaultEngine e, IReadOnlyList<T> input)
        {
            var shuffled = new List<T>();
            foreach (var v in input)
            {
                int pos = e.RandomInt(1, shuffled.Count + 1);
                shuffled.Insert(pos - 1, v);
            }

            return shuffled;
        }
    }
}
