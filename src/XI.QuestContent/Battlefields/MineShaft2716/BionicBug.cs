// Bionic Bug (Mine Shaft #2716), a line-for-line port of
// scripts/battlefields/Mine_Shaft_2716/bionic_bug.lua (quest rework C3, B7). A plain Battlefield: index 2, 30 minutes
// for 18, level cap 75, 3000 experience for the win (grantXP), entered at _0d0 with the key item
// SHAFT_2716_OPERATING_LEVER (each member's; used up on entry: SNAPS_IN_TWO), _0d1 to _0d3 the exit. Bugboy is the
// essential mob, whose death opens the armoury crate with the 4 loot groups below. The file overrides no framework
// method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.MineShaft2716
{
    public sealed class BionicBug : BattlefieldScript
    {
        public BionicBug() : base("BIONIC_BUG") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Mine_Shaft_2716/bionic_bug";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.MineShaft2716,
            BattlefieldId = Battlefield.BionicBug,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.MineShaft2716._0d0 },
            ExitNpcs = new[] { Npc.MineShaft2716._0d1, Npc.MineShaft2716._0d2, Npc.MineShaft2716._0d3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.Shaft2716OperatingLever },
                Message = Text.MineShaft2716.SNAPS_IN_TWO,
            },
            GrantXP = 3000,
            EssentialMobs = { new[] { "Bugboy" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.DragonBone, 3334 },
                    { Item.PieceOfCassiaLumber, 3333 },
                    { Item.SquareOfEltoroLeather, 3333 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 6250 },
                    { Item.CommandersCape, 750 },
                    { Item.FaerieHairpin, 1000 },
                    { Item.MartialKnife, 750 },
                    { Item.MartialScythe, 750 },
                    { Item.ScrollOfRaiseIii, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 6250 },
                    { Item.CommandersCape, 750 },
                    { Item.FaerieHairpin, 1000 },
                    { Item.MartialKnife, 750 },
                    { Item.MartialScythe, 750 },
                    { Item.ScrollOfRaiseIii, 500 },
                },
            },
        };
    }
}
