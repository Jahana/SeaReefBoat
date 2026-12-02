// Kindred Spirits (Throne Room), a line-for-line port of
// scripts/battlefields/Throne_Room/kindred_spirits.lua (quest rework C3, B6). A plain Battlefield: index 2, 30 minutes
// for 6, level cap 60, the Moon Orb traded to _4l1 and worn on entry (A_CRACK_HAS_FORMED), a worn one refused
// (ORB_IS_CRACKED), _4l2 to _4l4 the exit. Three groups by id per area: the four demons, superlinked, whose allDeath is
// handleAllMonstersDefeated (the area's armoury crate, armouryCrates, with the 5 loot groups below), their elemental
// (the group's spawned left out) and their avatar (spawned false). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ThroneRoom
{
    public sealed class KindredSpirits : BattlefieldScript
    {
        public KindredSpirits() : base("KINDRED_SPIRITS") { }

        // ID.mob.GRAND_MARQUIS_CHOMIEL
        const string Chomiel = Mob.ThroneRoom.GRAND_MARQUIS_CHOMIEL;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Throne_Room/kindred_spirits";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.ThroneRoom,
            BattlefieldId = Battlefield.KindredSpirits,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.ThroneRoom._4l1 },
            ExitNpcs = new[] { Npc.ThroneRoom._4l2, Npc.ThroneRoom._4l3, Npc.ThroneRoom._4l4 },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.ThroneRoom.A_CRACK_HAS_FORMED,
                WornMessage = Text.ThroneRoom.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Chomiel, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Chomiel, 11) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Chomiel, 18) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Chomiel), // Grand Marquis Chomiel
                            new BattlefieldMobId(Chomiel, 1), // Duke Amduscias
                            new BattlefieldMobId(Chomiel, 2), // Count Andromalius
                            new BattlefieldMobId(Chomiel, 3), // Duke Dantalian
                        },
                        new[]
                        {
                            new BattlefieldMobId(Chomiel, 7), // Grand Marquis Chomiel
                            new BattlefieldMobId(Chomiel, 8), // Duke Amduscias
                            new BattlefieldMobId(Chomiel, 9), // Count Andromalius
                            new BattlefieldMobId(Chomiel, 10), // Duke Dantalian
                        },
                        new[]
                        {
                            new BattlefieldMobId(Chomiel, 14), // Grand Marquis Chomiel
                            new BattlefieldMobId(Chomiel, 15), // Duke Amduscias
                            new BattlefieldMobId(Chomiel, 16), // Count Andromalius
                            new BattlefieldMobId(Chomiel, 17), // Duke Dantalian
                        },
                    },

                    Superlink = true,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Chomiel, 5) }, // Demons Elemental
                        new[] { new BattlefieldMobId(Chomiel, 12) }, // Demons Elemental
                        new[] { new BattlefieldMobId(Chomiel, 19) }, // Demons Elemental
                    },
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Chomiel, 6) }, // Demons Avatar
                        new[] { new BattlefieldMobId(Chomiel, 13) }, // Demons Avatar
                        new[] { new BattlefieldMobId(Chomiel, 20) }, // Demons Avatar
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
                Rolled(3, new BattlefieldLootGroup
                {
                    { Item.ArchalaussPole, 500 },
                    { Item.AramissRapier, 500 },
                    { Item.ChickenKnife, 500 },
                    { Item.DominionMace, 500 },
                    { Item.Dragvandil, 500 },
                    { Item.FeyWand, 500 },
                    { Item.ForsetisAxe, 500 },
                    { Item.HamelinFlute, 500 },
                    { Item.KabrakansAxe, 500 },
                    { Item.Sarnga, 500 },
                    { Item.SpartanCesti, 500 },
                    { Item.VassagosScythe, 500 },
                    { Item.Armbrust, 800 },
                    { Item.LightBoomerang, 800 },
                    { Item.Omokage, 800 },
                    { Item.Sairen, 800 },
                    { Item.SchwarzLance, 800 },
                }),
                new BattlefieldLootGroup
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
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfReraiseIi, 2500 },
                    { Item.ScrollOfFireIii, 2500 },
                    { Item.ScrollOfCarnageElegy, 2500 },
                    { Item.IceSpiritPact, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.DemonSkull, 10000 },
                },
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
