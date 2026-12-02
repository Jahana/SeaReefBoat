// Up in Arms (Waughroon Shrine, BCNM60, Moon Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/up_in_arms.lua (quest rework C3, B4). A plain Battlefield: index 15, 15 minutes
// for 3, level cap 60, the Moon Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Fee is the essential group, whose deaths open the armoury crate with the 8
// loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class UpInArms : BattlefieldScript
    {
        public UpInArms() : base("UP_IN_ARMS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/up_in_arms";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.UpInArms,
            MaxPlayers = 3,
            LevelCap = 60,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 15,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Fee" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 15000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BlackPearl, 10000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.Pearl, 10000 },
                }),
                Rolled(3, new BattlefieldLootGroup
                {
                    { Item.PieceOfOxblood, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.TeleportRingAltep, 5000 },
                    { Item.TeleportRingDem, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AjariBeadNecklace, 4750 },
                    { Item.PhilomathStole, 4750 },
                    { Item.WalkureMask, 500 },
                },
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
                    { Item.None, 9999 },
                    { Item.KrakenClub, 1 },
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
