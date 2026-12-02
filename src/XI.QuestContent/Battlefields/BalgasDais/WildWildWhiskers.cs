// Wild Wild Whiskers (Balga's Dais, BCNM60, Moon Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/wild_wild_whiskers.lua (quest rework C3, B2). A plain Battlefield: index 14, 15
// minutes for 3, level cap 60, the Moon Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Macan_Gadangan is the essential mobs, whose deaths open the
// armoury crate with the 9 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class WildWildWhiskers : BattlefieldScript
    {
        public WildWildWhiskers() : base("WILD_WILD_WHISKERS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/wild_wild_whiskers";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.WildWildWhiskers,
            MaxPlayers = 3,
            LevelCap = 60,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 14,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Macan_Gadangan" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 15000 },
                },
                Rolled(3, new BattlefieldLootGroup
                {
                    { Item.HighQualityCoeurlHide, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.ChunkOfAdamanOre, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.HermesQuencher, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.IcarusWing, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.GleemansBelt, 3500 },
                    { Item.PenitentsRope, 6500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.TeleportRingMea, 5000 },
                    { Item.TeleportRingYhoat, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9500 },
                    { Item.WalkureMask, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.RedRock, 400 },
                    { Item.YellowRock, 400 },
                    { Item.BlueRock, 400 },
                    { Item.GreenRock, 400 },
                    { Item.TranslucentRock, 400 },
                    { Item.PurpleRock, 400 },
                    { Item.WhiteRock, 400 },
                    { Item.BlackRock, 400 },
                    { Item.Aquamarine, 400 },
                    { Item.Chrysoberyl, 400 },
                    { Item.Fluorite, 400 },
                    { Item.Jadeite, 400 },
                    { Item.Moonstone, 400 },
                    { Item.Painite, 400 },
                    { Item.Sunstone, 400 },
                    { Item.Zircon, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.SteelIngot, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.HiReraiser, 600 },
                    { Item.VileElixirP1, 600 },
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
