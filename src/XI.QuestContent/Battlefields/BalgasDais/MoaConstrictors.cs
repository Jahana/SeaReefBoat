// Moa Constrictors (Balga's Dais, KSNM, Atropos Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/moa_constrictors.lua (quest rework C3, B2). A plain Battlefield: index 17, 30
// minutes for 6, the Atropos Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Giant_Moa is the essential mobs, whose deaths open the armoury crate with
// the 8 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class MoaConstrictors : BattlefieldScript
    {
        public MoaConstrictors() : base("MOA_CONSTRICTORS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/moa_constrictors";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.MoaConstrictors,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 17,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.AtroposOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Giant_Moa" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.CockatriceSkin, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.Expunger, 2500 },
                    { Item.HeartSnatcher, 2500 },
                    { Item.Morgenstern, 2500 },
                    { Item.Gravedigger, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3000 },
                    { Item.DodoSkin, 3000 },
                    { Item.ClaymoreGrip, 1000 },
                    { Item.PoleGrip, 1000 },
                    { Item.SpearStrap, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AdamanIngot, 2500 },
                    { Item.OrichalcumIngot, 2500 },
                    { Item.AbsorbingShield, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.EvokersBoots, 2500 },
                    { Item.OstregerMitts, 2500 },
                    { Item.PinealHat, 2500 },
                    { Item.TrackersKecks, 2500 },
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
