// You Are What You Eat (Spire of Dem), a line-for-line port of
// scripts/battlefields/Spire_of_Dem/you_are_what_you_eat.lua (quest rework C3, B8). A plain Battlefield: index 1, 30
// minutes for 18, level cap 30, no trusts (allowTrusts false, the default), 3000 experience for the win (grantXP),
// entered at _0j0 with the key item CENSER_OF_ANTIPATHY (each member's; used up on entry: FADES_INTO_NOTHINGNESS),
// _0j1, _0j2 and _0j3 the exits. Two groups by name: Ingester (superlinkGroup 1), whose death wins
// (handleAllMonstersDefeated, the area's armoury crate with the 2 loot groups below), and Neoingester, Neogorger,
// Neosatiator and Wanderer_enm (superlinkGroup 1, spawned false). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.SpireOfDem
{
    public sealed class YouAreWhatYouEat : BattlefieldScript
    {
        public YouAreWhatYouEat() : base("YOU_ARE_WHAT_YOU_EAT") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Spire_of_Dem/you_are_what_you_eat";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.SpireOfDem,
            BattlefieldId = Battlefield.YouAreWhatYouEat,
            MaxPlayers = 18,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.SpireOfDem._0j0 },
            ExitNpcs = new[] { Npc.SpireOfDem._0j1, Npc.SpireOfDem._0j2, Npc.SpireOfDem._0j3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.CenserOfAntipathy },
                Message = Text.SpireOfDem.FADES_INTO_NOTHINGNESS,
            },
            GrantXP = 3000,
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Ingester" },
                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Neoingester", "Neogorger", "Neosatiator", "Wanderer_enm" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                Rolled(3, new BattlefieldLootGroup
                {
                    { Item.None, 200 },
                    { Item.ClusterOfBurningMemories, 100 },
                    { Item.ClusterOfBitterMemories, 100 },
                    { Item.ClusterOfFleetingMemories, 100 },
                    { Item.ClusterOfProfaneMemories, 100 },
                    { Item.ClusterOfStartlingMemories, 100 },
                    { Item.ClusterOfSomberMemories, 100 },
                    { Item.ClusterOfRadiantMemories, 100 },
                    { Item.ClusterOfMalevolentMemories, 100 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.None, 500 },
                    { Item.ViolentVision, 100 },
                    { Item.PainfulVision, 100 },
                    { Item.TimorousVision, 100 },
                    { Item.BrilliantVision, 100 },
                    { Item.VenerableVision, 100 },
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
