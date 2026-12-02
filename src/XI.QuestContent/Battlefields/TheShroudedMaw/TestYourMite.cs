// Test Your Mite (The Shrouded Maw), a line-for-line port of
// scripts/battlefields/The_Shrouded_Maw/test_your_mite.lua (quest rework C3, B7). A plain Battlefield: index 1, 30
// minutes for 18, level cap 40, 3000 experience for the win (grantXP), entered at MC_Entrance with the key item
// ASTRAL_COVENANT (each member's; used up on entry: ASTRAL_DISINTEGRATES), Memento_Circle the exit. Pasuk is the
// essential mob, whose death opens the armoury crate with the 3 loot groups below. The file overrides no framework
// method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.TheShroudedMaw
{
    public sealed class TestYourMite : BattlefieldScript
    {
        public TestYourMite() : base("TEST_YOUR_MITE") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/The_Shrouded_Maw/test_your_mite";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.TheShroudedMaw,
            BattlefieldId = Battlefield.TestYourMite,
            MaxPlayers = 18,
            LevelCap = 40,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.TheShroudedMaw.MCEntrance },
            ExitNpcs = new[] { Npc.TheShroudedMaw.MementoCircle },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.AstralCovenant },
                Message = Text.TheShroudedMaw.ASTRAL_DISINTEGRATES,
            },
            GrantXP = 3000,
            EssentialMobs = { new[] { "Pasuk" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.GeistEarring, 2500 },
                    { Item.QuickBelt, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3500 },
                    { Item.CrossbowmansRing, 2000 },
                    { Item.WoodsmanRing, 1500 },
                    { Item.EtherRing, 3000 },
                },
            },
        };
    }
}
