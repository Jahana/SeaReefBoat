// The Hills are Alive (Waughroon Shrine, KSNM99, Themis Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/hills_are_alive.lua (quest rework C3, B4). A plain Battlefield: index 12, 30
// minutes for 18, no level cap, the Themis Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Tartaruga_Gigante is the essential group, whose deaths open the
// armoury crate with the 11 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class HillsAreAlive : BattlefieldScript
    {
        public HillsAreAlive() : base("HILLS_ARE_ALIVE") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/hills_are_alive";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.HillsAreAlive,
            MaxPlayers = 18,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 12,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.ThemisOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Tartaruga_Gigante" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 32000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ClumpOfBluePondweed, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.LibationAbjuration, 2500 },
                    { Item.HavocScythe, 1250 },
                    { Item.Kriegsbeil, 1250 },
                    { Item.LeopardAxe, 1250 },
                    { Item.MeteorCesti, 1250 },
                    { Item.PurgatoryMace, 1250 },
                    { Item.SomnusSigna, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.OblationAbjuration, 2500 },
                    { Item.GawainsAxe, 1250 },
                    { Item.GrimStaff, 1250 },
                    { Item.GrosveneursBow, 1250 },
                    { Item.HarlequinsHorn, 1250 },
                    { Item.Stylet, 1250 },
                    { Item.ZenPole, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AdamanChain, 4500 },
                    { Item.AdamantoiseShell, 4250 },
                    { Item.PieceOfAngelSkin, 750 },
                    { Item.StriderBoots, 500 },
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
                    { Item.AdamantoiseEgg, 2500 },
                    { Item.AdamanChain, 3000 },
                    { Item.AgilityPotion, 1125 },
                    { Item.DexterityPotion, 1125 },
                    { Item.StrengthPotion, 1125 },
                    { Item.VitalityPotion, 1125 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MindPotion, 1250 },
                    { Item.IntelligencePotion, 1250 },
                    { Item.CharismaPotion, 1250 },
                    { Item.IcarusWing, 1250 },
                    { Item.ChunkOfAdamanOre, 625 },
                    { Item.ChunkOfDarksteelOre, 625 },
                    { Item.ChunkOfOrichalcumOre, 625 },
                    { Item.ChunkOfPlatinumOre, 625 },
                    { Item.PrincelySword, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.HiEtherP3, 2500 },
                    { Item.HiPotionP3, 2500 },
                    { Item.HiReraiser, 2500 },
                    { Item.VileElixirP1, 2500 },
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
                new BattlefieldLootGroup
                {
                    { Item.DivineLog, 1000 },
                    { Item.LacquerTreeLog, 2500 },
                    { Item.PetrifiedLog, 6000 },
                    { Item.SquareOfShiningCloth, 500 },
                },
            },
        };
    }
}
