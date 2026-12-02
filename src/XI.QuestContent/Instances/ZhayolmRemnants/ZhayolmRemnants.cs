// Zhayolm Remnants, the instance (Salvage; Zhayolm Remnants, instance 7300, !instance 7300), a line-for-line port of
// scripts/zones/Zhayolm_Remnants/instances/zhayolm_remnants.lua (quest rework C5 I2). Only the GM !instance command
// makes this run: Alzadaal Undersea Ruins' Gilded Gateway (_20v.lua) answers NOTHING_HAPPENS and no lookup entry or
// other script leads into it (ruling D2: ported, every hook waived, the fake checks pin each body). The salvage helpers
// are scripts/globals/salvage.lua (Lua, ruling D5), called by name. registryRequirements and entryRequirements: level
// 65 and the Remnants Permit. onInstanceCreated: stage 1, progress 1, the dayElement (VanadielDayOfTheWeek + 1) and
// timeEntered (GetSystemTime) vars, the first floor's group spawned (xi.salvage.spawnGroup), DOOR_1_0 unSealed;
// onInstanceCreatedCallback is xi.instance's; afterInstanceRegister is xi.salvage.instanceRegister with the Cage of Z.
// Remnants Fireflies. onInstanceTimeUpdate is xi.instance.updateInstanceTime with the zone's texts, then on stage 5 the
// 5th floor's Poroggo Madame (7 on progress 1 with three or more chars free of every pathos, 6 on progress 2 with one)
// once. onInstanceFailure is xi.salvage.onFailure. onTriggerAreaEnter: on a completed stage or run, areas 1 to 11 offer
// 199 + area, the exit point (once a char: the responded var) 211; else area 9 on the 4th floor's return offers 206, or
// NOT_RESPONDING once; onTriggerAreaLeave clears responded. onInstanceProgressUpdate and onInstanceComplete are empty
// functions. onEventUpdate: nothing while a transport user is set; option 1 on a completed stage:
// xi.salvage.onTransportUpdate and the next stage (200 to 203: 2, 204: 3, 205: 4/1, 206: 4/2 or 3, 207: 5/2, 208: 5/1,
// 209: 6 with Poroggo Madame 8 after four NMs, 210: 7) with its doors unsealed; option 1 on 206 in the 4th floor's
// return: the transport update, DOOR_4_2 closed, targetable and unsealed, the other path's progress. onEventFinish: 1
// sends every char to Alzadaal Undersea Ruins, 101 tells TIME_TO_COMPLETE (100) and SALVAGE_START, 211 on option 1
// plays 1 for every char; option 1 from the transport user on 200 to 210 teleports the group, spawns the stage's group
// (MobTable: the Lua's local mobTable) and per csid: the socket (200) or slot (203) NORMAL, the 4th floor's boss
// (Poroggo Madame 4 south within 47 minutes, 5 north within 30, once), DOOR_5_2 (207) or DOOR_5_1 (208) unsealed, an
// exit point drawn 12 or 13 (210). Kept as the Lua has it: `csid ~= 3 or csid ~= 211` is always true, so the transport
// update comes for every csid; the Lua builds mobTable once, at the file's load, where here each IDs value is read at
// the call (ID tables do not change), and its lookup raises on a stage or progress it has no entry for, as the Lua's
// index of nil does.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.ZhayolmRemnants
{
    public sealed class ZhayolmRemnants : InstanceScript
    {
        public ZhayolmRemnants() : base(7300, "Zhayolm_Remnants", "zhayolm_remnants") { }

        // xi.effect.ENCUMBRANCE_I .. DEBILITATION (scripts/enum/effect.codegen.lua:259-263)
        public const int EncumbranceI = 259, Obliviscence = 260, Impairment = 261, Omerta = 262, Debilitation = 263;
        // xi.status.NORMAL (scripts/enum/status.codegen.lua:7); xi.animation.CLOSE_DOOR (animation.codegen.lua:15)
        public const int StatusNormal = 0, AnimationCloseDoor = 9;
        const int Z = Zone.ZhayolmRemnants;

        static InstanceIdValue Mob(string name) => InstanceIdValue.Id(Z, "mob", name);
        static InstanceIdValue Mob(string name, int i) => InstanceIdValue.Id(Z, "mob", name, i);
        static InstanceIdValue Slice(string name, int first, int last) =>
            InstanceIdValue.Slice(Z, first, last, "mob", name);
        static InstanceIdValue NpcRef(string name) => InstanceIdValue.Id(Z, "npc", name);
        static (string, InstanceIdValue) P(InstanceIdValue v) => (null, v);
        static (string, InstanceIdValue) N(string key, params InstanceIdValue[] values) =>
            (key, InstanceIdValue.List(values));
        static InstanceIdValue Start(params (string, InstanceIdValue)[] entries) => InstanceIdValue.Table(entries);

        // the Lua's mobTable: [stage][progress].STAGE_START
        public static readonly IReadOnlyDictionary<int, IReadOnlyDictionary<int, InstanceIdValue>> MobTable =
            new Dictionary<int, IReadOnlyDictionary<int, InstanceIdValue>>
            {
                [1] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start(
                        P(Mob("PUK")),
                        P(Mob("ZIZ")),
                        P(Mob("VAGRANT_LINDWURM")),
                        P(Mob("BULL_BUGARD")),
                        P(Slice("MAMOOL_JA_ZENIST", 1, 4))),
                },
                [2] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start(N("NORTH_EAST", Slice("DRACO_LIZARD", 9, 16))),
                    [2] = Start(N("SOUTH_EAST", Slice("DRACO_LIZARD", 1, 8))),
                    [3] = Start(N("SOUTH_WEST", Slice("WYVERN", 9, 16))),
                    [4] = Start(N("NORTH_WEST", Slice("WYVERN", 1, 8))),
                },
                [3] = new Dictionary<int, InstanceIdValue>
                {
                    [0] = Start(
                        N("SOUTH_PATH",
                            Slice("MAMOOL_JA_ZENIST", 6, 12),
                            Slice("MAMOOL_JA_SPEARMAN", 2, 8),
                            Slice("MAMOOL_JA_STRAPER", 1, 7),
                            Slice("MAMOOL_JA_BOUNDER", 2, 4),
                            Mob("ARCHAIC_RAMPART", 1)),
                        N("NORTH_PATH",
                            Slice("MAMOOL_JA_SAVANT", 2, 11),
                            Slice("MAMOOL_JA_SOPHIST", 1, 10),
                            Slice("MAMOOL_JA_MIMICKER", 1, 12),
                            Mob("ARCHAIC_RAMPART", 2))),
                },
                [4] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start( // south path
                        P(Mob("MAMOOL_JA_ZENIST", 13)),
                        P(Mob("MAMOOL_JA_SPEARMAN", 9)),
                        P(Mob("MAMOOL_JA_STRAPER", 8)),
                        P(Mob("MAMOOL_JA_BOUNDER", 5)),
                        P(Mob("FIRST_RAMPART", 1)),
                        P(Mob("SECOND_RAMPART", 1)),
                        P(Mob("THIRD_RAMPART", 1)),
                        P(Mob("FOURTH_RAMPART", 1)),
                        P(Slice("POROGGO_GENT", 5, 12))),
                    [2] = Start( // north path (random 2, 3)
                        P(Slice("MAMOOL_JA_SAVANT", 12, 13)),
                        P(Slice("MAMOOL_JA_SOPHIST", 10, 11)),
                        P(Slice("MAMOOL_JA_MIMICKER", 13, 14)),
                        P(Mob("FIRST_RAMPART", 2)),
                        P(Mob("SECOND_RAMPART", 2)),
                        P(Mob("THIRD_RAMPART", 2)),
                        P(Mob("FOURTH_RAMPART", 2)),
                        P(Slice("POROGGO_GENT", 13, 24))),
                    [3] = Start(
                        P(Slice("MAMOOL_JA_SAVANT", 14, 15)),
                        P(Slice("MAMOOL_JA_SOPHIST", 12, 13)),
                        P(Slice("MAMOOL_JA_MIMICKER", 15, 16)),
                        P(Mob("FIRST_RAMPART", 3)),
                        P(Mob("SECOND_RAMPART", 3)),
                        P(Mob("THIRD_RAMPART", 3)),
                        P(Mob("FOURTH_RAMPART", 3)),
                        P(Slice("POROGGO_GENT", 25, 36))),
                },
                [5] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start( // north
                        N("FIRST_ROOM_GEARS", Slice("ARCHAIC_GEARS", 1, 8)),
                        N("GEARS_NO_PATH", Slice("ARCHAIC_GEARS", 9, 12)),
                        N("SECOND_ROOM_GEARS", Slice("ARCHAIC_GEARS", 25, 32)),
                        N("THIRD_ROOM_GEARS", Slice("ARCHAIC_GEARS", 13, 24)),
                        P(Slice("ARCHAIC_RAMPART", 7, 10)),
                        P(Mob("ARCHAIC_CHARIOT", 2))),
                    [2] = Start( // south
                        N("FIRST_ROOM_GEAR", Slice("ARCHAIC_GEAR", 1, 8)),
                        N("SECOND_ROOM_GEAR", Slice("ARCHAIC_GEAR", 17, 20)),
                        N("THIRD_ROOM_GEAR", Slice("ARCHAIC_GEAR", 9, 16)),
                        P(Slice("ARCHAIC_RAMPART", 3, 6)),
                        P(Mob("ARCHAIC_CHARIOT", 2))),
                },
                [6] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start(
                        P(Mob("ARCHAIC_CHARIOT", 3)),
                        P(Slice("ARCHAIC_RAMPART", 11, 12))),
                },
                [7] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start(
                        P(Mob("BATTLECLAD_CHARIOT"))),
                },
            };

        // mobTable[stage][progress].STAGE_START; a missing stage or progress raises
        public static InstanceIdValue StageStart(int stage, int progress)
        {
            if (!MobTable.TryGetValue(stage, out var byProgress))
                throw new System.InvalidOperationException($"attempt to index mobTable[{stage}] (a nil value)");
            if (!byProgress.TryGetValue(progress, out var group))
                throw new System.InvalidOperationException(
                    $"attempt to index mobTable[{stage}][{progress}] (a nil value)");
            return group;
        }

        // ID.mob.<name>[i], ID.npc.<name> (zones[xi.zone.ZHAYOLM_REMNANTS]); nil raises
        static int MobId(IInstanceContext q, string name, int i) =>
            q.Engine.ZoneValue(Z, "mob", name, i) ??
            throw new System.InvalidOperationException($"ID.mob.{name}[{i}] is nil");

        static int NpcId(IInstanceContext q, string name) =>
            q.Engine.ZoneValue(Z, "npc", name) ?? throw new System.InvalidOperationException($"ID.npc.{name} is nil");

        // the Lua's local removedPathos: the chars of the run with none of the five pathos on
        static int RemovedPathos(IInstanceRun instance)
        {
            int count = 0;
            var chars = instance.Chars();

            foreach (var players in chars)
            {
                if (
                    !players.HasStatusEffect(EncumbranceI) &&
                    !players.HasStatusEffect(Obliviscence) &&
                    !players.HasStatusEffect(Omerta) &&
                    !players.HasStatusEffect(Impairment) &&
                    !players.HasStatusEffect(Debilitation)
                )
                {
                    count = count + 1;
                }
            }

            return count;
        }

        // Requirements for the first player registering the instance
        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.MainLevel >= 65 && q.Player.HasKeyItem(KeyItem.RemnantsPermit);

        // Requirements for further players entering an already-registered instance
        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.MainLevel >= 65 && q.Player.HasKeyItem(KeyItem.RemnantsPermit);

        // Called on the instance once it is created and ready
        public override void OnInstanceCreated(IInstanceContext q)
        {
            q.Instance.SetStage(1);
            q.Instance.SetProgress(1);
            q.Instance.SetLocalVar("dayElement", q.Engine.VanadielDayOfTheWeek + 1); // have to +1 due to firesday (0)
            q.Instance.SetLocalVar("timeEntered", q.Engine.GetSystemTime());
            q.Engine.Call("xi.salvage.spawnGroup", q.Instance, StageStart(1, 1));
            q.Engine.NpcById(NpcId(q, "DOOR_1_0"), q.Instance).SetLocalVar("unSealed", 1);
        }

        // Once the instance is ready inform the requester that it's ready
        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        // When the player zones into the instance
        public override void AfterInstanceRegister(IInstanceContext q) =>
            q.Engine.Call("xi.salvage.instanceRegister", q.Player, Item.CageOfZRemnantsFireflies);

        // Instance 'tick'
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed)
        {
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Z);

            if (q.Instance.Stage == 5)
            {
                if (q.Instance.LocalVar("spawned5th") == 0)
                {
                    int count = RemovedPathos(q.Instance);
                    int progress = q.Instance.Progress;

                    if (progress == 1 && count >= 3)
                    {
                        q.Instance.SetLocalVar("spawned5th", 1);
                        q.Engine.SpawnMob(MobId(q, "POROGGO_MADAME", 7), q.Instance);
                    }
                    else if (progress == 2 && count >= 1)
                    {
                        q.Engine.SpawnMob(MobId(q, "POROGGO_MADAME", 6), q.Instance);
                        q.Instance.SetLocalVar("spawned5th", 1);
                    }
                }
            }
        }

        public override void OnInstanceFailure(IInstanceContext q) =>
            q.Engine.Call("xi.salvage.onFailure", q.Instance);

        public override void OnTriggerAreaEnter(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            int areaID = q.TriggerArea.Id;

            if (
                instance.LocalVar("stageComplete") == instance.Stage ||
                instance.Completed
            )
            {
                if (areaID <= 11)
                {
                    q.Engine.StartOptionalCutscene(q.Player, 199 + areaID, 1);
                }
                else if (
                    instance.LocalVar("exitPoint") == areaID &&
                    q.Player.LocalVar("responded") == 0
                )
                {
                    q.Engine.StartOptionalCutscene(q.Player, 211, 1);
                    q.Player.SetLocalVar("responded", 1);
                }
            }
            // Floor 4 return code
            else if (areaID == 9 && instance.LocalVar("notComplete") == 1)
            {
                q.Engine.StartOptionalCutscene(q.Player, 206, 1);
            }
            else if (q.Player.LocalVar("responded") == 0)
            {
                q.Player.MessageSpecial(q.Text.Id(Text.ZhayolmRemnants.NOT_RESPONDING));
                q.Player.SetLocalVar("responded", 1);
            }
        }

        public override void OnTriggerAreaLeave(IInstanceContext q)
        {
            if (q.Player.LocalVar("responded") == 1)
            {
                q.Player.SetLocalVar("responded", 0);
            }
        }

        // When something in the instance calls: instance:setProgress(...)
        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
        }

        // On win
        public override void OnInstanceComplete(IInstanceContext q)
        {
        }

        // Standard event hooks, these will take priority over everything apart from m_event.Script
        // Omitting this will fallthrough to the same calls in the Zone.lua
        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            if (instance.LocalVar("transportUser") != 0)
            {
                return;
            }

            if (option == 1 && instance.LocalVar("stageComplete") == instance.Stage)
            {
                // kept: always true
                if (csid != 3 || csid != 211)
                {
                    q.Engine.Call("xi.salvage.onTransportUpdate", q.Player, instance);
                }

                if (csid >= 200 && csid <= 203)
                {
                    instance.SetStage(2);
                    instance.SetProgress(csid - 199);
                }
                else if (csid == 204)
                {
                    instance.SetStage(3);
                    instance.SetProgress(0);
                    q.Engine.Call("xi.salvage.unsealDoors", instance,
                        InstanceIdValue.List(NpcRef("DOOR_3_1"), NpcRef("DOOR_3_2")));
                }
                else if (csid == 205) // south path
                {
                    instance.SetStage(4);
                    instance.SetProgress(1);
                    q.Engine.Call("xi.salvage.unsealDoors", instance, NpcRef("DOOR_4_1"));
                }
                else if (csid == 206) // north path
                {
                    instance.SetStage(4);
                    instance.SetProgress(q.Engine.RandomInt(2, 3));
                    q.Engine.Call("xi.salvage.unsealDoors", instance, NpcRef("DOOR_4_2"));
                }
                else if (csid == 207)
                {
                    instance.SetStage(5);
                    instance.SetProgress(2);
                }
                else if (csid == 208)
                {
                    instance.SetStage(5);
                    instance.SetProgress(1);
                }
                else if (csid == 209)
                {
                    instance.SetStage(6);
                    instance.SetProgress(1);
                    if (instance.LocalVar("killedNMs") >= 4)
                    {
                        q.Engine.SpawnMob(MobId(q, "POROGGO_MADAME", 8), instance);
                    }
                }
                else if (csid == 210)
                {
                    instance.SetStage(7);
                    instance.SetProgress(1);
                    q.Engine.Call("xi.salvage.unsealDoors", instance, NpcRef("DOOR_7_1"));
                }
            }
            // 4th Floor return mechanics
            else if (option == 1 && csid == 206 && instance.LocalVar("notComplete") == 1)
            {
                q.Engine.Call("xi.salvage.onTransportUpdate", q.Player, instance);
                q.Engine.NpcById(NpcId(q, "DOOR_4_2"), instance).SetAnimation(AnimationCloseDoor);
                q.Engine.NpcById(NpcId(q, "DOOR_4_2"), instance).SetUntargetable(false);
                q.Engine.Call("xi.salvage.unsealDoors", instance, NpcRef("DOOR_4_2"));
                instance.SetLocalVar("notComplete", 0);
                // set progess to other
                if (instance.Progress == 2)
                {
                    instance.SetProgress(3);
                }
                else
                {
                    instance.SetProgress(2);
                }
            }
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            var chars = instance.Chars();

            if (csid == 1)
            {
                foreach (var players in chars)
                {
                    players.SetPos(-580, 0, -433, 64, Zone.AlzadaalUnderseaRuins);
                }
            }
            else if (csid == 101)
            {
                q.Player.MessageSpecial(q.Text.Id(Text.ZhayolmRemnants.TIME_TO_COMPLETE), 100);
                q.Player.MessageSpecial(q.Text.Id(Text.ZhayolmRemnants.SALVAGE_START), 1);
            }
            else if (csid == 211 && option == 1)
            {
                foreach (var players in chars)
                {
                    players.StartCutscene(1);
                }
            }

            if (option == 1 && instance.LocalVar("transportUser") == q.Player.Id)
            {
                if (csid >= 200 && csid <= 210)
                {
                    q.Engine.Call("xi.salvage.teleportGroup", q.Player);
                    q.Engine.Call("xi.salvage.spawnGroup", instance, StageStart(instance.Stage, instance.Progress));
                    // 2nd floor
                    if (csid == 200)
                    {
                        q.Engine.NpcById(NpcId(q, "SOCKET"), instance).SetStatus(StatusNormal);
                    }
                    else if (csid == 203)
                    {
                        q.Engine.NpcById(NpcId(q, "SLOT"), instance).SetStatus(StatusNormal);
                    }
                    // to 4th floor
                    else if (csid == 205 || csid == 206)
                    {
                        uint currentTime = q.Engine.GetSystemTime();
                        // 205 = South, 206 = North
                        if (csid == 205)
                        {
                            var floorBoss = q.Engine.MobById(MobId(q, "POROGGO_MADAME", 4), instance);
                            if (
                                floorBoss != null && instance.LocalVar("timeEntered") + (47 * 60) >= currentTime &&
                                floorBoss.LocalVar("spawned") == 0
                            )
                            {
                                q.Engine.SpawnMob(MobId(q, "POROGGO_MADAME", 4), instance);
                                floorBoss.SetLocalVar("spawned", 1);
                            }
                        }
                        else if (csid == 206)
                        {
                            var floorBoss = q.Engine.MobById(MobId(q, "POROGGO_MADAME", 5), instance);
                            if (
                                floorBoss != null && instance.LocalVar("timeEntered") + (30 * 60) >= currentTime &&
                                floorBoss.LocalVar("spawned") == 0
                            )
                            {
                                q.Engine.SpawnMob(MobId(q, "POROGGO_MADAME", 5), instance);
                                floorBoss.SetLocalVar("spawned", 1);
                            }
                        }
                    }
                    // to 5th floor
                    else if (csid == 207)
                    {
                        q.Engine.Call("xi.salvage.unsealDoors", instance, NpcRef("DOOR_5_2"));
                    }
                    else if (csid == 208)
                    {
                        q.Engine.Call("xi.salvage.unsealDoors", instance, NpcRef("DOOR_5_1"));
                    }
                    else if (csid == 210)
                    {
                        instance.SetLocalVar("exitPoint", q.Engine.RandomInt(12, 13));
                    }
                }
            }
        }
    }
}
