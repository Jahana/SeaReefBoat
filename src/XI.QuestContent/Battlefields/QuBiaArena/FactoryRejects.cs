// Factory Rejects (Qu'Bia Arena, BCNM40, Star Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/factory_rejects.lua (quest rework C3, B5). A plain Battlefield: index 13, 30 minutes
// for 6, level cap 40, the Star Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Two groups by id per area, both superlink group 1: the Doll Factory, and
// the five Generic Dolls, spawned false (the Factory's mob script calls them one by one; each doll's onMobSpawn counts
// the battlefield's dollsSpawned), whose allDeath is the file's own function (DollsDeath): the win
// (handleAllMonstersDefeated, the area's armoury crate, armouryCrates, with the 7 loot groups below) once dollsSpawned
// is 5 or more.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class FactoryRejects : BattlefieldScript
    {
        public FactoryRejects() : base("FACTORY_REJECTS") { }

        // ID.mob.DOLL_FACTORY
        const string Factory = Mob.QubiaArena.DOLL_FACTORY;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/factory_rejects";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.FactoryRejects,
            MaxPlayers = 6,
            LevelCap = 40,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 13,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.StarOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Factory, 6) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Factory, 13) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Factory, 20) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Factory) },
                        new[] { new BattlefieldMobId(Factory, 7) },
                        new[] { new BattlefieldMobId(Factory, 14) },
                    },
                    SuperlinkGroup = 1,
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Factory, 1),
                            new BattlefieldMobId(Factory, 2),
                            new BattlefieldMobId(Factory, 3),
                            new BattlefieldMobId(Factory, 4),
                            new BattlefieldMobId(Factory, 5),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Factory, 8),
                            new BattlefieldMobId(Factory, 9),
                            new BattlefieldMobId(Factory, 10),
                            new BattlefieldMobId(Factory, 11),
                            new BattlefieldMobId(Factory, 12),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Factory, 15),
                            new BattlefieldMobId(Factory, 16),
                            new BattlefieldMobId(Factory, 17),
                            new BattlefieldMobId(Factory, 18),
                            new BattlefieldMobId(Factory, 19),
                        },
                    },
                    AllDeath = DollsDeath,
                    SuperlinkGroup = 1,
                    Spawned = false,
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
                    { Item.JongleursDagger, 1000 },
                    { Item.DuskyStaff, 1000 },
                    { Item.Raifu, 1000 },
                    { Item.BuzzardTuck, 1000 },
                    { Item.AgileMantle, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.VileElixir, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BehourdLance, 1000 },
                    { Item.Ohaguro, 1000 },
                    { Item.Kagehide, 1000 },
                    { Item.ScrollOfErase, 1000 },
                    { Item.RearguardMantle, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.Reraiser, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfIceSpikes, 3000 },
                    { Item.ScrollOfRefresh, 2000 },
                    { Item.ScrollOfUtsusemiNi, 2000 },
                    { Item.GoldBeastcoin, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.FireSpiritPact, 2000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 2000 },
                    { Item.ScrollOfPhalanx, 2000 },
                    { Item.PetrifiedLog, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.DollShard, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.VialOfMercury, 10000 },
                },
            },
        };

        // the second group's allDeath, the file's own function(battlefield, mob)
        static void DollsDeath(IBattlefieldContext q, IBattlefieldMob mob)
        {
            // Win when all 5 dolls have been killed
            if (q.Battlefield.LocalVar("dollsSpawned") >= 5)
            {
                q.Framework.HandleAllMonstersDefeated(mob);
            }
        }
    }
}
