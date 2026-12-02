// Toadal Recall (Ghelsba Outpost), a line-for-line port of
// scripts/battlefields/Ghelsba_Outpost/toadal_recall.lua (quest rework C3, B6). A plain Battlefield: index 4, 30
// minutes for 6, level cap 30, the area fixed at 1, the Sky Orb traded to Hut_Door and worn on entry
// (A_CRACK_HAS_FORMED), a worn one refused (ORB_IS_CRACKED), no exit NPC. Toadpillow, Toadsquab, Toadbolster,
// Toadcushion are the essential mobs, whose deaths open the armoury crate with the 7 loot groups below. The file
// overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.GhelsbaOutpost
{
    public sealed class ToadalRecall : BattlefieldScript
    {
        public ToadalRecall() : base("TOADAL_RECALL") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Ghelsba_Outpost/toadal_recall";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.GhelsbaOutpost,
            BattlefieldId = Battlefield.ToadalRecall,
            MaxPlayers = 6,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 4,
            Area = 1,
            EntryNpcs = new[] { Npc.GhelsbaOutpost.HutDoor },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.GhelsbaOutpost.A_CRACK_HAS_FORMED,
                WornMessage = Text.GhelsbaOutpost.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.GhelsbaOutpost.TOADPILLOW, 4) },
            },
            EssentialMobs = { new[] { "Toadpillow", "Toadsquab", "Toadbolster", "Toadcushion" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 4000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.KingTruffle, 2500 },
                    { Item.Woozyshroom, 2500 },
                    { Item.Danceshroom, 2500 },
                    { Item.Sleepshroom, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.MercenarysTarge, 2500 },
                    { Item.BeatersAspis, 2500 },
                    { Item.PilferersAspis, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.TrimmersMantle, 2500 },
                    { Item.GeninMantle, 2500 },
                    { Item.WarlocksMantle, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 8000 },
                    { Item.ChunkOfIronOre, 200 },
                    { Item.ChunkOfSilverOre, 200 },
                    { Item.ChunkOfMythrilOre, 200 },
                    { Item.ChunkOfDarksteelOre, 200 },
                    { Item.IronIngot, 200 },
                    { Item.SteelIngot, 200 },
                    { Item.SilverIngot, 200 },
                    { Item.MythrilIngot, 200 },
                    { Item.ChestnutLog, 200 },
                    { Item.ElmLog, 200 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.KingTruffle, 1250 },
                    { Item.Woozyshroom, 1250 },
                    { Item.Danceshroom, 1250 },
                    { Item.Sleepshroom, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 1000 },
                    { Item.MannequinHead, 3000 },
                    { Item.MannequinBody, 3000 },
                    { Item.MannequinHands, 3000 },
                },
            },
        };
    }
}
