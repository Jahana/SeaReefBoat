// Charming Trio (Balga's Dais, BCNM20, Cloudy Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/charming_trio.lua (quest rework C3, B2). A plain Battlefield: index 9, 15 minutes
// for 3, level cap 20, the Cloudy Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Prune, Pepper, Phoedme are the essential mobs, whose deaths open the
// armoury crate with the 7 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class CharmingTrio : BattlefieldScript
    {
        public CharmingTrio() : base("CHARMING_TRIO") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/charming_trio";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.CharmingTrio,
            MaxPlayers = 3,
            LevelCap = 20,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 9,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CloudyOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Prune", "Pepper", "Phoedme" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 1500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.MythrilBeastcoin, 2000 },
                    { Item.SquareOfCottonCloth, 500 },
                    { Item.SquareOfWoolCloth, 500 },
                    { Item.SquareOfGrassCloth, 500 },
                    { Item.SquareOfLinenCloth, 500 },
                    { Item.Gunromaru, 750 },
                    { Item.Ganko, 750 },
                    { Item.PlatoonBow, 750 },
                    { Item.PlatoonCutter, 750 },
                    { Item.PlatoonDisc, 750 },
                    { Item.PlatoonEdge, 750 },
                    { Item.PlatoonGun, 750 },
                    { Item.PlatoonMace, 750 },
                    { Item.PlatoonPole, 750 },
                    { Item.PlatoonSpatha, 750 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.VialOfFiendBlood, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 4000 },
                    { Item.VialOfFiendBlood, 2000 },
                    { Item.JarOfToadOil, 2000 },
                    { Item.VialOfBeastmanBlood, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Potion, 3500 },
                    { Item.PotionP1, 3500 },
                    { Item.AirSpiritPact, 2500 },
                    { Item.ScrollOfDrain, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MannequinHands, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9500 },
                    { Item.MannequinHead, 500 },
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
