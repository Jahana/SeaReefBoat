// Wings of Fury (Ghelsba Outpost), a line-for-line port of
// scripts/battlefields/Ghelsba_Outpost/wings_of_fury.lua (quest rework C3, B6). A plain Battlefield: index 2, 15
// minutes for 3, level cap 20, the area fixed at 1, the Cloudy Orb traded to Hut_Door and worn on entry
// (A_CRACK_HAS_FORMED), a worn one refused (ORB_IS_CRACKED), no exit NPC. Colo-colo, Furies are the essential mobs,
// whose deaths open the armoury crate with the 5 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.GhelsbaOutpost
{
    public sealed class WingsOfFury : BattlefieldScript
    {
        public WingsOfFury() : base("WINGS_OF_FURY") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Ghelsba_Outpost/wings_of_fury";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.GhelsbaOutpost,
            BattlefieldId = Battlefield.WingsOfFury,
            MaxPlayers = 3,
            LevelCap = 20,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 2,
            Area = 1,
            EntryNpcs = new[] { Npc.GhelsbaOutpost.HutDoor },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CloudyOrb },
                WearMessage = Text.GhelsbaOutpost.A_CRACK_HAS_FORMED,
                WornMessage = Text.GhelsbaOutpost.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.GhelsbaOutpost.COLO_COLO, 3) },
            },
            EssentialMobs = { new[] { "Colo-colo", "Furies" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 1500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.MythrilBeastcoin, 2000 },
                    { Item.BlackRock, 250 },
                    { Item.BlueRock, 250 },
                    { Item.GreenRock, 250 },
                    { Item.PurpleRock, 250 },
                    { Item.RedRock, 250 },
                    { Item.TranslucentRock, 250 },
                    { Item.WhiteRock, 250 },
                    { Item.YellowRock, 250 },
                    { Item.Ganko, 750 },
                    { Item.Gunromaru, 750 },
                    { Item.PlatoonAxe, 750 },
                    { Item.PlatoonDagger, 750 },
                    { Item.PlatoonEdge, 750 },
                    { Item.PlatoonLance, 750 },
                    { Item.PlatoonPole, 750 },
                    { Item.PlatoonSword, 750 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.BatFang, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3500 },
                    { Item.AstralRing, 1500 },
                    { Item.BatWing, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ThunderSpiritPact, 2500 },
                    { Item.ScrollOfInvisible, 2500 },
                    { Item.ScrollOfSneak, 2500 },
                    { Item.ScrollOfDeodorize, 2500 },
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
