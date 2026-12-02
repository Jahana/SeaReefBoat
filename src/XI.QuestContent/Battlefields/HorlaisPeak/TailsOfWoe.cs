// Tails of Woe (Horlais Peak, BCNM40, Star Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/tails_of_woe.lua (quest rework C3, B3). A plain Battlefield: index 1, 30 minutes
// for 6, level cap 40, the Star Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. One group by id per area (Helltail Harry and seven Cottontails),
// superlinked, its allDeath handleAllMonstersDefeated: the area's armoury crate (armouryCrates) with the 6 loot groups
// below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class TailsOfWoe : BattlefieldScript
    {
        public TailsOfWoe() : base("TAILS_OF_WOE") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/tails_of_woe";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.TailsOfWoe,
            MaxPlayers = 6,
            LevelCap = 40,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.StarOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 8) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 17) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 26) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 1),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 2),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 3),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 4),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 5),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 6),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 7),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 9),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 10),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 11),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 12),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 13),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 14),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 15),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 16),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 18),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 19),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 20),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 21),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 22),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 23),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 24),
                            new BattlefieldMobId(Mob.HorlaisPeak.HELLTAIL_HARRY, 25),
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
                    { Item.DruidsRope, 5000 },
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
                    { Item.AegisRing, 5000 },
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
                    { Item.BlitzRing, 5000 },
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
                    { Item.TundraMantle, 5000 },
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
