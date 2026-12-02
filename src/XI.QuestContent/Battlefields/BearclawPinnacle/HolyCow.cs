// Holy Cow (Bearclaw Pinnacle), a line-for-line port of
// scripts/battlefields/Bearclaw_Pinnacle/holy_cow.lua (quest rework C3, B7). A plain Battlefield: index 4, 30 minutes
// for 18, level cap 75, 4000 experience for the win (grantXP), entered at Wind_Pillar_5 with the key item ZEPHYR_FAN
// (each member's; used up on entry: ZEPHYR_RIPS), Wind_Pillar_Exit the exit. Apis is the essential mob, whose death
// opens the armoury crate with the 3 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BearclawPinnacle
{
    public sealed class HolyCow : BattlefieldScript
    {
        public HolyCow() : base("HOLY_COW") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Bearclaw_Pinnacle/holy_cow";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BearclawPinnacle,
            BattlefieldId = Battlefield.HolyCow,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 4,
            EntryNpcs = new[] { Npc.BearclawPinnacle.WindPillar5 },
            ExitNpcs = new[] { Npc.BearclawPinnacle.WindPillarExit },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ZephyrFan },
                Message = Text.BearclawPinnacle.ZEPHYR_RIPS,
            },
            GrantXP = 4000,
            EssentialMobs = { new[] { "Apis" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.PieceOfCassiaLumber, 2500 },
                    { Item.SquareOfEltoroLeather, 2500 },
                    { Item.DragonBone, 2500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.None, 5500 },
                    { Item.GigantMantle, 700 },
                    { Item.PsilosMantle, 800 },
                    { Item.MartialBow, 800 },
                    { Item.MartialKnuckles, 800 },
                    { Item.ScrollOfRaiseIii, 1400 },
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
