// Legion XI Comitatensis (Chamber of Oracles), a line-for-line port of
// scripts/battlefields/Chamber_of_Oracles/legion_xi_comitatensis.lua (quest rework C3, B6). A plain Battlefield: index
// 1, 30 minutes for 6, level cap 60, the Moon Orb traded to SC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn
// one refused (ORB_IS_CRACKED), Shimmering_Circle the exit. Secutor_XI-XXXII, Retiarius_XI-XIX, Hoplomachus_XI-XXVI,
// Centurio_XI-I are the essential mobs, whose deaths open the armoury crate with the 6 loot groups below. The file
// overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ChamberOfOracles
{
    public sealed class LegionXiComitatensis : BattlefieldScript
    {
        public LegionXiComitatensis() : base("LEGION_XI_COMITATENSIS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Chamber_of_Oracles/legion_xi_comitatensis";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.ChamberOfOracles,
            BattlefieldId = Battlefield.LegionXiComitatensis,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.ChamberOfOracles.SCEntrance },
            ExitNpcs = new[] { Npc.ChamberOfOracles.ShimmeringCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.ChamberOfOracles.A_CRACK_HAS_FORMED,
                WornMessage = Text.ChamberOfOracles.ORB_IS_CRACKED,
            },
            EssentialMobs =
            {
                new[]
                {
                    "Secutor_XI-XXXII",
                    "Retiarius_XI-XIX",
                    "Hoplomachus_XI-XXVI",
                    "Centurio_XI-I",
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 18000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.EvasionTorque, 2500 },
                    { Item.NinjutsuTorque, 2500 },
                    { Item.ParryingTorque, 2500 },
                    { Item.SummoningTorque, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.PlatinumBeastcoin, 5000 },
                    { Item.FireSpiritPact, 1000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 1000 },
                    { Item.ScrollOfPhalanx, 1000 },
                    { Item.ScrollOfRaiseIi, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.PlatinumBeastcoin, 5000 },
                    { Item.ChunkOfGoldOre, 500 },
                    { Item.ChunkOfDarksteelOre, 500 },
                    { Item.ChunkOfDarkOre, 500 },
                    { Item.ChunkOfEarthOre, 500 },
                    { Item.ChunkOfFireOre, 500 },
                    { Item.ChunkOfIceOre, 500 },
                    { Item.ChunkOfLightningOre, 500 },
                    { Item.ChunkOfLightOre, 500 },
                    { Item.ChunkOfWaterOre, 500 },
                    { Item.ChunkOfWindOre, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.DivineTorque, 2500 },
                    { Item.ElementalTorque, 2500 },
                    { Item.EnhancingTorque, 2500 },
                    { Item.GuardingTorque, 2500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.Aquamarine, 400 },
                    { Item.Chrysoberyl, 400 },
                    { Item.Fluorite, 400 },
                    { Item.Jadeite, 400 },
                    { Item.Moonstone, 400 },
                    { Item.Painite, 400 },
                    { Item.Sunstone, 400 },
                    { Item.Zircon, 400 },
                    { Item.BlackRock, 400 },
                    { Item.BlueRock, 400 },
                    { Item.GreenRock, 400 },
                    { Item.PurpleRock, 400 },
                    { Item.RedRock, 400 },
                    { Item.TranslucentRock, 400 },
                    { Item.WhiteRock, 400 },
                    { Item.YellowRock, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.SteelIngot, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.CoralFragment, 400 },
                    { Item.HiReraiser, 200 },
                    { Item.VileElixirP1, 200 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }
    }
}
