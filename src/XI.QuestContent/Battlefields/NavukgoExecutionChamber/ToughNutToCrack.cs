// Tough Nut to Crack (Navukgo Execution Chamber), a line-for-line port of
// scripts/battlefields/Navukgo_Execution_Chamber/tough_nut_to_crack.lua (quest rework C3, B7). A plain Battlefield:
// index 0, 30 minutes for 6, level cap 60, entered at _1s0 with the key item CONFIDENTIAL_IMPERIAL_ORDER (the
// initiator's alone, onlyInitiator; used up on entry: IMPERIAL_ORDER_BREAKS), _1s1 to _1s3 the exit. Watch_Wamoura is
// the essential mob, whose death opens the armoury crate with the 10 loot groups below. The file overrides no framework
// method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.NavukgoExecutionChamber
{
    public sealed class ToughNutToCrack : BattlefieldScript
    {
        public ToughNutToCrack() : base("TOUGH_NUT_TO_CRACK") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Navukgo_Execution_Chamber/tough_nut_to_crack";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.NavukgoExecutionChamber,
            BattlefieldId = Battlefield.ToughNutToCrack,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 0,
            EntryNpcs = new[] { Npc.NavukgoExecutionChamber._1s0 },
            ExitNpcs = new[]
            {
                Npc.NavukgoExecutionChamber._1s1,
                Npc.NavukgoExecutionChamber._1s2,
                Npc.NavukgoExecutionChamber._1s3,
            },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ConfidentialImperialOrder },
                OnlyInitiator = true,
                Message = Text.NavukgoExecutionChamber.IMPERIAL_ORDER_BREAKS,
            },
            EssentialMobs = { new[] { "Watch_Wamoura" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 8000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.GobniusRing, 1250 },
                    { Item.BuskersEarring, 1250 },
                    { Item.PiratesCape, 1250 },
                    { Item.StrikeSubligar, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AgilityPotion, 2500 },
                    { Item.VitalityPotion, 2500 },
                    { Item.StrengthPotion, 2500 },
                    { Item.DexterityPotion, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChunkOfPlatinumOre, 4000 },
                    { Item.ChunkOfDarksteelOre, 4000 },
                    { Item.ChunkOfAdamanOre, 1000 },
                    { Item.ChunkOfOrichalcumOre, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.ChunkOfPlatinumOre, 2000 },
                    { Item.ChunkOfDarksteelOre, 2000 },
                    { Item.ChunkOfAdamanOre, 500 },
                    { Item.ChunkOfOrichalcumOre, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.AluminumSheet, 1250 },
                    { Item.IyoScale, 1250 },
                    { Item.SquareOfMoblinweave, 1250 },
                    { Item.PetrifiedLog, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfAeroIv, 1250 },
                    { Item.ScrollOfCarnageElegy, 1250 },
                    { Item.ScrollOfMaidensVirelai, 1250 },
                    { Item.ScrollOfFlare, 1250 },
                    { Item.ScrollOfFlood, 1250 },
                    { Item.ScrollOfTornado, 1250 },
                    { Item.DarkSpiritPact, 1250 },
                    { Item.LightSpiritPact, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.GlassSheet, 2000 },
                    { Item.BundleOfHomunculusNerves, 2000 },
                    { Item.SquareOfPolyflan, 2000 },
                    { Item.DemonHorn, 2000 },
                    { Item.MythrilGearMachine, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChocoboEggALittleWarm, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.WamouraCocoon, 10000 },
                },
            },
        };
    }
}
