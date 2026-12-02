// When Hell Freezes Over (Bearclaw Pinnacle), a line-for-line port of
// scripts/battlefields/Bearclaw_Pinnacle/when_hell_freezes_over.lua (quest rework C3, B7). A plain Battlefield: index
// 2, 15 minutes for 18, level cap 75, 3000 experience for the win (grantXP), entered at Wind_Pillar_3 with the key item
// ZEPHYR_FAN (each member's; used up on entry: ZEPHYR_RIPS), Wind_Pillar_Exit the exit. One group by id per area: the
// six Snow Devils (three Warriors, three Black Mages), superlinked, spawned false: onBattlefieldTick (after the base
// tick) spawns a wave of one to three of one kind (math.randomInt) when the battlefield's local var wave is 0, or when
// nextWaveDelay is set and GetSystemTime has reached it; a wave after the first gets the first living player's enmity.
// The group's allDeath wins (handleAllMonstersDefeated, the area's armoury crate with the 3 loot groups below) at wave
// 4 or later, else asks for the next wave in 5 seconds.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BearclawPinnacle
{
    public sealed class WhenHellFreezesOver : BattlefieldScript
    {
        public WhenHellFreezesOver() : base("WHEN_HELL_FREEZES_OVER") { }

        // ID.mob.SNOW_DEVIL
        const string SnowDevil = Mob.BearclawPinnacle.SNOW_DEVIL;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Bearclaw_Pinnacle/when_hell_freezes_over";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BearclawPinnacle,
            BattlefieldId = Battlefield.WhenHellFreezesOver,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.BearclawPinnacle.WindPillar3 },
            ExitNpcs = new[] { Npc.BearclawPinnacle.WindPillarExit },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ZephyrFan },
                Message = Text.BearclawPinnacle.ZEPHYR_RIPS,
            },
            GrantXP = 3000,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(SnowDevil, 6) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(SnowDevil, 14) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(SnowDevil, 22) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(SnowDevil, 0),
                            new BattlefieldMobId(SnowDevil, 1),
                            new BattlefieldMobId(SnowDevil, 2),
                            new BattlefieldMobId(SnowDevil, 3),
                            new BattlefieldMobId(SnowDevil, 4),
                            new BattlefieldMobId(SnowDevil, 5),
                        },
                        new[]
                        {
                            new BattlefieldMobId(SnowDevil, 8),
                            new BattlefieldMobId(SnowDevil, 9),
                            new BattlefieldMobId(SnowDevil, 10),
                            new BattlefieldMobId(SnowDevil, 11),
                            new BattlefieldMobId(SnowDevil, 12),
                            new BattlefieldMobId(SnowDevil, 13),
                        },
                        new[]
                        {
                            new BattlefieldMobId(SnowDevil, 16),
                            new BattlefieldMobId(SnowDevil, 17),
                            new BattlefieldMobId(SnowDevil, 18),
                            new BattlefieldMobId(SnowDevil, 19),
                            new BattlefieldMobId(SnowDevil, 20),
                            new BattlefieldMobId(SnowDevil, 21),
                        },
                    },
                    Superlink = true,
                    Spawned = false,
                    AllDeath = AllDeath,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.SquareOfGalateia, 2500 },
                    { Item.SquareOfKejusuSatin, 2500 },
                    { Item.PotOfViridianUrushi, 2500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.None, 5500 },
                    { Item.MartialGun, 700 },
                    { Item.MartialBhuj, 800 },
                    { Item.MartialStaff, 800 },
                    { Item.HexereiCape, 800 },
                    { Item.SettlersCape, 800 },
                    { Item.ScrollOfRaiseIii, 800 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }

        // Spawning function for this battlefield. Spawns a wave of 1-3 Snow Devils of either all BLM or all WAR
        static void SpawnSnowDevils(IBattlefieldContext q)
        {
            var battlefield = q.Battlefield;
            int baseId = q.Engine.ZoneMobId(Zone.BearclawPinnacle, SnowDevil).Value + (battlefield.Area - 1) * 8;
            int offset = q.Engine.RandomInt(0, 1) * 3;
            int count = q.Engine.RandomInt(0, 2);
            double wave = battlefield.LocalVar("wave");

            for (int i = 0; i <= count; i++)
            {
                int id = baseId + offset + i;
                var mob = q.Engine.MobById(id);

                if (mob != null)
                {
                    mob.Spawn();

                    // Update emnity.
                    wave = battlefield.LocalVar("wave");
                    if (wave >= 1)
                    {
                        var players = battlefield.Players();
                        foreach (var player in players)
                        {
                            if (player.IsAlive)
                            {
                                mob.UpdateEnmity(player);
                                break;
                            }
                        }
                    }
                }
            }

            // Handle progress tracking.
            battlefield.SetLocalVar("nextWaveDelay", 0); // Reset delay.
            battlefield.SetLocalVar("wave", wave + 1);   // All mobs poped. We are in this wave number.
        }

        // the group's allDeath: a custom win condition (4 waves completed)
        static void AllDeath(IBattlefieldContext q, IBattlefieldMob mob)
        {
            var battlefield = q.Battlefield;

            // We defeated wave 4 or higher.
            if (battlefield.LocalVar("wave") >= 4)
            {
                q.Framework.HandleAllMonstersDefeated(mob);
            }
            // We defeated wave 1, 2 or 3. Request next wave.
            else
            {
                battlefield.SetLocalVar("nextWaveDelay", q.Engine.GetSystemTime() + 5);
            }
        }

        // Handles wave spawning and delays. The base tick runs first, to preserve the base functionality
        public override void OnBattlefieldTick(IBattlefieldContext q, int tick)
        {
            base.OnBattlefieldTick(q, tick);

            var battlefield = q.Battlefield;
            double delay = battlefield.LocalVar("nextWaveDelay");

            // Spawns next wave after a 5 second delay
            if (battlefield.LocalVar("wave") == 0 || (delay > 0 && delay <= q.Engine.GetSystemTime()))
            {
                SpawnSnowDevils(q);
            }
        }
    }
}
