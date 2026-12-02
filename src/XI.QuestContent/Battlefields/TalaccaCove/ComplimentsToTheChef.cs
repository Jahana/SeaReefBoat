// Compliments to the Chef (Talacca Cove), a line-for-line port of
// scripts/battlefields/Talacca_Cove/compliments_to_the_chef.lua (quest rework C3, B7). A plain Battlefield: index 1, 30
// minutes for 6, no level cap, entered at _1l0 with the key item SECRET_IMPERIAL_ORDER (the initiator's alone,
// onlyInitiator; used up on entry: IMPERIAL_ORDER_BREAKS), _1l1 to _1l3 the exit. Angler_Orobon is the essential mob,
// whose death opens the armoury crate with the 9 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.TalaccaCove
{
    public sealed class ComplimentsToTheChef : BattlefieldScript
    {
        public ComplimentsToTheChef() : base("COMPLIMENTS_TO_THE_CHEF") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Talacca_Cove/compliments_to_the_chef";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.TalaccaCove,
            BattlefieldId = Battlefield.ComplimentsToTheChef,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.TalaccaCove._1l0 },
            ExitNpcs = new[] { Npc.TalaccaCove._1l1, Npc.TalaccaCove._1l2, Npc.TalaccaCove._1l3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.SecretImperialOrder },
                OnlyInitiator = true,
                Message = Text.TalaccaCove.IMPERIAL_ORDER_BREAKS,
            },
            EssentialMobs = { new[] { "Angler_Orobon" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, LootWeight.Normal, 12000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.CharismaPotion, LootWeight.Normal },
                    { Item.IcarusWing, LootWeight.Normal },
                    { Item.IntelligencePotion, LootWeight.Normal },
                    { Item.MindPotion, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.BottleOfSieglindePutty, LootWeight.Normal },
                    { Item.BrassTank, LootWeight.Normal },
                    { Item.MerrowScale, LootWeight.Normal },
                    { Item.AhrimanWing, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfErase, LootWeight.High },
                    { Item.ScrollOfProtectraIv, LootWeight.High },
                    { Item.ScrollOfBlizzardIv, LootWeight.Normal },
                    { Item.ScrollOfDispel, LootWeight.Normal },
                    { Item.ScrollOfProtectIv, LootWeight.Normal },
                    { Item.ScrollOfQuake, LootWeight.Normal },
                    { Item.ScrollOfReraiseIii, LootWeight.Normal },
                    { Item.ScrollOfWaterIv, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChocoboEggSomewhatWarm, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChunkOfOrobonMeat, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, LootWeight.ExtremelyHigh },
                    { Item.PieceOfHabuSkin, LootWeight.Normal },
                    { Item.SquareOfRainbowCloth, LootWeight.Normal },
                    { Item.BuffaloHorn, LootWeight.Low },
                    { Item.SquareOfWamouraCloth, LootWeight.Low },
                    { Item.SquareOfRedGrassCloth, LootWeight.VeryLow },
                    { Item.SquareOfKarakulCloth, LootWeight.VeryLow },
                    { Item.SquareOfRaxa, LootWeight.VeryLow },
                    { Item.PotOfUrushi, LootWeight.VeryLow },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, LootWeight.ExtremelyHigh },
                    { Item.BitterCorset, LootWeight.VeryLow },
                    { Item.KawahoriKabuto, LootWeight.VeryLow },
                    { Item.RequiemFlute, LootWeight.VeryLow },
                    { Item.TensionSpringIi, LootWeight.ExtremelyLow },
                    { Item.AcceleratorIi, LootWeight.ExtremelyLow },
                    { Item.ArmorPlateIi, LootWeight.ExtremelyLow },
                    { Item.AutoRepairKitIi, LootWeight.ExtremelyLow },
                    { Item.ManaTankIi, LootWeight.ExtremelyLow },
                    { Item.StabilizerIi, LootWeight.ExtremelyLow },
                },
                new BattlefieldLootGroup
                {
                    { Item.BehemothHorn, LootWeight.Normal },
                    { Item.DragonTalon, LootWeight.Normal },
                    { Item.ChunkOfKhromaOre, LootWeight.Normal },
                    { Item.ChunkOfLuminiumOre, LootWeight.Normal },
                },
            },
        };
    }
}
