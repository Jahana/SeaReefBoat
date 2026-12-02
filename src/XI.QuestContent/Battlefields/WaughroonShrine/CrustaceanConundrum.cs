// Crustacean Conundrum (Waughroon Shrine, BCNM20, Cloudy Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/crustacean_conundrum.lua (quest rework C3, B4). A plain Battlefield: index 10,
// 15 minutes for 3, level cap 20, the Cloudy Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn
// orb refused (ORB_IS_CRACKED), Burning_Circle the exit. Heavy_Metal_Crab, Metal_Crab are the essential mobs, whose
// deaths open the armoury crate with the 7 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class CrustaceanConundrum : BattlefieldScript
    {
        public CrustaceanConundrum() : base("CRUSTACEAN_CONUNDRUM") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/crustacean_conundrum";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.CrustaceanConundrum,
            MaxPlayers = 3,
            LevelCap = 20,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 10,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CloudyOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Heavy_Metal_Crab", "Metal_Crab" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 1500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.MythrilBeastcoin, 2000 },
                    { Item.BronzeSheet, 1000 },
                    { Item.BronzeIngot, 1000 },
                    { Item.PlatoonCesti, 750 },
                    { Item.PlatoonDagger, 750 },
                    { Item.PlatoonAxe, 750 },
                    { Item.PlatoonBow, 750 },
                    { Item.PlatoonLance, 750 },
                    { Item.PlatoonSword, 750 },
                    { Item.PlatoonMace, 750 },
                    { Item.PlatoonZaghnal, 750 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.SliceOfLandCrabMeat, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.CrabShell, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BeetleQuiver, 5000 },
                    { Item.JugOfFishOilBroth, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MannequinBody, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9500 },
                    { Item.MannequinHands, 500 },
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
