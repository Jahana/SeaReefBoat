// Call to Arms (Talacca Cove), a line-for-line port of
// scripts/battlefields/Talacca_Cove/call_to_arms.lua (quest rework C3, B7). A plain Battlefield: index 0, 30 minutes
// for 6, level cap 60, entered at _1l0 with the key item CONFIDENTIAL_IMPERIAL_ORDER (the initiator's alone,
// onlyInitiator; used up on entry: IMPERIAL_ORDER_BREAKS), _1l1 to _1l3 the exit. Two groups by name: the Imp Bandsman,
// and the Imp Bandsman with its adds (spawned false), whose allDeath is handleAllMonstersDefeated (the area's armoury
// crate with the 8 loot groups below). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.TalaccaCove
{
    public sealed class CallToArms : BattlefieldScript
    {
        public CallToArms() : base("CALL_TO_ARMS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Talacca_Cove/call_to_arms";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.TalaccaCove,
            BattlefieldId = Battlefield.CallToArms,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 0,
            EntryNpcs = new[] { Npc.TalaccaCove._1l0 },
            ExitNpcs = new[] { Npc.TalaccaCove._1l1, Npc.TalaccaCove._1l2, Npc.TalaccaCove._1l3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.ConfidentialImperialOrder },
                OnlyInitiator = true,
                Message = Text.TalaccaCove.IMPERIAL_ORDER_BREAKS,
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Imp_Bandsman" },
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Imp_Bandsman", "Imp_Bandsman_Add" },
                    Spawned = false,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 8000 },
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
                    { Item.GlassSheet, 2500 },
                    { Item.BundleOfHomunculusNerves, 2500 },
                    { Item.SquareOfPolyflan, 2500 },
                    { Item.PetrifiedLog, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfMaidensVirelai, 1250 },
                    { Item.ScrollOfCarnageElegy, 1250 },
                    { Item.ScrollOfAeroIv, 1250 },
                    { Item.ScrollOfFlare, 1250 },
                    { Item.ScrollOfFlood, 1250 },
                    { Item.ScrollOfTornado, 1250 },
                    { Item.DarkSpiritPact, 1250 },
                    { Item.LightSpiritPact, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ChocoboEggALittleWarm, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ImpWing, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.TemplarSabatons, 1250 },
                    { Item.BuskersCape, 1250 },
                    { Item.DominionRing, 1250 },
                    { Item.ImmortalsEarring, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 4000 },
                    { Item.ChunkOfPlatinumOre, 1500 },
                    { Item.ChunkOfDarksteelOre, 1500 },
                    { Item.ChunkOfAdamanOre, 1500 },
                    { Item.ChunkOfOrichalcumOre, 1500 },
                },
            },
        };
    }
}
