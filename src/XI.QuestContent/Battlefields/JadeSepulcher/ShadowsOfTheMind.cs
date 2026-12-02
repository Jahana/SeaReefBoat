// Shadows of the Mind (Jade Sepulcher), a line-for-line port of
// scripts/battlefields/Jade_Sepulcher/Shadows_of_the_Mind.lua (quest rework C3, B6). A plain Battlefield: index 1, 30
// minutes for 6, no level cap, entered at _1v0 with the key item SECRET_IMPERIAL_ORDER (the initiator's alone,
// onlyInitiator; used up on entry: IMPERIAL_ORDER_BREAKS), _1v1 to _1v3 the exit. Two groups by name: the Phantom Puk,
// whose allDeath is handleAllMonstersDefeated (the area's armoury crate with the 9 loot groups below), and its clones,
// spawned false. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.JadeSepulcher
{
    public sealed class ShadowsOfTheMind : BattlefieldScript
    {
        public ShadowsOfTheMind() : base("SHADOWS_OF_THE_MIND") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Jade_Sepulcher/Shadows_of_the_Mind";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.JadeSepulcher,
            BattlefieldId = Battlefield.ShadowsOfTheMind,
            MaxPlayers = 6,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.JadeSepulcher._1v0 },
            ExitNpcs = new[] { Npc.JadeSepulcher._1v1, Npc.JadeSepulcher._1v2, Npc.JadeSepulcher._1v3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.SecretImperialOrder },
                OnlyInitiator = true,
                Message = Text.JadeSepulcher.IMPERIAL_ORDER_BREAKS,
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Phantom_Puk" },
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },

                new BattlefieldGroup
                {
                    Mobs = new[] { "Phantom_Puk_Clone" },
                    Spawned = false,
                },
            },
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
                    { Item.PukWing, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, LootWeight.ExtremelyHigh },
                    { Item.CompanyFleuret, LootWeight.Low },
                    { Item.MagnetKnife, LootWeight.Low },
                    { Item.SacrificeTorque, LootWeight.Low },
                    { Item.TournamentLance, LootWeight.Low },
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
