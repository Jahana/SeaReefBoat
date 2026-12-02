// Horns of War (Horlais Peak, KSNM, Themis Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/horns_of_war.lua (quest rework C3, B3). A plain Battlefield: index 11, 30 minutes
// for 18, no level cap, the Themis Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Chlevnik is the essential mob, whose death opens the armoury crate with
// the 11 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class HornsOfWar : BattlefieldScript
    {
        public HornsOfWar() : base("HORNS_OF_WAR") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/horns_of_war";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.HornsOfWar,
            MaxPlayers = 18,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 11,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.ThemisOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Chlevnik" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 1000, 32000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BeastlyShank, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.LibationAbjuration, 2500 },
                    { Item.Kriegsbeil, 1250 },
                    { Item.Shinsoku, 1250 },
                    { Item.NokizaruShuriken, 1250 },
                    { Item.Guespiere, 1250 },
                    { Item.PurgatoryMace, 1250 },
                    { Item.MeteorCesti, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.OblationAbjuration, 2500 },
                    { Item.Unsho, 1250 },
                    { Item.HarlequinsHorn, 1250 },
                    { Item.Dreizack, 1250 },
                    { Item.GawainsAxe, 1250 },
                    { Item.ZenPole, 1250 },
                    { Item.BayardsSword, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BehemothHide, 5500 },
                    { Item.BehemothHorn, 4000 },
                    { Item.HealingStaff, 500 },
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
                    { Item.BehemothTongue, 2500 },
                    { Item.BehemothHorn, 3000 },
                    { Item.StrengthPotion, 1125 },
                    { Item.DexterityPotion, 1125 },
                    { Item.AgilityPotion, 1125 },
                    { Item.VitalityPotion, 1125 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MindPotion, 1250 },
                    { Item.IntelligencePotion, 1250 },
                    { Item.CharismaPotion, 1250 },
                    { Item.IcarusWing, 1250 },
                    { Item.Emerald, 625 },
                    { Item.Spinel, 625 },
                    { Item.Ruby, 625 },
                    { Item.Diamond, 625 },
                    { Item.AngelLyre, 2500 },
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
