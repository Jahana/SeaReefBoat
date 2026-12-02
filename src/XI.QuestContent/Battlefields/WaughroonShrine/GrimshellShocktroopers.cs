// Grimshell Shocktroopers (Waughroon Shrine, BCNM60, Moon Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/grimshell_shocktroopers.lua (quest rework C3, B4). A plain Battlefield: index
// 2, 30 minutes for 6, level cap 60, the Moon Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn
// orb refused (ORB_IS_CRACKED), Burning_Circle the exit. One group by id per area, superlinked, its allDeath
// handleAllMonstersDefeated: the area's armoury crate (armouryCrates) with the 7 loot groups below. The file overrides
// no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class GrimshellShocktroopers : BattlefieldScript
    {
        public GrimshellShocktroopers() : base("GRIMSHELL_SHOCKTROOPERS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/grimshell_shocktroopers";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.GrimshellShocktroopers,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 6) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 13) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 20) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 1),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 2),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 3),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 4),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 5),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 7),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 8),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 9),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 10),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 11),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 12),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 14),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 15),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 16),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 17),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 18),
                            new BattlefieldMobId(Mob.WaughroonShrine.YOBHU_HIDEOUSMASK, 19),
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
                    { Item.ArchalaussPole, 2500 },
                    { Item.ChickenKnife, 2500 },
                    { Item.FeyWand, 2500 },
                    { Item.VassagosScythe, 2500 },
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
                    { Item.AssaultEarring, 4000 },
                    { Item.EnhancingMantle, 4000 },
                    { Item.AstralShield, 2000 },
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
            },
        };
    }
}
