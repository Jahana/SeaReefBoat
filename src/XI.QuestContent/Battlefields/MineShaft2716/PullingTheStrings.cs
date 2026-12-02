// Pulling the Strings (Mine Shaft #2716), a line-for-line port of
// scripts/battlefields/Mine_Shaft_2716/pulling_the_strings.lua (quest rework C3, B7). A plain Battlefield: index 3, 15
// minutes for 1, level cap 60, no support job, 2000 experience for the win (grantXP), entered at _0d0 with the key item
// SHAFT_GATE_OPERATING_DIAL (each member's; used up on entry: SNAPS_IN_TWO), _0d1 to _0d3 the exit. onEntryEventUpdate:
// while the player has no battlefield effect, a main job of DNC or later is refused (REQS_NOT_MET, noPosUpdate).
// onBattlefieldInitialize keeps the initiator's job in a local var. Three groups by id per area, superlink group 1: the
// Moblin Fantocciniman, its Fantoccini (allDeath: handleAllMonstersDefeated) and four pets (spawned false).
// handleOpenArmouryCrate opens the crate with a pool of its own (worm mulch and the initiator's job's item; a
// Puppetmaster's an attachment by utils.randomEntry, and two 20 percent rolls for one more each) and sets WON with no
// cutsceneTimer. No content.loot.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.MineShaft2716
{
    public sealed class PullingTheStrings : BattlefieldScript
    {
        public PullingTheStrings() : base("PULLING_THE_STRINGS") { }

        // ID.mob.MOBLIN_FANTOCCINIMAN
        const string Fantocciniman = Mob.MineShaft2716.MOBLIN_FANTOCCINIMAN;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Mine_Shaft_2716/pulling_the_strings";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.MineShaft2716,
            BattlefieldId = Battlefield.PullingTheStrings,
            MaxPlayers = 1,
            LevelCap = 60,
            AllowSubjob = false,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 3,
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
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Fantocciniman, 1) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Fantocciniman, 8) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Fantocciniman, 15) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Fantocciniman) },
                        new[] { new BattlefieldMobId(Fantocciniman, 7) },
                        new[] { new BattlefieldMobId(Fantocciniman, 14) },
                    },
                    SuperlinkGroup = 1,
                },
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Fantocciniman, 2) },
                        new[] { new BattlefieldMobId(Fantocciniman, 9) },
                        new[] { new BattlefieldMobId(Fantocciniman, 16) },
                    },
                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                // Funguar, Lizard; Wyvern; Avatar; Automaton
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Fantocciniman, 3),
                            new BattlefieldMobId(Fantocciniman, 4),
                            new BattlefieldMobId(Fantocciniman, 5),
                            new BattlefieldMobId(Fantocciniman, 6),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Fantocciniman, 10),
                            new BattlefieldMobId(Fantocciniman, 11),
                            new BattlefieldMobId(Fantocciniman, 12),
                            new BattlefieldMobId(Fantocciniman, 13),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Fantocciniman, 17),
                            new BattlefieldMobId(Fantocciniman, 18),
                            new BattlefieldMobId(Fantocciniman, 19),
                            new BattlefieldMobId(Fantocciniman, 20),
                        },
                    },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
            },
        };

        // Registration Gate - DNC, SCH, GEO and RUN cannot run this ENM
        public override int OnEntryEventUpdate(IBattlefieldContext q, int csid, int option)
        {
            var player = q.Player;

            if (!player.HasStatusEffect(BattlefieldConst.EffectBattlefield))
            {
                int job = player.MainJob;

                if (job >= Job.Dnc)
                {
                    player.UpdateEvent(BattlefieldConst.ReqsNotMet);
                    player.SetLocalVar("noPosUpdate", 1);
                    return 0;
                }
            }

            return base.OnEntryEventUpdate(q, csid, option);
        }

        // Initialize Battlefield: we store the initiators job to determine which type of fantoccini model to use and to
        // determine the type of loot comes from the armoury crate. GetPlayerByID(...):getMainJob() is a number, so the
        // Lua's "or xi.job.WAR" never applies
        public override void OnBattlefieldInitialize(IBattlefieldContext q)
        {
            int initiatorJob = q.Engine.GetPlayerByID(q.Battlefield.Initiator().Id).MainJob;

            q.Battlefield.SetLocalVar("initiatorJob", initiatorJob);

            base.OnBattlefieldInitialize(q);
        }

        // lootTables: one item for each job, a table of attachments for the Puppetmaster
        static readonly Dictionary<int, object> LootTables = new Dictionary<int, object>
        {
            [1] = Item.JanizaryEarring,
            [2] = Item.CounterEarring,
            [3] = Item.HealingFeather,
            [4] = Item.SpiritLantern,
            [5] = Item.SanationRing,
            [6] = Item.AssassinsRing,
            [7] = Item.VialOfRefreshMusk,
            [8] = Item.TacticalRing,
            [9] = Item.PacifistRing,
            [10] = Item.GetsulRing,
            [11] = Item.DeadeyeEarring,
            [12] = Item.GamusharaEarring,
            [13] = Item.NarukoEarring,
            [14] = Item.BagOfWyvernFeed,
            [15] = Item.AstralPot,
            [16] = Item.DeathChakram,
            [17] = Item.CorsairBulletPouch,
            [18] = new[]
            {
                Item.Attuner, Item.TacticalProcessor, Item.DrumMagazine, Item.Equalizer, Item.TargetMarker,
                Item.ManaChanneler, Item.Eraser, Item.SmokeScreen,
            },
        };

        // lootTables[key]: null for the Lua's nil
        static object LootTable(int key) => LootTables.TryGetValue(key, out var pool) ? pool : null;

        // the file's getLootPool (the Lua's "or content.loot" never applies). A job with no row (DNC and later, which
        // the gate refuses) would give the Lua an entry with no itemId; here it throws
        static List<BattlefieldLootGroup> GetLootPool(IBattlefieldContext q, IBattlefieldView battlefield)
        {
            // Get loot table based on job. PUP gets two chances to drop an additional attachment.
            int key = (int)battlefield.LocalVar("initiatorJob");
            object lootPool = LootTable(key);
            var bonusLootPools = new List<int>();

            if (lootPool is int[] pool)
            {
                lootPool = q.Engine.RandomEntry(pool);
                // Two independent 20 percent chances to drop additional attachments if the initiator is a PUP.
                object bonusAttachment = LootTable(key);
                if (key == Job.Pup && bonusAttachment is int[] attachments)
                {
                    for (int i = 1; i <= 2; i++)
                    {
                        if (q.Engine.RandomInt(1, 100) <= 20)
                        {
                            bonusLootPools.Add(q.Engine.RandomEntry(attachments));
                        }
                    }
                }
            }

            int lootItem = lootPool is int one ? one
                : throw new System.InvalidOperationException($"pulling_the_strings: no loot for job {key}");

            // Build loot table.
            var lootTable = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.SackOfLittleWormMulch, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { lootItem, 5000 },
                },
            };

            foreach (int bonusLootPool in bonusLootPools)
            {
                lootTable.Add(new BattlefieldLootGroup
                {
                    { bonusLootPool, 10000 },
                });
            }

            return lootTable;
        }

        // the crate's own loot pool; the crate sets WON (and, unlike the framework's, no cutsceneTimer)
        public override void HandleOpenArmouryCrate(IBattlefieldContext q, IBattlefieldNpc npc)
        {
            q.Engine.OpenCrate(q, npc, inner =>
            {
                var battlefield = inner.Player.CurrentBattlefield;
                var lootPool = GetLootPool(inner, battlefield);

                BattlefieldFramework.Hook(inner, nameof(HandleLootRolls));
                HandleLootRolls(inner, battlefield, new BattlefieldLootTable(lootPool), inner.Npc,
                    inner.Player.Mod(BattlefieldConst.ModMoghancementGilBonusP));
                battlefield.SetStatus(BattlefieldConst.StatusWon);

                return true;
            });
        }
    }
}
