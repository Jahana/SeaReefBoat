// Playing Host (Spire of Mea), a line-for-line port of
// scripts/battlefields/Spire_of_Mea/playing_host.lua (quest rework C3, B8). A plain Battlefield: index 1, 30 minutes
// for 18, level cap 30, 3000 experience for the win (grantXP), entered at _0l0 with the key item CENSER_OF_ANIMUS (each
// member's; used up on entry: FADES_INTO_NOTHINGNESS), _0l1, _0l2 and _0l3 the exits. Two groups by id per area: the
// Envier (superlinkGroup 1), whose death wins (handleAllMonstersDefeated, the area's armoury crate with the 2 loot
// groups below), and the three Seethers (superlinkGroup 1, spawned false). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.SpireOfMea
{
    public sealed class PlayingHost : BattlefieldScript
    {
        public PlayingHost() : base("PLAYING_HOST") { }

        // ID.mob.ENVIER
        const string Envier = Mob.SpireOfMea.ENVIER;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Spire_of_Mea/playing_host";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.SpireOfMea,
            BattlefieldId = Battlefield.PlayingHost,
            MaxPlayers = 18,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.SpireOfMea._0l0 },
            ExitNpcs = new[] { Npc.SpireOfMea._0l1, Npc.SpireOfMea._0l2, Npc.SpireOfMea._0l3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.CenserOfAnimus },
                Message = Text.SpireOfMea.FADES_INTO_NOTHINGNESS,
            },
            GrantXP = 3000,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Envier, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Envier, 9) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Envier, 14) },
            },
            Groups =
            {
                // Envier
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Envier) },
                        new[] { new BattlefieldMobId(Envier, 5) },
                        new[] { new BattlefieldMobId(Envier, 10) },
                    },
                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                // Seether
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Envier, 1),
                            new BattlefieldMobId(Envier, 2),
                            new BattlefieldMobId(Envier, 3),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Envier, 6),
                            new BattlefieldMobId(Envier, 7),
                            new BattlefieldMobId(Envier, 8),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Envier, 11),
                            new BattlefieldMobId(Envier, 12),
                            new BattlefieldMobId(Envier, 13),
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
                    { Item.SolemnVision, 100 },
                    { Item.ValiantVision, 100 },
                    { Item.PretentiousVision, 100 },
                    { Item.MaliciousVision, 100 },
                    { Item.PristineVision, 100 },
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
