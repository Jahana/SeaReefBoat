// Prehistoric Pigeons (Waughroon Shrine, KSNM30, Atropos Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/prehistoric_pigeons.lua (quest rework C3, B4). A plain Battlefield: index 18,
// 30 minutes for 6, no level cap, the Atropos Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn
// orb refused (ORB_IS_CRACKED), Burning_Circle the exit. Titanis_Max, Titanis_Jax, Titanis_Xax, Titanis_Dax are the
// essential mobs, whose deaths open the armoury crate with the 7 loot groups below. The file overrides no framework
// method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class PrehistoricPigeons : BattlefieldScript
    {
        public PrehistoricPigeons() : base("PREHISTORIC_PIGEONS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/prehistoric_pigeons";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.PrehistoricPigeons,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 18,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.AtroposOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Titanis_Max", "Titanis_Jax", "Titanis_Xax", "Titanis_Dax" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MichishibaNoTsuyu, 2500 },
                    { Item.Dissector, 2500 },
                    { Item.Coffinmaker, 2500 },
                    { Item.Gravedigger, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.DamascusIngot, 2000 },
                    { Item.GiantBirdPlume, 4000 },
                    { Item.ClaymoreGrip, 1000 },
                    { Item.PoleGrip, 1000 },
                    { Item.SpearStrap, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AdamanIngot, 2500 },
                    { Item.OrichalcumIngot, 2500 },
                    { Item.TitanisEarring, 5000 },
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
    }
}
