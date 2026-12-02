// Automaton Assault (Mine Shaft #2716), a line-for-line port of
// scripts/battlefields/Mine_Shaft_2716/automaton_assault.lua (quest rework C3, B7). A plain Battlefield: index 4, 15
// minutes for 6, level cap 60, 2000 experience for the win (grantXP), entered at _0d0 with the key item
// SHAFT_GATE_OPERATING_DIAL (each member's; used up on entry: SNAPS_IN_TWO), _0d1 to _0d3 the exit. onEntryEventUpdate:
// while the player has no battlefield effect, every alliance member in the zone and not DISAPPEAR must be of the
// player's race's automaton slot (REQS_NOT_MET, noPosUpdate). onBattlefieldInitialize keeps the initiator's race and
// slot in local vars and replaces self.groups with the arena's four automatons other than the initiator's slot
// (allDeath: handleAllMonstersDefeated). handleOpenArmouryCrate opens the crate with a pool of its own (a sack of
// lugworm sand and the two earrings of the initiator's slot) and sets WON with no cutsceneTimer. No content.loot.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.MineShaft2716
{
    public sealed class AutomatonAssault : BattlefieldScript
    {
        public AutomatonAssault() : base("AUTOMATON_ASSAULT") { }

        // ID.mob.HUME_AUTOMATON
        const string HumeAutomaton = Mob.MineShaft2716.HUME_AUTOMATON;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Mine_Shaft_2716/automaton_assault";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.MineShaft2716,
            BattlefieldId = Battlefield.AutomatonAssault,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 4,
            EntryNpcs = new[] { Npc.MineShaft2716._0d0 },
            ExitNpcs = new[] { Npc.MineShaft2716._0d1, Npc.MineShaft2716._0d2, Npc.MineShaft2716._0d3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ShaftGateOperatingDial },
                Message = Text.MineShaft2716.SNAPS_IN_TWO,
            },
            GrantXP = 2000,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(HumeAutomaton, -1) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(HumeAutomaton, 5) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(HumeAutomaton, 11) },
            },
        };

        // raceOffsets: the automaton slot of each xi.race (the Hume automaton 0 to the Galkan 4)
        static readonly Dictionary<int, int> RaceOffsets = new Dictionary<int, int>
        {
            [Race.HumeM] = 0,
            [Race.HumeF] = 0,
            [Race.ElvaanM] = 1,
            [Race.ElvaanF] = 1,
            [Race.TaruM] = 2,
            [Race.TaruF] = 2,
            [Race.Mithra] = 3,
            [Race.Galka] = 4,
        };

        // raceOffsets[race]: null for the Lua's nil
        static int? RaceOffset(int race) => RaceOffsets.TryGetValue(race, out int offset) ? offset : null;

        // Registration Gate - All Races Must Match
        public override int OnEntryEventUpdate(IBattlefieldContext q, int csid, int option)
        {
            var player = q.Player;

            if (!player.HasStatusEffect(BattlefieldConst.EffectBattlefield))
            {
                int? race = RaceOffset(player.Race);
                int zoneId = player.ZoneId;

                foreach (var member in player.AllianceList())
                {
                    if (member.ZoneId == zoneId && member.EntityStatus != BattlefieldConst.EntityDisappear)
                    {
                        int? memberRace = RaceOffset(member.Race);

                        if (memberRace != race)
                        {
                            player.UpdateEvent(BattlefieldConst.ReqsNotMet);
                            player.SetLocalVar("noPosUpdate", 1);
                            return 0;
                        }
                    }
                }
            }

            return base.OnEntryEventUpdate(q, csid, option);
        }

        // Build Enemy Group - Exclude Initiators Race: the arena's four automatons other than the initiator's race's,
        // in the area's list (the other two areas' lists empty)
        static BattlefieldGroup BuildAutomatonGroup(IBattlefieldContext q, int initiatorRace)
        {
            int area = q.Battlefield.Area;
            int excludeOffset = RaceOffset(initiatorRace) ?? 0;
            int baseOffset = (area - 1) * 6;
            var ids = new List<BattlefieldMobId>();

            for (int offset = 0; offset <= 4; offset++)
            {
                if (offset != excludeOffset)
                {
                    ids.Add(new BattlefieldMobId(HumeAutomaton, baseOffset + offset));
                }
            }

            var mobIds = new[] { new BattlefieldMobId[0], new BattlefieldMobId[0], new BattlefieldMobId[0] };
            mobIds[area - 1] = ids.ToArray();

            // Each automaton calls the next one at low HP.
            return new BattlefieldGroup
            {
                AreaMobIds = mobIds,
                AllDeath = (c, mob) => c.Framework.HandleAllMonstersDefeated(mob),
            };
        }

        // Initialize Battlefield: the initiator's race kept in the battlefield's local vars, and self.groups replaced
        // by the automaton group before the framework adds the groups. GetPlayerByID(...):getRace() is a number, so
        // the Lua's "or xi.race.HUME_M" never applies
        public override void OnBattlefieldInitialize(IBattlefieldContext q)
        {
            var battlefield = q.Battlefield;
            int initiatorRace = q.Engine.GetPlayerByID(battlefield.Initiator().Id).Race;
            int replacedSlot = RaceOffset(initiatorRace) ?? 0;

            battlefield.SetLocalVar("initiatorRace", initiatorRace);
            battlefield.SetLocalVar("replacedSlot", replacedSlot);

            q.Self.SetGroups(new[] { BuildAutomatonGroup(q, initiatorRace) });
            base.OnBattlefieldInitialize(q);
        }

        // earringTable: the two earrings of each automaton slot
        static readonly Dictionary<int, (int Earring1, int Earring2)> EarringTable =
            new Dictionary<int, (int Earring1, int Earring2)>
            {
                [0] = (Item.BelinkysEarring, Item.QuantzsEarring), // Hume M/F
                [1] = (Item.DesamilionsEarring, Item.MelninasEarring), // Elvaan M/F
                [2] = (Item.WaetotosEarring, Item.MorukakasEarring), // Taru M/F
                [3] = (Item.RyakhosEarring, Item.FeyuhsEarring), // Mithra
                [4] = (Item.ZedomasEarring, Item.GayanjsEarring), // Galka
            };

        // the file's getLootPool: the loot table of the initiator's race (the Lua's "or content.loot" never applies)
        static List<BattlefieldLootGroup> GetLootPool(IBattlefieldView battlefield)
        {
            // Get earrings based on race.
            int key = RaceOffsets[(int)battlefield.LocalVar("initiatorRace")];
            int earring1 = EarringTable[key].Earring1;
            int earring2 = EarringTable[key].Earring2;

            // Build loot table.
            return new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.SackOfLugwormSand, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 8000 },
                    { earring1, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 8000 },
                    { earring2, 2000 },
                },
            };
        }

        // the crate's own loot pool; the crate sets WON (and, unlike the framework's, no cutsceneTimer)
        public override void HandleOpenArmouryCrate(IBattlefieldContext q, IBattlefieldNpc npc)
        {
            q.Engine.OpenCrate(q, npc, inner =>
            {
                var battlefield = inner.Player.CurrentBattlefield;
                var lootPool = GetLootPool(battlefield);

                BattlefieldFramework.Hook(inner, nameof(HandleLootRolls));
                HandleLootRolls(inner, battlefield, new BattlefieldLootTable(lootPool), inner.Npc,
                    inner.Player.Mod(BattlefieldConst.ModMoghancementGilBonusP));
                battlefield.SetStatus(BattlefieldConst.StatusWon);

                return true;
            });
        }
    }
}
