// E-vase-ive Action (Qu'Bia Arena, KSNM(30), Lachesis Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/e_vase_ive_action.lua (quest rework C3, B5). A plain Battlefield: index 2, 30
// minutes for 6, no level cap, the Lachesis Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn
// orb refused (ORB_IS_CRACKED), Burning_Circle the exit. Fire_Pot, Ice_Pot, Air_Pot, Earth_Pot, Thunder_Pot and
// Water_Pot are the essential mobs; defeating the group opens the armoury crate with the 9 loot groups below. The first
// pot engaged despawns the other five (its mob script), and the engine's battlefield handleDeath counts a despawned mob
// dead (StatusEffectContainer.IsDead, as the C++ does), so killing that first pot defeats the whole group and wins the
// fight. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class EVaseIveAction : BattlefieldScript
    {
        public EVaseIveAction() : base("E_VASE_IVE_ACTION") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/e_vase_ive_action";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.EVaseIveAction,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.LachesisOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Fire_Pot", "Ice_Pot", "Air_Pot", "Earth_Pot", "Thunder_Pot", "Water_Pot" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 1000 },
                    { Item.GuardianEarring, 600 },
                    { Item.KampferEarring, 600 },
                    { Item.ConjurersEarring, 600 },
                    { Item.ShinobiEarring, 600 },
                    { Item.TrackersEarring, 600 },
                    { Item.SorcerersEarring, 600 },
                    { Item.SoldiersEarring, 600 },
                    { Item.TamersEarring, 600 },
                    { Item.MedicineEarring, 600 },
                    { Item.DrakeEarring, 600 },
                    { Item.FencersEarring, 600 },
                    { Item.MinstrelsEarring, 600 },
                    { Item.RoguesEarring, 600 },
                    { Item.RoninEarring, 600 },
                    { Item.SlayersEarring, 600 },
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
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfCureV, 1500 },
                    { Item.ScrollOfShellIv, 1500 },
                    { Item.LightSpiritPact, 1500 },
                    { Item.ScrollOfRaiseIii, 1500 },
                    { Item.ScrollOfThunderIii, 1500 },
                    { Item.VileElixir, 1250 },
                    { Item.VileElixirP1, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 7000 },
                    { Item.GuardianEarring, 200 },
                    { Item.KampferEarring, 200 },
                    { Item.ConjurersEarring, 200 },
                    { Item.ShinobiEarring, 200 },
                    { Item.TrackersEarring, 200 },
                    { Item.SorcerersEarring, 200 },
                    { Item.SoldiersEarring, 200 },
                    { Item.TamersEarring, 200 },
                    { Item.MedicineEarring, 200 },
                    { Item.DrakeEarring, 200 },
                    { Item.FencersEarring, 200 },
                    { Item.MinstrelsEarring, 200 },
                    { Item.RoguesEarring, 200 },
                    { Item.RoninEarring, 200 },
                    { Item.SlayersEarring, 200 },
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
                    { Item.None, 5000 },
                    { Item.ClaymoreGrip, 1500 },
                    { Item.PoleGrip, 2000 },
                    { Item.SwordStrap, 1500 },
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
