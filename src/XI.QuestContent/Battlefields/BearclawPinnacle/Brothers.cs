// Brothers (Bearclaw Pinnacle), a line-for-line port of
// scripts/battlefields/Bearclaw_Pinnacle/brothers.lua (quest rework C3, B7). A plain Battlefield: index 3, 30 minutes
// for 18, level cap 75, 3500 experience for the win (grantXP), entered at Wind_Pillar_4 with the key item ZEPHYR_FAN
// (each member's; used up on entry: ZEPHYR_RIPS), Wind_Pillar_Exit the exit. Eldertaur, Mindertaur are the essential
// mobs, whose deaths open the armoury crate with the 3 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BearclawPinnacle
{
    public sealed class Brothers : BattlefieldScript
    {
        public Brothers() : base("BROTHERS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Bearclaw_Pinnacle/brothers";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BearclawPinnacle,
            BattlefieldId = Battlefield.Brothers,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 3,
            EntryNpcs = new[] { Npc.BearclawPinnacle.WindPillar4 },
            ExitNpcs = new[] { Npc.BearclawPinnacle.WindPillarExit },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ZephyrFan },
                Message = Text.BearclawPinnacle.ZEPHYR_RIPS,
            },
            GrantXP = 3500,
            EssentialMobs = { new[] { "Eldertaur", "Mindertaur" } },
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
                    { Item.ScoutersRope, 800 },
                    { Item.HedgehogBomb, 700 },
                    { Item.MartialAnelace, 800 },
                    { Item.MartialLance, 800 },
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
