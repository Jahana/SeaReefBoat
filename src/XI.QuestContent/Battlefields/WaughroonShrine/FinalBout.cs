// The Final Bout (Waughroon Shrine, BCNM50, Comet Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/final_bout.lua (quest rework C3, B4). A plain Battlefield: index 14, 3 minutes
// for 3, level cap 50, the Comet Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. The_Waughroon_Kid is the essential group, whose deaths open the armoury
// crate with the 6 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class FinalBout : BattlefieldScript
    {
        public FinalBout() : base("FINAL_BOUT") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/final_bout";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.FinalBout,
            MaxPlayers = 3,
            LevelCap = 50,
            // utils.minutes(3)
            TimeLimit = 3 * 60,
            Index = 14,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CometOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "The_Waughroon_Kid" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 8000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.BagOfTreeCuttings, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.BagOfTreeCuttings, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ClumpOfBoyahdaMoss, 10000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.ManaCirclet, 620 },
                    { Item.RivalRibbon, 620 },
                    { Item.ShockMask, 620 },
                    { Item.SuperRibbon, 620 },
                    { Item.IvoryMitts, 620 },
                    { Item.RushGloves, 620 },
                    { Item.SlyGauntlets, 620 },
                    { Item.SpikedFingerGauntlets, 620 },
                    { Item.EsotericMantle, 620 },
                    { Item.HeavyMantle, 620 },
                    { Item.SnipersMantle, 620 },
                    { Item.TemplarsMantle, 620 },
                    { Item.BenignNecklace, 620 },
                    { Item.HatefulCollar, 620 },
                    { Item.IntellectTorque, 620 },
                    { Item.StormGorget, 620 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfQuake, 620 },
                    { Item.ScrollOfFreeze, 620 },
                    { Item.ScrollOfRaiseIi, 620 },
                    { Item.ScrollOfRegenIii, 620 },
                    { Item.PieceOfWisteriaLumber, 620 },
                    { Item.MahoganyLog, 620 },
                    { Item.EbonyLog, 620 },
                    { Item.PetrifiedLog, 620 },
                    { Item.DarksteelIngot, 620 },
                    { Item.GoldIngot, 620 },
                    { Item.MythrilIngot, 620 },
                    { Item.HandfulOfWyvernScales, 620 },
                    { Item.RamHorn, 620 },
                    { Item.WyvernSkin, 620 },
                    { Item.RamSkin, 620 },
                    { Item.CoralFragment, 620 },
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
