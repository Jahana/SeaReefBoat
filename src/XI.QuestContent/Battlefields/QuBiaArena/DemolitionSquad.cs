// Demolition Squad (Qu'Bia Arena, BCNM60, Moon Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/demolition_squad.lua (quest rework C3, B5). A plain Battlefield: index 8, 30 minutes
// for 6, level cap 60, the Moon Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Nephiyl_Rampartbreacher, Nephiyl_Keepcollapser, Nephiyl_Moatfiller and
// Nephiyl_Pinnacletosser are the essential mobs; the last one's death opens the armoury crate with the 5 loot groups
// below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class DemolitionSquad : BattlefieldScript
    {
        public DemolitionSquad() : base("DEMOLITION_SQUAD") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/demolition_squad";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.DemolitionSquad,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 8,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            EssentialMobs =
            {
                new[]
                {
                    "Nephiyl_Rampartbreacher",
                    "Nephiyl_Keepcollapser",
                    "Nephiyl_Moatfiller",
                    "Nephiyl_Pinnacletosser",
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
                    { Item.MarineMGloves, 1250 },
                    { Item.MarineFGloves, 1250 },
                    { Item.WoodGauntlets, 1250 },
                    { Item.WoodGloves, 1250 },
                    { Item.CreekMMitts, 1250 },
                    { Item.CreekFMitts, 1250 },
                    { Item.RiverGauntlets, 1250 },
                    { Item.DuneBracers, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BlackChip, 200 },
                    { Item.BlueChip, 200 },
                    { Item.ClearChip, 200 },
                    { Item.GreenChip, 200 },
                    { Item.PurpleChip, 200 },
                    { Item.RedChip, 200 },
                    { Item.WhiteChip, 200 },
                    { Item.YellowChip, 200 },
                    { Item.Aquamarine, 350 },
                    { Item.Chrysoberyl, 350 },
                    { Item.Fluorite, 350 },
                    { Item.Jadeite, 350 },
                    { Item.Moonstone, 350 },
                    { Item.Painite, 350 },
                    { Item.Sunstone, 350 },
                    { Item.Zircon, 350 },
                    { Item.BlackRock, 350 },
                    { Item.BlueRock, 350 },
                    { Item.GreenRock, 350 },
                    { Item.PurpleRock, 350 },
                    { Item.RedRock, 350 },
                    { Item.TranslucentRock, 350 },
                    { Item.WhiteRock, 350 },
                    { Item.YellowRock, 350 },
                    { Item.EbonyLog, 350 },
                    { Item.MahoganyLog, 350 },
                    { Item.CoralFragment, 350 },
                    { Item.DarksteelIngot, 350 },
                    { Item.DemonHorn, 350 },
                    { Item.GoldIngot, 350 },
                    { Item.MythrilIngot, 350 },
                    { Item.SteelIngot, 350 },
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
                    { Item.HiReraiser, 200 },
                    { Item.VileElixirP1, 200 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfFlare, 3333 },
                    { Item.ScrollOfValorMinuetIv, 3333 },
                    { Item.ScrollOfReraiseIi, 3334 },
                },
            },
        };
    }
}
