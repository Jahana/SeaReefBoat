// 3, 2, 1... (Waughroon Shrine, BCNM50, Comet Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/3_2_1.lua (quest rework C3, B4). A plain Battlefield: index 5, 30 minutes for
// 6, level cap 50, the Comet Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. One group, the Time Bomb by name, whose allDeath is the file's own
// function (TimeBombDeath): the win (handleAllMonstersDefeated, the area's armoury crate with the 6 loot groups below)
// unless the battlefield's timeBombExploded is 1, which the bomb's mob script sets when it uses its self-destruct
// (Time_Bomb.lua:79-81); the bomb's despawn then ends the battlefield (setTimeLimit(0), Time_Bomb.lua:95-96). The file
// overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class ThreeTwoOne : BattlefieldScript
    {
        public ThreeTwoOne() : base("THREE_TWO_ONE") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/3_2_1";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.ThreeTwoOne,
            MaxPlayers = 6,
            LevelCap = 50,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 5,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CometOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Time_Bomb" },
                    AllDeath = TimeBombDeath,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 12000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.PinchOfBombAsh, 10000 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.BombArm, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.Kageboshi, 5000 },
                    { Item.Odenta, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.OceanBelt, 2000 },
                    { Item.ForestBelt, 2000 },
                    { Item.SteppeBelt, 2000 },
                    { Item.JungleBelt, 2000 },
                    { Item.DesertBelt, 2000 },
                },
                Rolled(2, new BattlefieldLootGroup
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
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }

        // the group's allDeath, the file's own function(battlefield, mob): the bomb's mob script sets the battlefield's
        // timeBombExploded when it uses its self-destruct
        static void TimeBombDeath(IBattlefieldContext q, IBattlefieldMob mob)
        {
            // Check to see if the bomb died from self-destruct, if not, we win.
            if (q.Battlefield.LocalVar("timeBombExploded") != 1)
            {
                q.Framework.HandleAllMonstersDefeated(mob);
            }
        }
    }
}
