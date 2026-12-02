// Petrifying Pair (Ghelsba Outpost), a line-for-line port of
// scripts/battlefields/Ghelsba_Outpost/petrifying_pair.lua (quest rework C3, B6). A plain Battlefield: index 3, 15
// minutes for 3, level cap 30, the area fixed at 1, the Sky Orb traded to Hut_Door and worn on entry
// (A_CRACK_HAS_FORMED), a worn one refused (ORB_IS_CRACKED), no exit NPC. Kalamainu, Kilioa are the essential mobs,
// whose deaths open the armoury crate with the 6 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.GhelsbaOutpost
{
    public sealed class PetrifyingPair : BattlefieldScript
    {
        public PetrifyingPair() : base("PETRIFYING_PAIR") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Ghelsba_Outpost/petrifying_pair";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.GhelsbaOutpost,
            BattlefieldId = Battlefield.PetrifyingPair,
            MaxPlayers = 3,
            LevelCap = 30,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 3,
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
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Mob.GhelsbaOutpost.KALAMAINU, 2) },
            },
            EssentialMobs = { new[] { "Kalamainu", "Kilioa" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.LizardSkin, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.LizardSkin, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9000 },
                    { Item.LeapingBoots, 1000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.AvatarBelt, 500 },
                    { Item.AxeBelt, 500 },
                    { Item.CestusBelt, 500 },
                    { Item.DaggerBelt, 500 },
                    { Item.GunBelt, 500 },
                    { Item.KatanaObi, 500 },
                    { Item.LanceBelt, 500 },
                    { Item.MaceBelt, 500 },
                    { Item.PickBelt, 500 },
                    { Item.RapierBelt, 500 },
                    { Item.Sarashi, 500 },
                    { Item.ScytheBelt, 500 },
                    { Item.ShieldBelt, 500 },
                    { Item.SongBelt, 500 },
                    { Item.StaffBelt, 500 },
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
                    { Item.Sardonyx, 50 },
                    { Item.AmberStone, 50 },
                    { Item.LapisLazuli, 50 },
                    { Item.Tourmaline, 50 },
                    { Item.ClearTopaz, 50 },
                    { Item.Amethyst, 50 },
                    { Item.LightOpal, 50 },
                    { Item.Onyx, 50 },
                    { Item.HiEther, 100 },
                }),
                new BattlefieldLootGroup
                {
                    { Item.JugOfColdCarrionBroth, 4500 },
                    { Item.ScrollOfAbsorbAgi, 900 },
                    { Item.ScrollOfAbsorbInt, 900 },
                    { Item.ScrollOfAbsorbVit, 900 },
                    { Item.ScrollOfMagicFinale, 950 },
                    { Item.ScrollOfDispel, 450 },
                    { Item.ScrollOfErase, 450 },
                    { Item.ScrollOfUtsusemiNi, 450 },
                    { Item.HiPotion, 500 },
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
