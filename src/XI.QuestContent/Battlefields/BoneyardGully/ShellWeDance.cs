// Shell We Dance? (Boneyard Gully), a line-for-line port of
// scripts/battlefields/Boneyard_Gully/shell_we_dance.lua (quest rework C3, B8). A plain Battlefield: index 3, 30
// minutes for 18, level cap 75, 3000 experience for the win (grantXP), entered at _081 with the key item MIASMA_FILTER
// (each member's; used up on entry, with no message), _082, _084 and _086 the exits. Two groups by id per area: Parata
// and Bladmall (superlinkGroup 1), whose deaths win (handleAllMonstersDefeated, the area's armoury crate with the 3
// loot groups below), and the six Nepionic Paratas and Bladmalls (superlinkGroup 1, spawned false). The file overrides
// no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BoneyardGully
{
    public sealed class ShellWeDance : BattlefieldScript
    {
        public ShellWeDance() : base("SHELL_WE_DANCE") { }

        // ID.mob.PARATA
        const string Parata = Mob.BoneyardGully.PARATA;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Boneyard_Gully/shell_we_dance";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BoneyardGully,
            BattlefieldId = Battlefield.ShellWeDance,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 3,
            EntryNpcs = new[] { Npc.BoneyardGully._081 },
            ExitNpcs = new[] { Npc.BoneyardGully._082, Npc.BoneyardGully._084, Npc.BoneyardGully._086 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.MiasmaFilter },
            },
            GrantXP = 3000,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Parata, 8) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Parata, 17) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Parata, 26) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Parata), new BattlefieldMobId(Parata, 1) },
                        new[] { new BattlefieldMobId(Parata, 9), new BattlefieldMobId(Parata, 10) },
                        new[] { new BattlefieldMobId(Parata, 18), new BattlefieldMobId(Parata, 19) },
                    },
                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Parata, 2),
                            new BattlefieldMobId(Parata, 3),
                            new BattlefieldMobId(Parata, 4),
                            new BattlefieldMobId(Parata, 5),
                            new BattlefieldMobId(Parata, 6),
                            new BattlefieldMobId(Parata, 7),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Parata, 11),
                            new BattlefieldMobId(Parata, 12),
                            new BattlefieldMobId(Parata, 13),
                            new BattlefieldMobId(Parata, 14),
                            new BattlefieldMobId(Parata, 15),
                            new BattlefieldMobId(Parata, 16),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Parata, 20),
                            new BattlefieldMobId(Parata, 21),
                            new BattlefieldMobId(Parata, 22),
                            new BattlefieldMobId(Parata, 23),
                            new BattlefieldMobId(Parata, 24),
                            new BattlefieldMobId(Parata, 25),
                        },
                    },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.PieceOfCassiaLumber, 3750 },
                    { Item.SquareOfEltoroLeather, 3750 },
                    { Item.DragonBone, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.None, 2750 },
                    { Item.StoneSplitter, 1500 },
                    { Item.FrenzyFife, 1500 },
                    { Item.BlauDolch, 1500 },
                    { Item.ScrollOfArmysPaeonV, 2750 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }
    }
}
