// Early Bird Catches the Wyrm (Balga's Dais, KSNM99, Themis Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/early_bird_catches_the_wyrm.lua (quest rework C3, B2). A plain Battlefield: index
// 11, 30 minutes for 18, the Themis Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Wyrm is the essential mobs, whose deaths open the armoury crate
// with the 11 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class EarlyBirdCatchesTheWyrm : BattlefieldScript
    {
        public EarlyBirdCatchesTheWyrm() : base("EARLY_BIRD_CATCHES_THE_WYRM") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/early_bird_catches_the_wyrm";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.EarlyBirdCatchesTheWyrm,
            MaxPlayers = 18,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 11,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.ThemisOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Wyrm" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 32000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.JugOfHoneyWine, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.LibationAbjuration, 2500 },
                    { Item.Guespiere, 1250 },
                    { Item.HavocScythe, 1250 },
                    { Item.LeopardAxe, 1250 },
                    { Item.NokizaruShuriken, 1250 },
                    { Item.Shinsoku, 1250 },
                    { Item.SomnusSigna, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.OblationAbjuration, 2500 },
                    { Item.BayardsSword, 1250 },
                    { Item.Dreizack, 1250 },
                    { Item.GrimStaff, 1250 },
                    { Item.GrosveneursBow, 1250 },
                    { Item.Stylet, 1250 },
                    { Item.Unsho, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.DragonHeart, 5200 },
                    { Item.SliceOfDragonMeat, 3500 },
                    { Item.Juggernaut, 800 },
                    { Item.SpeedBelt, 500 },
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
                    { Item.WyrmBeard, 2500 },
                    { Item.LockOfSirensHair, 7500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MindPotion, 1250 },
                    { Item.IntelligencePotion, 1250 },
                    { Item.CharismaPotion, 1250 },
                    { Item.IcarusWing, 1250 },
                    { Item.SquareOfRaxa, 2500 },
                    { Item.PrelaticPole, 2500 },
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
