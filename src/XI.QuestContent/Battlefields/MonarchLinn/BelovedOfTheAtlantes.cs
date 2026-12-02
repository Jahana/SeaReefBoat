// Beloved of the Atlantes (Monarch Linn), a line-for-line port of
// scripts/battlefields/Monarch_Linn/beloved_of_the_atlantes.lua (quest rework C3, B8). A plain Battlefield: index 5, 30
// minutes for 18, level cap 50, 2500 experience for the win (grantXP), entered at SD_Entrance with the key item
// MONARCH_BEARD (each member's; used up on entry: TORN_FROM_YOUR_HANDS), SD_BCNM_Exit_1, SD_BCNM_Exit_2 and
// SD_BCNM_Exit_3 the exits. Two groups by name: Watch_Hippogryph (superlinkGroup 1), whose death wins
// (handleAllMonstersDefeated, the area's armoury crate with the 4 loot groups below), and Guard_Hippogryph
// (superlinkGroup 1, spawned false). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.MonarchLinn
{
    public sealed class BelovedOfTheAtlantes : BattlefieldScript
    {
        public BelovedOfTheAtlantes() : base("BELOVED_OF_THE_ATLANTES") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Monarch_Linn/beloved_of_the_atlantes";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.MonarchLinn,
            BattlefieldId = Battlefield.BelovedOfTheAtlantes,
            MaxPlayers = 18,
            LevelCap = 50,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 5,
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
                    Mobs = new[] { "Watch_Hippogryph" },
                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Guard_Hippogryph" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                Rolled(4, new BattlefieldLootGroup
                {
                    { Item.ChunkOfAluminumOre, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 6000 },
                    { Item.ChantersStaff, 1000 },
                    { Item.Koryukagemitsu, 1000 },
                    { Item.Buboso, 1000 },
                    { Item.RaiseRod, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3000 },
                    { Item.KshamaRingNo2, 1000 },
                    { Item.KshamaRingNo3, 1000 },
                    { Item.KshamaRingNo4, 1000 },
                    { Item.KshamaRingNo5, 1000 },
                    { Item.KshamaRingNo6, 1000 },
                    { Item.KshamaRingNo8, 1000 },
                    { Item.KshamaRingNo9, 1000 },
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
