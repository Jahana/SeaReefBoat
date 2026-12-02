// Birds of a Feather (Waughroon Shrine, BCNM30, Sky Orb), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/birds_of_a_feather.lua (quest rework C3, B4). A plain Battlefield: index 9, 15
// minutes for 3, level cap 30, the Sky Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Macha, Neman are the essential mobs, whose deaths open the armoury
// crate with the 5 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class BirdsOfAFeather : BattlefieldScript
    {
        public BirdsOfAFeather() : base("BIRDS_OF_A_FEATHER") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/birds_of_a_feather";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.WaughroonShrine,
            BattlefieldId = Battlefield.BirdsOfAFeather,
            MaxPlayers = 3,
            LevelCap = 30,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 9,
            EntryNpcs = new[] { Npc.WaughroonShrine.BCEntrance },
            ExitNpcs = new[] { Npc.WaughroonShrine.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.WaughroonShrine.A_CRACK_HAS_FORMED,
                WornMessage = Text.WaughroonShrine.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Macha", "Neman" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BirdFeather, 10000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.BirdEgg, 2500 },
                    { Item.BirdFeather, 2500 },
                }),
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.AvatarBelt, 250 },
                    { Item.AxeBelt, 250 },
                    { Item.CestusBelt, 250 },
                    { Item.DaggerBelt, 250 },
                    { Item.GunBelt, 250 },
                    { Item.KatanaObi, 250 },
                    { Item.LanceBelt, 250 },
                    { Item.MaceBelt, 250 },
                    { Item.PickBelt, 250 },
                    { Item.RapierBelt, 250 },
                    { Item.Sarashi, 250 },
                    { Item.ScytheBelt, 250 },
                    { Item.ShieldBelt, 250 },
                    { Item.SongBelt, 250 },
                    { Item.StaffBelt, 250 },
                    { Item.AshigaruEarring, 250 },
                    { Item.BeatersEarring, 250 },
                    { Item.EsquiresEarring, 250 },
                    { Item.GeninEarring, 250 },
                    { Item.HealersEarring, 250 },
                    { Item.KillerEarring, 250 },
                    { Item.MagiciansEarring, 250 },
                    { Item.MercenarysEarring, 250 },
                    { Item.PilferersEarring, 250 },
                    { Item.SingersEarring, 250 },
                    { Item.TrimmersEarring, 250 },
                    { Item.WarlocksEarring, 250 },
                    { Item.WizardsEarring, 250 },
                    { Item.WrestlersEarring, 250 },
                    { Item.WyvernEarring, 250 },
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
                    { Item.HornQuiver, 2250 },
                    { Item.ScorpionQuiver, 2250 },
                    { Item.ScrollOfMagicFinale, 2000 },
                    { Item.ScrollOfDispel, 1000 },
                    { Item.ScrollOfUtsusemiNi, 1000 },
                    { Item.ScrollOfErase, 1000 },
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
