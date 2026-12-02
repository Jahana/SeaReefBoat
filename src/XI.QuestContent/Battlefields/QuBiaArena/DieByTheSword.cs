// Die by the Sword (Qu'Bia Arena, BCNM30, Sky Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/die_by_the_sword.lua (quest rework C3, B5). A plain Battlefield: index 9, 15 minutes
// for 3, level cap 30, the Sky Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Gladiatorial_Weapon is the essential mob, whose deaths open the armoury
// crate with the 8 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class DieByTheSword : BattlefieldScript
    {
        public DieByTheSword() : base("DIE_BY_THE_SWORD") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/die_by_the_sword";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.DieByTheSword,
            MaxPlayers = 3,
            LevelCap = 30,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 9,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Gladiatorial_Weapon" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.RustyPick, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.RustyPick, 2500 },
                    { Item.RustyGreatsword, 1000 },
                    { Item.CoralFragment, 500 },
                    { Item.GoldIngot, 500 },
                    { Item.PlatinumIngot, 500 },
                },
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
                    { Item.None, 4500 },
                    { Item.ScrollOfMagicFinale, 1500 },
                    { Item.ScrollOfRegen, 1400 },
                    { Item.ScrollOfErase, 700 },
                    { Item.ScrollOfDispel, 700 },
                    { Item.ScrollOfUtsusemiNi, 700 },
                    { Item.HiPotion, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9000 },
                    { Item.MannequinHands, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9000 },
                    { Item.MannequinBody, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9000 },
                    { Item.MannequinHead, 1000 },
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
