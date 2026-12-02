// Contaminated Colosseum (Horlais Peak, KSNM, Atropos Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/contaminated_colosseum.lua (quest rework C3, B3). A plain Battlefield: index 17, 30
// minutes for 6, no level cap, the Atropos Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Evil_Oscar is the essential mob, whose death opens the armoury
// crate with the 8 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class ContaminatedColosseum : BattlefieldScript
    {
        public ContaminatedColosseum() : base("CONTAMINATED_COLOSSEUM") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/contaminated_colosseum";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.ContaminatedColosseum,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 17,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.AtroposOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Evil_Oscar" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.SpoolOfMalboroFiber, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MichishibaNoTsuyu, 2500 },
                    { Item.Morgenstern, 2500 },
                    { Item.Senjuinrikio, 2500 },
                    { Item.Thyrsusstab, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MalboroVine, 1000 },
                    { Item.MorbolgerVine, 3000 },
                    { Item.CassieEarring, 1000 },
                    { Item.ClaymoreGrip, 1000 },
                    { Item.PoleGrip, 1000 },
                    { Item.SpearStrap, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AdamanIngot, 2500 },
                    { Item.OrichalcumIngot, 2500 },
                    { Item.OscarScarf, 5000 },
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
