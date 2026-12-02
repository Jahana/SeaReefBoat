// Bugard in the Clouds (Monarch Linn), a line-for-line port of
// scripts/battlefields/Monarch_Linn/bugard_in_the_clouds.lua (quest rework C3, B8). A plain Battlefield: index 4, 15
// minutes for 18, level cap 50, 2500 experience for the win (grantXP), entered at SD_Entrance with the key item
// MONARCH_BEARD (each member's; used up on entry: TORN_FROM_YOUR_HANDS), SD_BCNM_Exit_1, SD_BCNM_Exit_2 and
// SD_BCNM_Exit_3 the exits. One group by name: Hotupuku, whose death wins (handleAllMonstersDefeated, the area's
// armoury crate with the 4 loot groups below). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.MonarchLinn
{
    public sealed class BugardInTheClouds : BattlefieldScript
    {
        public BugardInTheClouds() : base("BUGARD_IN_THE_CLOUDS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Monarch_Linn/bugard_in_the_clouds";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.MonarchLinn,
            BattlefieldId = Battlefield.BugardInTheClouds,
            MaxPlayers = 18,
            LevelCap = 50,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 4,
            EntryNpcs = new[] { Npc.MonarchLinn.SDEntrance },
            ExitNpcs = new[] { Npc.MonarchLinn.SDBCNMExit1, Npc.MonarchLinn.SDBCNMExit2, Npc.MonarchLinn.SDBCNMExit3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.MonarchBeard },
                Message = Text.MonarchLinn.TORN_FROM_YOUR_HANDS,
            },
            GrantXP = 2500,
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Hotupuku" },
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.ChunkOfAluminumOre, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.None, 7000 },
                    { Item.ChantersStaff, 1000 },
                    { Item.Koryukagemitsu, 1000 },
                    { Item.Buboso, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 6000 },
                    { Item.KshamaRingNo2, 1000 },
                    { Item.KshamaRingNo3, 1000 },
                    { Item.KshamaRingNo4, 1000 },
                    { Item.KshamaRingNo5, 1000 },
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
