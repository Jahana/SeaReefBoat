// Royale Ramble (Balga's Dais, KSNM, Lachesis Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/royale_ramble.lua (quest rework C3, B2). A plain Battlefield: index 16, 30 minutes
// for 6, the Lachesis Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. The two groups (the four kings, then the two queens, spawned false, all of
// superlink group 1) die through the file's local handleDeath (HandleDeath): the win once none of the six cardians of
// the arena (KING_OF_CUPS + (area - 1) * 7 + 0..5) is alive, then handleAllMonstersDefeated opens the area's armoury
// crate. The kings' mob scripts despawn the others and spawn the queens when one is engaged. The file overrides no
// framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class RoyaleRamble : BattlefieldScript
    {
        public RoyaleRamble() : base("ROYALE_RAMBLE") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/royale_ramble";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.RoyaleRamble,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 16,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.LachesisOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 6) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 13) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 20) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 1),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 2),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 3),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 7),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 8),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 9),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 10),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 14),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 15),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 16),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 17),
                        },
                    },
                    SuperlinkGroup = 1,
                    Death = HandleDeath,
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 4),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 5),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 11),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 12),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 18),
                            new BattlefieldMobId(Mob.BalgasDais.KING_OF_CUPS, 19),
                        },
                    },
                    SuperlinkGroup = 1,
                    Spawned = false,
                    Death = HandleDeath,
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
                    { Item.KingOfCupsCard, 2500 },
                    { Item.KingOfBatonsCard, 2500 },
                    { Item.KingOfSwordsCard, 2500 },
                    { Item.KingOfCoinsCard, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.OrichalcumIngot, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Coffinmaker, 2500 },
                    { Item.Destroyers, 2500 },
                    { Item.Dissector, 2500 },
                    { Item.GondoShizunori, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.TrumpCrown, 6000 },
                    { Item.ClaymoreGrip, 1000 },
                    { Item.PoleGrip, 1000 },
                    { Item.SwordStrap, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.HierarchBelt, 2500 },
                    { Item.PalmerinsShield, 2500 },
                    { Item.TrainersGloves, 2500 },
                    { Item.WarwolfBelt, 2500 },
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

        // the file's local handleDeath(battlefield, mob): each king's or queen's death; once none of the six of the
        // arena is alive, handleAllMonstersDefeated (content:handleAllMonstersDefeated(battlefield, mob))
        static void HandleDeath(IBattlefieldContext q, IBattlefieldMob mob, int deathCount)
        {
            int baseId = q.Engine.ZoneMobId(Zone.BalgasDais, Mob.BalgasDais.KING_OF_CUPS).Value +
                         (q.Battlefield.Area - 1) * 7;

            for (int mobId = baseId; mobId <= baseId + 5; mobId++)
            {
                var cardian = q.Engine.MobById(mobId);
                if (cardian != null && cardian.IsAlive)
                {
                    return;
                }
            }

            q.Framework.HandleAllMonstersDefeated(mob);
        }
    }
}
