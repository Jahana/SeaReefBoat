// Happy Caster (Navukgo Execution Chamber), a line-for-line port of
// scripts/battlefields/Navukgo_Execution_Chamber/happy_caster.lua (quest rework C3, B7). A plain Battlefield: index 1,
// 30 minutes for 6, no level cap, entered at _1s0 with the key item SECRET_IMPERIAL_ORDER (the initiator's alone,
// onlyInitiator; used up on entry: IMPERIAL_ORDER_BREAKS), _1s1 to _1s3 the exit. Two-faced_Flan is the essential mob,
// whose death opens the armoury crate with the 9 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.NavukgoExecutionChamber
{
    public sealed class HappyCaster : BattlefieldScript
    {
        public HappyCaster() : base("HAPPY_CASTER") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Navukgo_Execution_Chamber/happy_caster";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.NavukgoExecutionChamber,
            BattlefieldId = Battlefield.HappyCaster,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.NavukgoExecutionChamber._1s0 },
            ExitNpcs = new[]
            {
                Npc.NavukgoExecutionChamber._1s1,
                Npc.NavukgoExecutionChamber._1s2,
                Npc.NavukgoExecutionChamber._1s3,
            },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.SecretImperialOrder },
                OnlyInitiator = true,
                Message = Text.NavukgoExecutionChamber.IMPERIAL_ORDER_BREAKS,
            },
            EssentialMobs = { new[] { "Two-faced_Flan" } },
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
                    { Item.ChunkOfFlanMeat, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, LootWeight.ExtremelyHigh },
                    { Item.ArakanSamue, LootWeight.Low },
                    { Item.MensurEpee, LootWeight.Low },
                    { Item.CrudeSword, LootWeight.Low },
                    { Item.Wardancer, LootWeight.Low },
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
                    { Item.BehemothHorn, LootWeight.Normal },
                    { Item.DragonTalon, LootWeight.Normal },
                    { Item.ChunkOfKhromaOre, LootWeight.Normal },
                    { Item.ChunkOfLuminiumOre, LootWeight.Normal },
                },
            },
        };
    }
}
