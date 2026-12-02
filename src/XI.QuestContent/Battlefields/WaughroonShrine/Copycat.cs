// Copycat (Waughroon Shrine, KSNM30, Clotho Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/copycat.lua (quest rework C3, B4). A plain Battlefield: index 16, 30 minutes
// for 6, no level cap, the Clotho Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Two groups by id per area: Osschaart, whose allDeath is
// handleAllMonstersDefeated (the area's armoury crate, armouryCrates, with the 8 loot groups below), and his bat,
// wyvern, avatar and automaton, spawned false (his mob script calls them). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class Copycat : BattlefieldScript
    {
        public Copycat() : base("COPYCAT") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/copycat";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.Copycat,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 16,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.ClothoOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 1) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 7) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 13) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART) },
                        new[] { new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 6) },
                        new[] { new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 12) },
                    },
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 2),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 3),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 4),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 5),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 8),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 9),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 10),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 11),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 14),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 15),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 16),
                            new BattlefieldMobId(Mob.WaughroonShrine.OSSCHAART, 17),
                        },
                    },
                    Spawned = false,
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
                    { Item.AdamanIngot, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Coffinmaker, 2500 },
                    { Item.Destroyers, 2500 },
                    { Item.Expunger, 2500 },
                    { Item.Retributor, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AhrimanLens, 3500 },
                    { Item.AhrimanWing, 3500 },
                    { Item.SwordStrap, 1500 },
                    { Item.PoleGrip, 1000 },
                    { Item.SpearStrap, 1500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AdamanIngot, 2500 },
                    { Item.OrichalcumIngot, 2500 },
                    { Item.FumaSuneAte, 5000 },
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
