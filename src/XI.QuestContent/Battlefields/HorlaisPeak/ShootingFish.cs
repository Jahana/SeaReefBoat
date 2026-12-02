// Shooting Fish (Horlais Peak, BCNM20, Cloudy Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/shooting_fish.lua (quest rework C3, B3). A plain Battlefield: index 9, 15 minutes
// for 3, level cap 20, the Cloudy Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Sniper_Pugil and Archer_Pugil (one and two per arena) are the essential
// mob names; the last death opens the armoury crate with the 7 loot groups below. The file overrides no framework
// method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class ShootingFish : BattlefieldScript
    {
        public ShootingFish() : base("SHOOTING_FISH") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/shooting_fish";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.ShootingFish,
            MaxPlayers = 3,
            LevelCap = 20,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 9,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CloudyOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Sniper_Pugil", "Archer_Pugil" } },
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
                    { Item.PurpleRock, 250 },
                    { Item.WhiteRock, 250 },
                    { Item.GreenRock, 250 },
                    { Item.YellowRock, 250 },
                    { Item.BlueRock, 250 },
                    { Item.RedRock, 250 },
                    { Item.TranslucentRock, 250 },
                    { Item.PlatoonBow, 750 },
                    { Item.PlatoonMace, 750 },
                    { Item.PlatoonDisc, 750 },
                    { Item.PlatoonGun, 750 },
                    { Item.PlatoonCesti, 750 },
                    { Item.PlatoonCutter, 750 },
                    { Item.PlatoonSpatha, 750 },
                    { Item.PlatoonZaghnal, 750 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.ShallShell, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.ShallShell, 2500 },
                    { Item.HandfulOfPugilScales, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfBlazeSpikes, 3500 },
                    { Item.ScrollOfHordeLullaby, 3500 },
                    { Item.ThunderSpiritPact, 2500 },
                    { Item.ScrollOfWarp, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MannequinHead, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9500 },
                    { Item.MannequinBody, 500 },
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
