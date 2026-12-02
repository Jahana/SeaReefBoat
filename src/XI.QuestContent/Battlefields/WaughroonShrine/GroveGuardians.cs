// Grove Guardians (Waughroon Shrine, BCNM30, Sky Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/grove_guardians.lua (quest rework C3, B4). A plain Battlefield: index 11, 30
// minutes for 6, level cap 30, the Sky Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Metsanneitsyt, Metsanhaltija are the essential mobs, whose deaths
// open the armoury crate with the 9 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class GroveGuardians : BattlefieldScript
    {
        public GroveGuardians() : base("GROVE_GUARDIANS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/grove_guardians";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.GroveGuardians,
            MaxPlayers = 6,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 11,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Metsanneitsyt", "Metsanhaltija" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 4000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BagOfHerbSeeds, 3333 },
                    { Item.BagOfVegetableSeeds, 3333 },
                    { Item.BagOfGrainSeeds, 3334 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.WrestlersMantle, 2500 },
                    { Item.MagiciansMantle, 2500 },
                    { Item.PilferersMantle, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.HealersShield, 2500 },
                    { Item.GeninAspis, 2500 },
                    { Item.KillerTarge, 2500 },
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
                    { Item.BagOfHerbSeeds, 1666 },
                    { Item.BagOfVegetableSeeds, 1666 },
                    { Item.BagOfGrainSeeds, 1667 },
                },
                new BattlefieldLootGroup
                {
                    { Item.HornQuiver, 2500 },
                    { Item.ScorpionQuiver, 2500 },
                    { Item.ScrollOfMagicFinale, 2000 },
                    { Item.ScrollOfDispel, 1000 },
                    { Item.ScrollOfUtsusemiNi, 1000 },
                    { Item.ScrollOfErase, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MannequinBody, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9500 },
                    { Item.MannequinHands, 500 },
                },
            },
        };
    }
}
