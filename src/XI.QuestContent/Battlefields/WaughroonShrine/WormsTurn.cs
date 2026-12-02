// The Worm's Turn (Waughroon Shrine, BCNM40, Star Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/worms_turn.lua (quest rework C3, B4). A plain Battlefield: index 1, 30 minutes
// for 6, level cap 40, the Star Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. One group by id per area (Flayer Franz and fifteen Flesh Eaters),
// superlinked, its allDeath handleAllMonstersDefeated: the area's armoury crate (armouryCrates) with the 6 loot groups
// below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class WormsTurn : BattlefieldScript
    {
        public WormsTurn() : base("WORMS_TURN") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/worms_turn";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.WormsTurn,
            MaxPlayers = 6,
            LevelCap = 40,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.StarOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 16) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 33) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 50) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 1),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 2),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 3),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 4),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 5),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 6),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 7),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 8),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 9),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 10),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 11),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 12),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 13),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 14),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 15),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 17),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 18),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 19),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 20),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 21),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 22),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 23),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 24),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 25),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 26),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 27),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 28),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 29),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 30),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 31),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 32),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 34),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 35),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 36),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 37),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 38),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 39),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 40),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 41),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 42),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 43),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 44),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 45),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 46),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 47),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 48),
                            new BattlefieldMobId(Mob.WaughroonShrine.FLAYER_FRANZ, 49),
                        },
                    },
                    Superlink = true,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 6000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.SpiritTorque, 5000 },
                    { Item.GoldBeastcoin, 250 },
                    { Item.MythrilBeastcoin, 250 },
                    { Item.BlackRock, 250 },
                    { Item.BlueRock, 250 },
                    { Item.GreenRock, 250 },
                    { Item.PurpleRock, 250 },
                    { Item.RedRock, 250 },
                    { Item.TranslucentRock, 250 },
                    { Item.WhiteRock, 250 },
                    { Item.YellowRock, 250 },
                    { Item.Ametrine, 250 },
                    { Item.BlackPearl, 250 },
                    { Item.Garnet, 250 },
                    { Item.Goshenite, 250 },
                    { Item.Pearl, 250 },
                    { Item.Peridot, 250 },
                    { Item.Sphene, 250 },
                    { Item.Turquoise, 250 },
                    { Item.OakLog, 250 },
                    { Item.VileElixir, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.NemesisEarring, 5000 },
                    { Item.GoldBeastcoin, 250 },
                    { Item.MythrilBeastcoin, 250 },
                    { Item.BlackRock, 250 },
                    { Item.BlueRock, 250 },
                    { Item.GreenRock, 250 },
                    { Item.PurpleRock, 250 },
                    { Item.RedRock, 250 },
                    { Item.TranslucentRock, 250 },
                    { Item.WhiteRock, 250 },
                    { Item.YellowRock, 250 },
                    { Item.Ametrine, 250 },
                    { Item.BlackPearl, 250 },
                    { Item.Garnet, 250 },
                    { Item.Goshenite, 250 },
                    { Item.Pearl, 250 },
                    { Item.Peridot, 250 },
                    { Item.Sphene, 250 },
                    { Item.Turquoise, 250 },
                    { Item.OakLog, 250 },
                    { Item.Reraiser, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.EarthMantle, 5000 },
                    { Item.GoldBeastcoin, 250 },
                    { Item.MythrilBeastcoin, 250 },
                    { Item.BlackRock, 250 },
                    { Item.BlueRock, 250 },
                    { Item.GreenRock, 250 },
                    { Item.PurpleRock, 250 },
                    { Item.RedRock, 250 },
                    { Item.TranslucentRock, 250 },
                    { Item.WhiteRock, 250 },
                    { Item.YellowRock, 250 },
                    { Item.Ametrine, 250 },
                    { Item.BlackPearl, 250 },
                    { Item.Garnet, 250 },
                    { Item.Goshenite, 250 },
                    { Item.Pearl, 250 },
                    { Item.Peridot, 250 },
                    { Item.Sphene, 250 },
                    { Item.Turquoise, 250 },
                    { Item.RosewoodLog, 250 },
                    { Item.OakLog, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.StrikeShield, 5000 },
                    { Item.GoldBeastcoin, 250 },
                    { Item.MythrilBeastcoin, 250 },
                    { Item.BlackRock, 250 },
                    { Item.BlueRock, 250 },
                    { Item.GreenRock, 250 },
                    { Item.PurpleRock, 250 },
                    { Item.RedRock, 250 },
                    { Item.TranslucentRock, 250 },
                    { Item.WhiteRock, 250 },
                    { Item.YellowRock, 250 },
                    { Item.Ametrine, 250 },
                    { Item.BlackPearl, 250 },
                    { Item.Garnet, 250 },
                    { Item.Goshenite, 250 },
                    { Item.Pearl, 250 },
                    { Item.Peridot, 250 },
                    { Item.Sphene, 250 },
                    { Item.Turquoise, 250 },
                    { Item.RosewoodLog, 250 },
                    { Item.OakLog, 250 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.ScrollOfIceSpikes, 500 },
                    { Item.ScrollOfRefresh, 3000 },
                    { Item.ScrollOfUtsusemiNi, 1500 },
                    { Item.FireSpiritPact, 1500 },
                    { Item.ScrollOfAbsorbStr, 500 },
                    { Item.ScrollOfErase, 1500 },
                    { Item.ScrollOfPhalanx, 1500 },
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
