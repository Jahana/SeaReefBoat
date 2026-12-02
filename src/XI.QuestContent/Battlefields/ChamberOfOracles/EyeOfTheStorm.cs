// Eye of the Storm (Chamber of Oracles), a line-for-line port of
// scripts/battlefields/Chamber_of_Oracles/eye_of_the_storm.lua (quest rework C3, B6). A plain Battlefield: index 6, 30
// minutes for 6, no level cap, the Lachesis Orb traded to SC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn
// one refused (ORB_IS_CRACKED), Shimmering_Circle the exit. Radiant_Wyvern, Blizzard_Wyvern, Lightning_Wyvern,
// Chaos_Wyvern are the essential mobs, whose deaths open the armoury crate with the 9 loot groups below. The file
// overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ChamberOfOracles
{
    public sealed class EyeOfTheStorm : BattlefieldScript
    {
        public EyeOfTheStorm() : base("EYE_OF_THE_STORM") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Chamber_of_Oracles/eye_of_the_storm";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.ChamberOfOracles,
            BattlefieldId = Battlefield.EyeOfTheStorm,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 6,
            EntryNpcs = new[] { Npc.ChamberOfOracles.SCEntrance },
            ExitNpcs = new[] { Npc.ChamberOfOracles.ShimmeringCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.LachesisOrb },
                WearMessage = Text.ChamberOfOracles.A_CRACK_HAS_FORMED,
                WornMessage = Text.ChamberOfOracles.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Radiant_Wyvern", "Blizzard_Wyvern", "Lightning_Wyvern", "Chaos_Wyvern" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.WyvernWing, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.WyvernSkin, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BalinsSword, 1875 },
                    { Item.ThanatosBaselard, 1875 },
                    { Item.WoodvillesAxe, 1875 },
                    { Item.WyvernPerch, 1875 },
                    { Item.DamascusIngot, 625 },
                    { Item.SpoolOfMalboroFiber, 625 },
                    { Item.SquareOfDamasceneCloth, 625 },
                    { Item.VialOfBlackBeetleBlood, 625 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Bourdonasse, 2500 },
                    { Item.PoleGrip, 2000 },
                    { Item.SwordStrap, 1500 },
                    { Item.ClaymoreGrip, 1500 },
                    { Item.VileElixirP1, 1250 },
                    { Item.VileElixir, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 1500 },
                    { Item.SchiltronSpear, 1500 },
                    { Item.TaillefersDagger, 1500 },
                    { Item.Unji, 1500 },
                    { Item.ZiskasCrossbow, 1500 },
                    { Item.LightSpiritPact, 500 },
                    { Item.ScrollOfCureV, 500 },
                    { Item.ScrollOfRaiseIii, 500 },
                    { Item.ScrollOfShellIv, 500 },
                    { Item.ScrollOfThunderIii, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChunkOfDarksteelOre, 550 },
                    { Item.ChunkOfGoldOre, 560 },
                    { Item.ChunkOfMythrilOre, 560 },
                    { Item.ChunkOfPlatinumOre, 550 },
                    { Item.EbonyLog, 560 },
                    { Item.MahoganyLog, 560 },
                    { Item.PetrifiedLog, 550 },
                    { Item.PhilosophersStone, 550 },
                    { Item.SpoolOfGoldThread, 560 },
                    { Item.SquareOfRainbowCloth, 560 },
                    { Item.SquareOfRaxa, 550 },
                    { Item.CoralFragment, 550 },
                    { Item.DemonHorn, 550 },
                    { Item.HandfulOfWyvernScales, 550 },
                    { Item.RamHorn, 560 },
                    { Item.SlabOfGranite, 560 },
                    { Item.Reraiser, 560 },
                    { Item.HiReraiser, 560 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3600 },
                    { Item.ChunkOfDarksteelOre, 400 },
                    { Item.ChunkOfGoldOre, 400 },
                    { Item.ChunkOfMythrilOre, 400 },
                    { Item.ChunkOfPlatinumOre, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.PetrifiedLog, 400 },
                    { Item.PhilosophersStone, 400 },
                    { Item.SpoolOfGoldThread, 400 },
                    { Item.SquareOfRainbowCloth, 400 },
                    { Item.SquareOfRaxa, 400 },
                    { Item.CoralFragment, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.HandfulOfWyvernScales, 400 },
                    { Item.RamHorn, 400 },
                    { Item.SlabOfGranite, 400 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3000 },
                    { Item.VialOfBlackBeetleBlood, 425 },
                    { Item.SquareOfDamasceneCloth, 425 },
                    { Item.DamascusIngot, 425 },
                    { Item.SpoolOfMalboroFiber, 425 },
                    { Item.PhilosophersStone, 1400 },
                    { Item.PhoenixFeather, 2450 },
                    { Item.SquareOfRaxa, 1400 },
                },
            },
        };
    }
}
