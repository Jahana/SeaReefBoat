// Season's Greetings (Balga's Dais, KSNM, Clotho Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/seasons_greetings.lua (quest rework C3, B2). A plain Battlefield: index 15, 30
// minutes for 6, the Clotho Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. One group by id per area, its allDeath handleAllMonstersDefeated: the
// area's armoury crate (armouryCrates) with the 7 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class SeasonsGreetings : BattlefieldScript
    {
        public SeasonsGreetings() : base("SEASONS_GREETINGS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/seasons_greetings";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.SeasonsGreetings,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 15,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.ClothoOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 9) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 14) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 1),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 2),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 3),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 5),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 6),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 7),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 8),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 10),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 11),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 12),
                            new BattlefieldMobId(Mob.BalgasDais.GILAGOGE_TLUGVI, 13),
                        },
                    },
                    Superlink = false,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 24000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.LacquerTreeLog, 3500 },
                    { Item.DivineLog, 3500 },
                    { Item.SwordStrap, 1500 },
                    { Item.PoleGrip, 1000 },
                    { Item.SpearStrap, 1500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Subduer, 2000 },
                    { Item.Morgenstern, 2000 },
                    { Item.Rampager, 2000 },
                    { Item.Thyrsusstab, 2000 },
                    { Item.Expunger, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AdamanIngot, 2500 },
                    { Item.OrichalcumIngot, 2500 },
                    { Item.RootSabots, 5000 },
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
    }
}
