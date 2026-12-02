// Follow the White Rabbit (Bearclaw Pinnacle), a line-for-line port of
// scripts/battlefields/Bearclaw_Pinnacle/follow_the_white_rabbit.lua (quest rework C3, B7). A plain Battlefield: index
// 1, 30 minutes for 18, level cap 75, 2500 experience for the win (grantXP), entered at Wind_Pillar_2 with the key item
// ZEPHYR_FAN (each member's; used up on entry: ZEPHYR_RIPS), Wind_Pillar_Exit the exit. Two groups by id per area: the
// Bearclaw Rabbit and its five Leverets (spawned false), both superlink group 1, each group's death the file's own
// handleDeath (HandleDeath): the win (handleAllMonstersDefeated, the area's armoury crate with the 3 loot groups below)
// once none of the arena's rabbit and leverets is alive. Kept as the Lua has it: the third area's crate is
// BEARCLAW_RABBIT + 21, a blank NPC (the area's Armoury_Crate is + 20).
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BearclawPinnacle
{
    public sealed class FollowTheWhiteRabbit : BattlefieldScript
    {
        public FollowTheWhiteRabbit() : base("FOLLOW_THE_WHITE_RABBIT") { }

        // ID.mob.BEARCLAW_RABBIT
        const string Rabbit = Mob.BearclawPinnacle.BEARCLAW_RABBIT;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Bearclaw_Pinnacle/follow_the_white_rabbit";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BearclawPinnacle,
            BattlefieldId = Battlefield.FollowTheWhiteRabbit,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.BearclawPinnacle.WindPillar2 },
            ExitNpcs = new[] { Npc.BearclawPinnacle.WindPillarExit },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ZephyrFan },
                Message = Text.BearclawPinnacle.ZEPHYR_RIPS,
            },
            GrantXP = 2500,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Rabbit, 6) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Rabbit, 13) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Rabbit, 21) },
            },
            Groups =
            {
                // Bearclaw Rabbit
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Rabbit) },
                        new[] { new BattlefieldMobId(Rabbit, 7) },
                        new[] { new BattlefieldMobId(Rabbit, 14) },
                    },
                    SuperlinkGroup = 1,
                    Death = HandleDeath,
                },
                // Bearclaw Leveret
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Rabbit, 1),
                            new BattlefieldMobId(Rabbit, 2),
                            new BattlefieldMobId(Rabbit, 3),
                            new BattlefieldMobId(Rabbit, 4),
                            new BattlefieldMobId(Rabbit, 5),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Rabbit, 8),
                            new BattlefieldMobId(Rabbit, 9),
                            new BattlefieldMobId(Rabbit, 10),
                            new BattlefieldMobId(Rabbit, 11),
                            new BattlefieldMobId(Rabbit, 12),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Rabbit, 15),
                            new BattlefieldMobId(Rabbit, 16),
                            new BattlefieldMobId(Rabbit, 17),
                            new BattlefieldMobId(Rabbit, 18),
                            new BattlefieldMobId(Rabbit, 19),
                        },
                    },
                    SuperlinkGroup = 1,
                    Spawned = false,
                    Death = HandleDeath,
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
                    { Item.MartialSword, 800 },
                    { Item.Shamo, 800 },
                    { Item.VenturersBelt, 800 },
                    { Item.SereneRing, 700 },
                    { Item.ScrollOfRaiseIii, 1400 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }

        // the file's local handleDeath(battlefield, mob), each group's death: no win while one of the arena's rabbit
        // and leverets (BEARCLAW_RABBIT + (area - 1) * 7 + 0 to 5) is alive, else content:handleAllMonstersDefeated.
        // The death count the engine passes is not read
        static void HandleDeath(IBattlefieldContext q, IBattlefieldMob mob, int deathCount)
        {
            int baseId = q.Engine.ZoneMobId(Zone.BearclawPinnacle, Rabbit).Value + (q.Battlefield.Area - 1) * 7;

            for (int mobId = baseId; mobId <= baseId + 5; mobId++)
            {
                var rabbit = q.Engine.MobById(mobId);
                if (rabbit != null && rabbit.IsAlive)
                {
                    return;
                }
            }

            q.Framework.HandleAllMonstersDefeated(mob);
        }
    }
}
