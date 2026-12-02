// Making a Mockery (Jade Sepulcher), a line-for-line port of
// scripts/battlefields/Jade_Sepulcher/making_a_mockery.lua (quest rework C3, B6). A plain Battlefield: index 0, 30
// minutes for 6, level cap 60, entered at _1v0 with the key item CONFIDENTIAL_IMPERIAL_ORDER (the initiator's alone,
// onlyInitiator; used up on entry: IMPERIAL_ORDER_BREAKS), _1v1 to _1v3 the exit. Mocking_Colibri is the essential mob,
// whose death opens the armoury crate with the 9 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.JadeSepulcher
{
    public sealed class MakingAMockery : BattlefieldScript
    {
        public MakingAMockery() : base("MAKING_A_MOCKERY") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Jade_Sepulcher/making_a_mockery";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.JadeSepulcher,
            BattlefieldId = Battlefield.MakingAMockery,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 0,
            EntryNpcs = new[] { Npc.JadeSepulcher._1v0 },
            ExitNpcs = new[] { Npc.JadeSepulcher._1v1, Npc.JadeSepulcher._1v2, Npc.JadeSepulcher._1v3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ConfidentialImperialOrder },
                OnlyInitiator = true,
                Message = Text.JadeSepulcher.IMPERIAL_ORDER_BREAKS,
            },
            EssentialMobs = { new[] { "Mocking_Colibri" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, LootWeight.Normal, 8000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AgilityPotion, LootWeight.Normal },
                    { Item.VitalityPotion, LootWeight.Normal },
                    { Item.StrengthPotion, LootWeight.Normal },
                    { Item.DexterityPotion, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.SquareOfPolyflan, LootWeight.High },
                    { Item.BundleOfHomunculusNerves, LootWeight.Normal },
                    { Item.GlassSheet, LootWeight.Low },
                    { Item.PetrifiedLog, LootWeight.Low },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfAeroIv, LootWeight.Normal },
                    { Item.ScrollOfMaidensVirelai, LootWeight.Normal },
                    { Item.ScrollOfCarnageElegy, LootWeight.Normal },
                    { Item.ScrollOfFlare, LootWeight.Normal },
                    { Item.ScrollOfFlood, LootWeight.Normal },
                    { Item.ScrollOfTornado, LootWeight.Normal },
                    { Item.DarkSpiritPact, LootWeight.Normal },
                    { Item.LightSpiritPact, LootWeight.Normal },
                    { Item.LoudspeakerIi, LootWeight.VeryLow },
                    { Item.AcceleratorIi, LootWeight.VeryLow },
                    { Item.StabilizerIi, LootWeight.VeryLow },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChocoboEggALittleWarm, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.ColibriFeather, LootWeight.Normal },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, LootWeight.ExtremelyHigh },
                    { Item.ChunkOfDarksteelOre, LootWeight.Normal },
                    { Item.DemonHorn, LootWeight.Normal },
                    { Item.IyoScale, LootWeight.Low },
                    { Item.SquareOfMoblinweave, LootWeight.Low },
                    { Item.AluminumSheet, LootWeight.VeryLow },
                    { Item.MythrilCoil, LootWeight.VeryLow },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, LootWeight.ExtremelyHigh },
                    { Item.ImmortalsCape, LootWeight.Low },
                    { Item.DeadeyeGloves, LootWeight.Low },
                    { Item.LeechScimitar, LootWeight.Low },
                    { Item.PiratesEarring, LootWeight.Low },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChunkOfPlatinumOre, LootWeight.VeryHigh },
                    { Item.ChunkOfDarksteelOre, LootWeight.VeryHigh },
                    { Item.ChunkOfAdamanOre, LootWeight.Normal },
                    { Item.ChunkOfOrichalcumOre, LootWeight.Low },
                    { Item.DemonHorn, LootWeight.Low },
                },
            },
        };
    }
}
