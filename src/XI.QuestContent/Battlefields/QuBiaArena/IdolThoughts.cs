// Idol Thoughts (Qu'Bia Arena, BCNM50, Comet Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/idol_thoughts.lua (quest rework C3, B5). A plain Battlefield: index 14, 30 minutes
// for 6, level cap 50, the Comet Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Fire_Golem, Water_Golem, Wind_Golem and Earth_Golem are the essential
// mobs; the last one's death opens the armoury crate with the 6 loot groups below. The file overrides no framework
// method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class IdolThoughts : BattlefieldScript
    {
        public IdolThoughts() : base("IDOL_THOUGHTS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/idol_thoughts";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.IdolThoughts,
            MaxPlayers = 6,
            LevelCap = 50,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 14,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CometOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Fire_Golem", "Water_Golem", "Wind_Golem", "Earth_Golem" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 12000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.GolemShard, 10000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.ChunkOfMythrilOre, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.LibationAbjuration, 5000 },
                    { Item.OblationAbjuration, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.OpticalNeedle, 2500 },
                    { Item.Kakanpu, 2500 },
                    { Item.MantraCoin, 2500 },
                    { Item.NazarBonjuk, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MahoganyLog, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.PetrifiedLog, 400 },
                    { Item.ChunkOfMythrilOre, 400 },
                    { Item.ChunkOfGoldOre, 400 },
                    { Item.ChunkOfDarksteelOre, 400 },
                    { Item.ChunkOfPlatinumOre, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.PlatinumIngot, 400 },
                    { Item.RamHorn, 400 },
                    { Item.CoralFragment, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.HandfulOfWyvernScales, 400 },
                    { Item.RamSkin, 400 },
                    { Item.ManticoreHide, 400 },
                    { Item.WyvernSkin, 400 },
                    { Item.ScrollOfFreeze, 400 },
                    { Item.ScrollOfQuake, 400 },
                    { Item.ScrollOfRaiseIi, 400 },
                    { Item.ScrollOfRegenIii, 400 },
                    { Item.FireSpiritPact, 400 },
                    { Item.LightSpiritPact, 400 },
                    { Item.Reraiser, 200 },
                    { Item.VileElixir, 200 },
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
