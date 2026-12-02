// Royal Succession (Balga's Dais, BCNM40, Star Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/royal_succession.lua (quest rework C3, B2). A plain Battlefield: index 12, 15
// minutes for 3, level cap 40, the Star Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Opo-opo_Monarch, Opo-opo_Heir, Myrmidon_Spo-spo, Myrmidon_Apu-apu,
// Myrmidon_Epa-epa are the essential mobs, whose deaths open the armoury crate with the 7 loot groups below. The file
// overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class RoyalSuccession : BattlefieldScript
    {
        public RoyalSuccession() : base("ROYAL_SUCCESSION") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/royal_succession";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.RoyalSuccession,
            MaxPlayers = 3,
            LevelCap = 40,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 12,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.StarOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            EssentialMobs =
            {
                new[] { "Opo-opo_Monarch", "Opo-opo_Heir", "Myrmidon_Spo-spo", "Myrmidon_Apu-apu", "Myrmidon_Epa-epa" },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Kagehide, 1000 },
                    { Item.Ohaguro, 1000 },
                    { Item.CalveleysDagger, 1000 },
                    { Item.SealedMace, 1000 },
                    { Item.AgileGorget, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.VileElixir, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.HimmelStock, 1000 },
                    { Item.DuskyStaff, 1000 },
                    { Item.JongleursDagger, 1000 },
                    { Item.ShikarBow, 1000 },
                    { Item.JagdGorget, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.Reraiser, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfIceSpikes, 3000 },
                    { Item.ScrollOfRefresh, 2000 },
                    { Item.ScrollOfUtsusemiNi, 2000 },
                    { Item.GoldBeastcoin, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.FireSpiritPact, 2000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 2000 },
                    { Item.ScrollOfPhalanx, 2000 },
                    { Item.SquareOfSilkCloth, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BunchOfPamamas, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BunchOfWildPamamas, 10000 },
                },
            },
        };
    }
}
