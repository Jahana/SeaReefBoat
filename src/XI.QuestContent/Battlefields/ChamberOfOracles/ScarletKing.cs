// The Scarlet King (Chamber of Oracles), a line-for-line port of
// scripts/battlefields/Chamber_of_Oracles/the_scarlet_king.lua (quest rework C3, B6). A plain Battlefield: index 7, 30
// minutes for 6, no level cap, the Atropos Orb traded to SC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn one
// refused (ORB_IS_CRACKED), Shimmering_Circle the exit. Purson is the essential mob, whose death opens the armoury
// crate with the 9 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ChamberOfOracles
{
    public sealed class ScarletKing : BattlefieldScript
    {
        public ScarletKing() : base("SCARLET_KING") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Chamber_of_Oracles/the_scarlet_king";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.ChamberOfOracles,
            BattlefieldId = Battlefield.ScarletKing,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 7,
            EntryNpcs = new[] { Npc.ChamberOfOracles.SCEntrance },
            ExitNpcs = new[] { Npc.ChamberOfOracles.ShimmeringCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.AtroposOrb },
                WearMessage = Text.ChamberOfOracles.A_CRACK_HAS_FORMED,
                WornMessage = Text.ChamberOfOracles.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Purson" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ManticoreHide, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.LockOfManticoreHair, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BalansSword, 1875 },
                    { Item.KingMaker, 1875 },
                    { Item.CapricornStaff, 1875 },
                    { Item.ArgentDagger, 1875 },
                    { Item.DamascusIngot, 625 },
                    { Item.SpoolOfMalboroFiber, 625 },
                    { Item.SquareOfDamasceneCloth, 625 },
                    { Item.VialOfBlackBeetleBlood, 625 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Honebami, 2500 },
                    { Item.SpearStrap, 1500 },
                    { Item.SwordStrap, 1500 },
                    { Item.ClaymoreGrip, 2000 },
                    { Item.VileElixirP1, 1250 },
                    { Item.VileElixir, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 1500 },
                    { Item.ThanatosBaselard, 1500 },
                    { Item.BalinsSword, 1500 },
                    { Item.WyvernPerch, 1500 },
                    { Item.WoodvillesAxe, 1500 },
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
                    { Item.VialOfBlackBeetleBlood, 435 },
                    { Item.SquareOfDamasceneCloth, 435 },
                    { Item.DamascusIngot, 435 },
                    { Item.SpoolOfMalboroFiber, 435 },
                    { Item.PhilosophersStone, 1400 },
                    { Item.PhoenixFeather, 2450 },
                    { Item.SquareOfRaxa, 1400 },
                },
            },
        };
    }
}
