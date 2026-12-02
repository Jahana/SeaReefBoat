// Like the Wind (Boneyard Gully), a line-for-line port of
// scripts/battlefields/Boneyard_Gully/like_the_wind.lua (quest rework C3, B8). A plain Battlefield: index 1, 15 minutes
// for 18, level cap 75, marked experimental, 2000 experience for the win (grantXP), entered at _081 with the key item
// MIASMA_FILTER (each member's; used up on entry, with no message), _082, _084 and _086 the exits. Race_Runner is the
// essential mob, whose death opens the armoury crate with the 4 loot groups below. Experimental: left out of the menu
// when xi.settings.map.BCNM_ENABLE_EXPERIMENTAL is off, its mobs at twice their level (the framework's
// onBattlefieldInitialize). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BoneyardGully
{
    public sealed class LikeTheWind : BattlefieldScript
    {
        public LikeTheWind() : base("LIKE_THE_WIND") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Boneyard_Gully/like_the_wind";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BoneyardGully,
            BattlefieldId = Battlefield.LikeTheWind,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.BoneyardGully._081 },
            ExitNpcs = new[] { Npc.BoneyardGully._082, Npc.BoneyardGully._084, Npc.BoneyardGully._086 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.MiasmaFilter },
            },
            GrantXP = 2000,
            Experimental = true,
            // the Lua file's TODO, kept: Race Runner has a constant movement mechanic and different hate rules that
            // need to be implemented. See: https://ffxiclopedia.fandom.com/wiki/Like_the_Wind
            EssentialMobs = { new[] { "Race_Runner" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.None, 1400 },
                    { Item.PotOfViridianUrushi, 3100 },
                    { Item.SquareOfGalateia, 2400 },
                    { Item.SquareOfKejusuSatin, 3100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3800 },
                    { Item.Maneater, 1380 },
                    { Item.WaghBaghnakhs, 1720 },
                    { Item.Onimaru, 1380 },
                    { Item.ScrollOfArmysPaeonV, 1720 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3800 },
                    { Item.Maneater, 1380 },
                    { Item.WaghBaghnakhs, 1720 },
                    { Item.Onimaru, 1380 },
                    { Item.ScrollOfArmysPaeonV, 1720 },
                },
            },
        };
    }
}
