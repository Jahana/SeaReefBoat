// Eye of the Tiger (Horlais Peak, BCNM50, Comet Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/eye_of_the_tiger.lua (quest rework C3, B3). A plain Battlefield: index 13, 15
// minutes for 3, level cap 50, the Comet Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Gerjis is the essential mob, whose death opens the armoury crate
// with the 6 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class EyeOfTheTiger : BattlefieldScript
    {
        public EyeOfTheTiger() : base("EYE_OF_THE_TIGER") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/eye_of_the_tiger";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.EyeOfTheTiger,
            MaxPlayers = 3,
            LevelCap = 50,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 13,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CometOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Gerjis" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 8000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.BlackTigerFang, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.None, 4000 },
                    { Item.SliceOfBuffaloMeat, 2000 },
                    { Item.SliceOfDragonMeat, 2000 },
                    { Item.SliceOfCoeurlMeat, 2000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 7000 },
                    { Item.NueFang, 3000 },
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
                    { Item.MahoganyLog, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.PetrifiedLog, 400 },
                    { Item.ChunkOfMythrilOre, 400 },
                    { Item.ChunkOfGoldOre, 400 },
                    { Item.ChunkOfDarksteelOre, 400 },
                    { Item.ChunkOfPlatinumOre, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.PlatinumIngot, 400 },
                    { Item.RamHorn, 400 },
                    { Item.CoralFragment, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.HandfulOfWyvernScales, 400 },
                    { Item.RamSkin, 400 },
                    { Item.ManticoreHide, 400 },
                    { Item.WyvernSkin, 400 },
                    { Item.ScrollOfFreeze, 400 },
                    { Item.ScrollOfQuake, 400 },
                    { Item.ScrollOfRaiseIi, 400 },
                    { Item.ScrollOfRegenIii, 400 },
                    { Item.FireSpiritPact, 400 },
                    { Item.LightSpiritPact, 400 },
                    { Item.Reraiser, 200 },
                    { Item.VileElixir, 200 },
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
