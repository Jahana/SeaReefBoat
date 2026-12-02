// Simulant (Spire of Holla), a line-for-line port of
// scripts/battlefields/Spire_of_Holla/simulant.lua (quest rework C3, B8). A plain Battlefield: index 1, 30 minutes for
// 18, level cap 30, 3000 experience for the win (grantXP), entered at _0h0 with the key item CENSER_OF_ABANDONMENT
// (each member's; used up on entry: FADES_INTO_NOTHINGNESS), _0h1, _0h2 and _0h3 the exits. Two groups by id per area:
// the Cogitator (superlinkGroup 1), whose death wins (handleAllMonstersDefeated, the area's armoury crate with the 2
// loot groups below), and its three adds (superlinkGroup 1, spawned false). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.SpireOfHolla
{
    public sealed class Simulant : BattlefieldScript
    {
        public Simulant() : base("SIMULANT") { }

        // ID.mob.COGITATOR
        const string Cogitator = Mob.SpireOfHolla.COGITATOR;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Spire_of_Holla/simulant";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.SpireOfHolla,
            BattlefieldId = Battlefield.Simulant,
            MaxPlayers = 18,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.SpireOfHolla._0h0 },
            ExitNpcs = new[] { Npc.SpireOfHolla._0h1, Npc.SpireOfHolla._0h2, Npc.SpireOfHolla._0h3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.CenserOfAbandonment },
                Message = Text.SpireOfHolla.FADES_INTO_NOTHINGNESS,
            },
            GrantXP = 3000,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Cogitator, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Cogitator, 9) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Cogitator, 14) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Cogitator) },
                        new[] { new BattlefieldMobId(Cogitator, 5) },
                        new[] { new BattlefieldMobId(Cogitator, 10) },
                    },
                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Cogitator, 1),
                            new BattlefieldMobId(Cogitator, 2),
                            new BattlefieldMobId(Cogitator, 3),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Cogitator, 6),
                            new BattlefieldMobId(Cogitator, 7),
                            new BattlefieldMobId(Cogitator, 8),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Cogitator, 11),
                            new BattlefieldMobId(Cogitator, 12),
                            new BattlefieldMobId(Cogitator, 13),
                        },
                    },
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
                    { Item.VernalVision, 100 },
                    { Item.PunctiliousVision, 100 },
                    { Item.AudaciousVision, 100 },
                    { Item.VividVision, 100 },
                    { Item.EndearingVision, 100 },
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
