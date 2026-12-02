// Royal Jelly (Waughroon Shrine, BCNM40, Star Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/royal_jelly.lua (quest rework C3, B4). A plain Battlefield: index 13, 15
// minutes for 3, level cap 40, the Star Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Two essential groups: the Queen Jelly, spawned false
// (content.groups[1].spawned = false after the call: the Princess Jellies' mob script spawns her with their HP once
// every live Princess stands in the arena's centre), and the eight Princess Jellies; either group's death opens the
// armoury crate with the 7 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class RoyalJelly : BattlefieldScript
    {
        public RoyalJelly() : base("ROYAL_JELLY") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/royal_jelly";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.RoyalJelly,
            MaxPlayers = 3,
            LevelCap = 40,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 13,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.StarOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs =
            {
                // base queens that must be dead to get win, but doesn't start spawned
                new BattlefieldEssentialMobs { Mobs = new[] { "Queen_Jelly" }, Spawned = false },
                new[] { "Princess_Jelly" },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9000 },
                    { Item.ArchersRing, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MarksmansRing, 4000 },
                    { Item.DuskyStaff, 1000 },
                    { Item.HimmelStock, 1000 },
                    { Item.SealedMace, 1000 },
                    { Item.ShikarBow, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ManaRing, 4000 },
                    { Item.GrudgeSword, 1000 },
                    { Item.DeSaintresAxe, 1000 },
                    { Item.BuzzardTuck, 1000 },
                    { Item.ScrollOfUtsusemiNi, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfIceSpikes, 2500 },
                    { Item.ScrollOfRefresh, 2000 },
                    { Item.ScrollOfUtsusemiNi, 1500 },
                    { Item.MythrilBeastcoin, 1000 },
                    { Item.GoldBeastcoin, 1000 },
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
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.VileElixir, 100 },
                    { Item.Reraiser, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.FireSpiritPact, 2000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 2000 },
                    { Item.ScrollOfPhalanx, 2000 },
                    { Item.SteelSheet, 1500 },
                    { Item.SteelIngot, 1500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.VialOfSlimeOil, 10000 },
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
