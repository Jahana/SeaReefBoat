// Divine Punishers (Balga's Dais, BCNM60, Moon Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/divine_punishers.lua (quest rework C3, B2). A plain Battlefield: index 2, 30 minutes
// for 6, level cap 60, the Moon Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. One group by id per area, its allDeath handleAllMonstersDefeated: the
// area's armoury crate (armouryCrates) with the 8 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class DivinePunishers : BattlefieldScript
    {
        public DivinePunishers() : base("DIVINE_PUNISHERS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/divine_punishers";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.DivinePunishers,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 6) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 13) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 20) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 1),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 2),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 3),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 4),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 5),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 7),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 8),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 9),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 10),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 11),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 12),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 14),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 15),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 16),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 17),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 18),
                            new BattlefieldMobId(Mob.BalgasDais.VOO_TOLU_THE_GHOSTFIST, 19),
                        },
                    },
                    Superlink = true,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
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
                    { Item.ForsetisAxe, 2500 },
                    { Item.AramissRapier, 2500 },
                    { Item.SpartanCesti, 2500 },
                    { Item.DominionMace, 2500 },
                },
                new BattlefieldLootGroup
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
                    { Item.RosewoodLog, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.SteelIngot, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.CoralFragment, 400 },
                },
                new BattlefieldLootGroup
                {
                    { Item.PeaceRing, 4000 },
                    { Item.EnhancingMantle, 4000 },
                    { Item.MasterBelt, 2000 },
                },
                new BattlefieldLootGroup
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
                    { Item.HiReraiser, 400 },
                },
                new BattlefieldLootGroup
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
                    { Item.VileElixirP1, 400 },
                },
                new BattlefieldLootGroup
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
                    { Item.RosewoodLog, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.SteelIngot, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.CoralFragment, 400 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 8000 },
                    { Item.FumaKyahan, 1000 },
                    { Item.OchiudosKote, 1000 },
                },
            },
        };
    }
}
