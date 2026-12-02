// Celery (Qu'Bia Arena, BCNM60, Moon Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/celery.lua (quest rework C3, B5). A plain Battlefield: index 16, 15 minutes for 3,
// level cap 60, the Moon Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Annihilated_Anthony, Shredded_Samson, Mauled_Murdock and Punctured_Percy
// are the essential mobs; defeating the group opens the armoury crate with the 8 loot groups below. The first ghost
// engaged despawns the other three (its mob script), and the engine's battlefield handleDeath counts a despawned mob
// dead (StatusEffectContainer.IsDead, as the C++ does), so killing that first ghost defeats the whole group and wins the
// fight. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class Celery : BattlefieldScript
    {
        public Celery() : base("CELERY") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/celery";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.Celery,
            MaxPlayers = 3,
            LevelCap = 60,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 16,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Annihilated_Anthony", "Shredded_Samson", "Mauled_Murdock", "Punctured_Percy" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.LibationAbjuration, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.OblationAbjuration, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.SquareOfRainbowCloth, 10000 },
                },
                Rolled(3, new BattlefieldLootGroup
                {
                    { Item.SquareOfSilkCloth, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.TeleportRingDem, 2500 },
                    { Item.TeleportRingMea, 2500 },
                    { Item.NursemaidsHarp, 2500 },
                    { Item.TrailersKukri, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ElusiveEarring, 2500 },
                    { Item.KnightlyMantle, 2500 },
                    { Item.HiEtherTank, 2500 },
                    { Item.HiPotionTank, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9500 },
                    { Item.WalkureMask, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Aquamarine, 500 },
                    { Item.Chrysoberyl, 500 },
                    { Item.DarksteelIngot, 1000 },
                    { Item.EbonyLog, 500 },
                    { Item.Fluorite, 500 },
                    { Item.GoldIngot, 500 },
                    { Item.HiReraiser, 500 },
                    { Item.Jadeite, 500 },
                    { Item.MahoganyLog, 500 },
                    { Item.Moonstone, 500 },
                    { Item.MythrilIngot, 500 },
                    { Item.Painite, 500 },
                    { Item.RedRock, 500 },
                    { Item.SteelIngot, 500 },
                    { Item.Sunstone, 500 },
                    { Item.TranslucentRock, 500 },
                    { Item.WhiteRock, 500 },
                    { Item.VileElixirP1, 500 },
                    { Item.Zircon, 500 },
                },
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
