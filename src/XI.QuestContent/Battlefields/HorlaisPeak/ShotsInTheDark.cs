// Shots in the Dark (Horlais Peak, BCNM60, Moon Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/shots_in_the_dark.lua (quest rework C3, B3). A plain Battlefield: index 14, 15
// minutes for 3, level cap 60, the Moon Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Orcish_Onager is the essential mob, whose death opens the armoury
// crate with the 6 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class ShotsInTheDark : BattlefieldScript
    {
        public ShotsInTheDark() : base("SHOTS_IN_THE_DARK") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/shots_in_the_dark";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.ShotsInTheDark,
            MaxPlayers = 3,
            LevelCap = 60,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 14,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Orcish_Onager" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 15000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.TeleportRingHolla, 5000 },
                    { Item.TeleportRingVahzl, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.SapientCape, 6500 },
                    { Item.TrainersWristbands, 3500 },
                },
                Rolled(4, new BattlefieldLootGroup
                {
                    { Item.MythrilBeastcoin, 6000 },
                    { Item.GoldBeastcoin, 3000 },
                    { Item.PlatinumBeastcoin, 1000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.RedRock, 400 },
                    { Item.YellowRock, 400 },
                    { Item.BlueRock, 400 },
                    { Item.GreenRock, 400 },
                    { Item.TranslucentRock, 400 },
                    { Item.PurpleRock, 400 },
                    { Item.WhiteRock, 400 },
                    { Item.BlackRock, 400 },
                    { Item.Aquamarine, 400 },
                    { Item.Chrysoberyl, 400 },
                    { Item.Fluorite, 400 },
                    { Item.Jadeite, 400 },
                    { Item.Moonstone, 400 },
                    { Item.Painite, 400 },
                    { Item.Sunstone, 400 },
                    { Item.Zircon, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.SteelIngot, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.HiReraiser, 600 },
                    { Item.VileElixirP1, 600 },
                },
                Rolled(3, new BattlefieldLootGroup
                {
                    { Item.DemonQuiver, 10000 },
                }),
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
