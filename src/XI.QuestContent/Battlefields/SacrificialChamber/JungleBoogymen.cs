// Jungle Boogymen (Sacrificial Chamber), a line-for-line port of
// scripts/battlefields/Sacrificial_Chamber/jungle_boogymen.lua (quest rework C3, B6). A plain Battlefield: index 1, 30
// minutes for 6, level cap 60, the Moon Orb traded to _4j0 and worn on entry (A_CRACK_HAS_FORMED), a worn one refused
// (ORB_IS_CRACKED), _4j2 to _4j4 the exit. Three groups by id per area: the four Tonberries, superlinked, whose
// allDeath is handleAllMonstersDefeated (the area's armoury crate, armouryCrates, with the 6 loot groups below), their
// elemental (the group's spawned left out) and their avatar (spawned false). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.SacrificialChamber
{
    public sealed class JungleBoogymen : BattlefieldScript
    {
        public JungleBoogymen() : base("JUNGLE_BOOGYMEN") { }

        // ID.mob.SABLE_TONGUED_GONBERRY
        const string Gonberry = Mob.SacrificialChamber.SABLE_TONGUED_GONBERRY;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Sacrificial_Chamber/jungle_boogymen";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.SacrificialChamber,
            BattlefieldId = Battlefield.JungleBoogymen,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.SacrificialChamber._4j0 },
            ExitNpcs = new[] { Npc.SacrificialChamber._4j2, Npc.SacrificialChamber._4j3, Npc.SacrificialChamber._4j4 },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.SacrificialChamber.A_CRACK_HAS_FORMED,
                WornMessage = Text.SacrificialChamber.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Gonberry, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Gonberry, 11) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Gonberry, 18) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Gonberry), // Sable-tongued Gonberry
                            new BattlefieldMobId(Gonberry, 1), // Virid-faced Shanberry
                            new BattlefieldMobId(Gonberry, 2), // Cyaneous-toed Yallberry
                            new BattlefieldMobId(Gonberry, 3), // Vermilion-eared Nobberry
                        },
                        new[]
                        {
                            new BattlefieldMobId(Gonberry, 7), // Sable-tongued Gonberry
                            new BattlefieldMobId(Gonberry, 8), // Virid-faced Shanberry
                            new BattlefieldMobId(Gonberry, 9), // Cyaneous-toed Yallberry
                            new BattlefieldMobId(Gonberry, 10), // Vermilion-eared Nobberry
                        },
                        new[]
                        {
                            new BattlefieldMobId(Gonberry, 14), // Sable-tongued Gonberry
                            new BattlefieldMobId(Gonberry, 15), // Virid-faced Shanberry
                            new BattlefieldMobId(Gonberry, 16), // Cyaneous-toed Yallberry
                            new BattlefieldMobId(Gonberry, 17), // Vermilion-eared Nobberry
                        },
                    },

                    Superlink = true,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Gonberry, 5) }, // Tonberry's Elemental
                        new[] { new BattlefieldMobId(Gonberry, 12) }, // Tonberry's Elemental
                        new[] { new BattlefieldMobId(Gonberry, 19) }, // Tonberry's Elemental
                    },
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Gonberry, 6) }, // Tonberry's Avatar
                        new[] { new BattlefieldMobId(Gonberry, 13) }, // Tonberry's Avatar
                        new[] { new BattlefieldMobId(Gonberry, 20) }, // Tonberry's Avatar
                    },

                    Spawned = false,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 18000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.DarkTorque, 2500 },
                    { Item.ElementalTorque, 2500 },
                    { Item.HealingTorque, 2500 },
                    { Item.WindTorque, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.PlatinumBeastcoin, 5000 },
                    { Item.FireSpiritPact, 1000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 1000 },
                    { Item.ScrollOfPhalanx, 1000 },
                    { Item.ScrollOfRaiseIi, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.PlatinumBeastcoin, 5000 },
                    { Item.ChunkOfGoldOre, 500 },
                    { Item.ChunkOfDarksteelOre, 500 },
                    { Item.ChunkOfDarkOre, 500 },
                    { Item.ChunkOfEarthOre, 500 },
                    { Item.ChunkOfFireOre, 500 },
                    { Item.ChunkOfIceOre, 500 },
                    { Item.ChunkOfLightOre, 500 },
                    { Item.ChunkOfLightningOre, 500 },
                    { Item.ChunkOfWaterOre, 500 },
                    { Item.ChunkOfWindOre, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.EnfeeblingTorque, 2500 },
                    { Item.EvasionTorque, 2500 },
                    { Item.GuardingTorque, 2500 },
                    { Item.SummoningTorque, 2500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.Aquamarine, 400 },
                    { Item.Chrysoberyl, 400 },
                    { Item.Fluorite, 400 },
                    { Item.Jadeite, 400 },
                    { Item.Moonstone, 400 },
                    { Item.Painite, 400 },
                    { Item.Sunstone, 400 },
                    { Item.Zircon, 400 },
                    { Item.BlackRock, 400 },
                    { Item.BlueRock, 400 },
                    { Item.GreenRock, 400 },
                    { Item.PurpleRock, 400 },
                    { Item.RedRock, 400 },
                    { Item.TranslucentRock, 400 },
                    { Item.WhiteRock, 400 },
                    { Item.YellowRock, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.SteelIngot, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.CoralFragment, 400 },
                    { Item.HiReraiser, 200 },
                    { Item.VileElixirP1, 200 },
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
