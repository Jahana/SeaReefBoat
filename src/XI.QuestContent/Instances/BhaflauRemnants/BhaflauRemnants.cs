// Bhaflau Remnants, the instance (Salvage; Bhaflau Remnants, instance 7500, !instance 7500), a line-for-line port of
// scripts/zones/Bhaflau_Remnants/instances/bhaflau_remnants.lua (quest rework C5 I2). Only the GM !instance command
// makes this run: Alzadaal Undersea Ruins' Gilded Gateway (_20w.lua) answers NOTHING_HAPPENS and no lookup entry or
// other script leads into it (ruling D2: ported, every hook waived, the fake checks pin each body). The salvage helpers
// are scripts/globals/salvage.lua (Lua, ruling D5), called by name. registryRequirements and entryRequirements: level
// 65 and the Remnants Permit. onInstanceCreated: stage 1, progress 1, xi.salvage.unsealDoors of DOOR_1_0;
// onInstanceCreatedCallback is xi.instance's. afterInstanceRegister unequips MAIN to BACK, puts on the five pathos
// (Encumbrance, Obliviscence, Omerta, Impairment, Debilitation, 6000 s each), gives the Cage of B. Remnants Fireflies
// (a temporary item) and takes the permit. onInstanceTimeUpdate is xi.instance.updateInstanceTime with the zone's
// texts; onInstanceFailure is xi.salvage.onFailure. onTriggerAreaEnter: areas 1 to 8 on a completed stage offer 199 +
// area; areas 9 and up at the exit point offer 208 on a completed run, else NOTHING_HAPPENS. onInstanceProgressUpdate
// and onInstanceComplete are empty functions. onEventUpdate: 5 sets the char at the dormant area's enter or exit
// (ID.pos); option 1 on a completed stage: a transport user already set releases the char, else
// xi.salvage.onTransportUpdate (not for 4) and the next stage (200: 2, 201 to 204: 3, 205 and 206: 4, 207: 5 with an
// exit point drawn 9 or 10) with its doors unsealed. onEventFinish: 1 sends the char to Alzadaal Undersea Ruins, 101
// tells TIME_TO_COMPLETE (100) and SALVAGE_START, 208 on option 1 plays 1 for every char; option 1 from the transport
// user on 200 to 207 teleports the group and spawns the stage's group (MobTable: the Lua's local mobTable). Kept as the
// Lua has it: the Lua builds mobTable once, at the file's load, where here each IDs value is read at the call (ID
// tables do not change); its lookup raises on a stage or progress it has no entry for, as the Lua's index of nil does.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.BhaflauRemnants
{
    public sealed class BhaflauRemnants : InstanceScript
    {
        public BhaflauRemnants() : base(7500, "Bhaflau_Remnants", "bhaflau_remnants") { }

        // xi.effect.ENCUMBRANCE_I .. DEBILITATION (scripts/enum/effect.codegen.lua:259-263)
        public const int EncumbranceI = 259, Obliviscence = 260, Impairment = 261, Omerta = 262, Debilitation = 263;
        // the pathos' duration, seconds
        public const int PathosDuration = 6000;
        const int Z = Zone.BhaflauRemnants;

        static InstanceIdValue Mob(string name) => InstanceIdValue.Id(Z, "mob", name);
        static InstanceIdValue Mob(string name, int i) => InstanceIdValue.Id(Z, "mob", name, i);
        static InstanceIdValue Slice(string name, int first, int last) =>
            InstanceIdValue.Slice(Z, first, last, "mob", name);
        static InstanceIdValue Npc(string name) => InstanceIdValue.Id(Z, "npc", name);
        static InstanceIdValue Start(params InstanceIdValue[] values) => InstanceIdValue.List(values);

        // the Lua's mobTable: [stage][progress].STAGE_START
        public static readonly IReadOnlyDictionary<int, IReadOnlyDictionary<int, InstanceIdValue>> MobTable =
            new Dictionary<int, IReadOnlyDictionary<int, InstanceIdValue>>
            {
                [2] = new Dictionary<int, InstanceIdValue>
                {
                    [0] = Start( // Center 4 Flans
                        Mob("EMPATHIC_FLAN")),
                },
                [3] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start( // North West
                        Mob("TROLL_GEMOLOGIST", 4),
                        Mob("TROLL_SMELTER", 8),
                        Mob("TROLL_CAMEIST", 8),
                        Mob("TROLL_IRONWORKER", 9),
                        Slice("TROLL_ENGRAVER", 7, 9)),
                    [2] = Start( // South West
                        Slice("BLACK_PUDDING", 8, 14)),
                    [3] = Start( // North East
                        Mob("TROLL_CAMEIST", 7),
                        Mob("TROLL_GEMOLOGIST", 3),
                        Mob("TROLL_SMELTER", 7),
                        Mob("TROLL_LAPIDARIST", 3),
                        Slice("TROLL_STONEWORKER", 7, 9)),
                    [4] = Start( // South East
                        Slice("BLACK_PUDDING", 1, 7)),
                },
                [4] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start( // west
                        Slice("ARCHAIC_GEAR", 27, 36),
                        Mob("ARCHAIC_CHARIOT", 2),
                        Slice("ARCHAIC_GEARS", 8, 12)),
                    [2] = Start( // east
                        Slice("ARCHAIC_GEAR", 17, 26),
                        Mob("ARCHAIC_CHARIOT", 1),
                        Slice("ARCHAIC_GEARS", 3, 7)),
                },
                [5] = new Dictionary<int, InstanceIdValue>
                {
                    [1] = Start(
                        Mob("LONG_BOWED_CHARIOT")),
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
            q.Engine.Call("xi.salvage.unsealDoors", q.Instance, Npc("DOOR_1_0"));
        }

        // Once the instance is ready inform the requester that it's ready
        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        // When the player zones into the instance
        public override void AfterInstanceRegister(IInstanceContext q)
        {
            for (int i = Slot.Main; i <= Slot.Back; i++)
            {
                q.Engine.UnequipItem(q.Player, i);
            }

            q.Player.AddStatusEffectForDuration(EncumbranceI, 0xFFFF, PathosDuration);
            q.Player.AddStatusEffectForDuration(Obliviscence, 1, PathosDuration);
            q.Player.AddStatusEffectForDuration(Omerta, 0x3F, PathosDuration);
            q.Player.AddStatusEffectForDuration(Impairment, 3, PathosDuration);
            q.Player.AddStatusEffectForDuration(Debilitation, 0x1FF, PathosDuration);
            q.Engine.AddTempItem(q.Player, Item.CageOfBRemnantsFireflies);
            q.Player.DelKeyItem(KeyItem.RemnantsPermit);
        }

        // Instance 'tick'
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Z);

        // On fail
        public override void OnInstanceFailure(IInstanceContext q) =>
            q.Engine.Call("xi.salvage.onFailure", q.Instance);

        public override void OnTriggerAreaEnter(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            int areaID = q.TriggerArea.Id;

            if (instance != null)
            {
                if (areaID <= 8 && instance.LocalVar("stageComplete") == instance.Stage)
                {
                    q.Engine.StartOptionalCutscene(q.Player, 199 + areaID, 1);
                }
                else if (areaID >= 9)
                {
                    if (instance.LocalVar("exitPoint") == areaID)
                    {
                        if (instance.Completed)
                        {
                            q.Engine.StartOptionalCutscene(q.Player, 208, 1);
                        }
                        else
                        {
                            q.Player.MessageSpecial(q.Text.Id(Text.BhaflauRemnants.NOTHING_HAPPENS));
                        }
                    }
                }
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

        // setPos(unpack(pos)): as many numbers as the entry has
        static void SetPosUnpack(IBattlefieldPlayer player, IReadOnlyList<double> pos)
        {
            switch (pos.Count)
            {
                case 3:
                    player.SetPos(pos[0], pos[1], pos[2]);
                    break;
                case 4:
                    player.SetPos(pos[0], pos[1], pos[2], (int)pos[3]);
                    break;
                case 5:
                    player.SetPos(pos[0], pos[1], pos[2], (int)pos[3], (int)pos[4]);
                    break;
                default:
                    throw new System.InvalidOperationException($"setPos with {pos.Count} numbers");
            }
        }

        // Standard event hooks, these will take priority over everything apart from m_event.Script
        // Omitting this will fallthrough to the same calls in the Zone.lua
        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            if (instance != null)
            {
                if (csid == 5)
                {
                    int stage = instance.Stage;
                    int section = (int)instance.LocalVar("dormantArea");
                    IReadOnlyList<double> pos;

                    if (instance.LocalVar("destination") == 1)
                    {
                        pos = q.Engine.ZoneArray(Z, "pos", stage, section, "enter");
                    }
                    else
                    {
                        pos = q.Engine.ZoneArray(Z, "pos", stage, section, "exit");
                    }

                    SetPosUnpack(q.Player, pos);
                }

                if (option == 1 && instance.LocalVar("stageComplete") == instance.Stage)
                {
                    if (instance.LocalVar("transportUser") != 0)
                    {
                        q.Engine.Release(q.Player);
                        return;
                    }

                    if (csid != 4)
                    {
                        q.Engine.Call("xi.salvage.onTransportUpdate", q.Player, instance);
                    }

                    if (csid == 200)
                    {
                        instance.SetStage(2);
                        instance.SetProgress(0);
                        q.Engine.Call("xi.salvage.unsealDoors", instance, Npc("DOOR_2_EAST_ENTRANCE"));
                        q.Engine.Call("xi.salvage.unsealDoors", instance, Npc("DOOR_2_WEST_ENTRANCE"));
                    }
                    else if (csid >= 201 && csid <= 204)
                    {
                        instance.SetStage(3);
                        instance.SetProgress(csid - 200);
                        var doors = InstanceIdValue.List(
                            Npc("DOOR_3_SW_ENTRANCE"),
                            Npc("DOOR_3_NW_ENTRANCE"),
                            Npc("DOOR_3_NE_ENTRANCE"),
                            Npc("DOOR_3_SE_ENTRANCE"));
                        q.Engine.Call("xi.salvage.unsealDoors", instance, doors);
                    }
                    else if (csid >= 205 && csid <= 206)
                    {
                        instance.SetStage(4);
                        instance.SetProgress(csid - 204);
                        q.Engine.Call("xi.salvage.unsealDoors", instance,
                            InstanceIdValue.List(Npc("DOOR_4_EAST_EXIT"), Npc("DOOR_4_WEST_EXIT")));
                    }
                    else if (csid == 207)
                    {
                        instance.SetStage(5);
                        instance.SetProgress(1);
                        q.Engine.Call("xi.salvage.unsealDoors", instance, Npc("DOOR_5_1"));
                        instance.SetLocalVar("exitPoint", q.Engine.RandomInt(9, 10));
                    }
                }
            }
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            if (instance != null)
            {
                if (csid == 1)
                {
                    q.Player.SetPos(0, 0, 0, 0, Zone.AlzadaalUnderseaRuins);
                }
                else if (csid == 101)
                {
                    q.Player.MessageSpecial(q.Text.Id(Text.BhaflauRemnants.TIME_TO_COMPLETE), 100);
                    q.Player.MessageSpecial(q.Text.Id(Text.BhaflauRemnants.SALVAGE_START), 1);
                }
                else if (csid == 208 && option == 1)
                {
                    var chars = instance.Chars();
                    foreach (var entity in chars)
                    {
                        entity.StartCutscene(1);
                    }
                }

                if (option == 1 && instance.LocalVar("transportUser") == q.Player.Id)
                {
                    if (csid >= 200 && csid <= 207)
                    {
                        q.Engine.Call("xi.salvage.teleportGroup", q.Player);
                        var group = StageStart(instance.Stage, instance.Progress);

                        if (group != null)
                        {
                            q.Engine.Call("xi.salvage.spawnGroup", instance, group);
                        }
                    }
                }
            }
        }
    }
}
