// Double Dragonian (Horlais Peak, KSNM, Clotho Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/double_dragonian.lua (quest rework C3, B3). A plain Battlefield: index 15, 30
// minutes for 6, no level cap, the Clotho Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Dragonian_Berzerker and Dragonian_Minstrel are the essential mobs,
// whose deaths open the armoury crate with the 8 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class DoubleDragonian : BattlefieldScript
    {
        public DoubleDragonian() : base("DOUBLE_DRAGONIAN") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/double_dragonian";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.DoubleDragonian,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 15,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.ClothoOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Dragonian_Berzerker", "Dragonian_Minstrel" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Subduer, 2500 },
                    { Item.Dissector, 2500 },
                    { Item.Destroyers, 2500 },
                    { Item.HeartSnatcher, 2500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.None, 7000 },
                    { Item.DragonHeart, 1500 },
                    { Item.SliceOfDragonMeat, 1500 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.None, 6000 },
                    { Item.SpearStrap, 1500 },
                    { Item.SwordStrap, 1500 },
                    { Item.PoleGrip, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MinuetEarring, 5000 },
                    { Item.AdamanIngot, 2500 },
                    { Item.OrichalcumIngot, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Durandal, 2500 },
                    { Item.HoplitesHarpe, 2500 },
                    { Item.SorrowfulHarp, 2500 },
                    { Item.AttilasEarring, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChunkOfDarksteelOre, 500 },
                    { Item.ChunkOfGoldOre, 500 },
                    { Item.ChunkOfMythrilOre, 500 },
                    { Item.ChunkOfPlatinumOre, 500 },
                    { Item.EbonyLog, 500 },
                    { Item.MahoganyLog, 500 },
                    { Item.PetrifiedLog, 500 },
                    { Item.PhilosophersStone, 500 },
                    { Item.SpoolOfGoldThread, 500 },
                    { Item.SquareOfRainbowCloth, 500 },
                    { Item.SquareOfRaxa, 500 },
                    { Item.CoralFragment, 500 },
                    { Item.DemonHorn, 500 },
                    { Item.HandfulOfWyvernScales, 500 },
                    { Item.RamHorn, 500 },
                    { Item.SlabOfGranite, 500 },
                    { Item.Reraiser, 500 },
                    { Item.HiReraiser, 500 },
                    { Item.VileElixir, 500 },
                    { Item.VileElixirP1, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.VialOfBlackBeetleBlood, 625 },
                    { Item.SquareOfDamasceneCloth, 625 },
                    { Item.DamascusIngot, 625 },
                    { Item.SpoolOfMalboroFiber, 625 },
                    { Item.PhilosophersStone, 2000 },
                    { Item.PhoenixFeather, 3500 },
                    { Item.SquareOfRaxa, 2000 },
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
