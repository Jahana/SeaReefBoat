// Creeping Doom (Balga's Dais, BCNM30, Sky Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/creeping_doom.lua (quest rework C3, B2). A plain Battlefield: index 8, 15 minutes
// for 3, level cap 30, the Sky Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Bitoso is the essential mobs, whose deaths open the armoury crate with the
// 5 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class CreepingDoom : BattlefieldScript
    {
        public CreepingDoom() : base("CREEPING_DOOM") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/creeping_doom";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.CreepingDoom,
            MaxPlayers = 3,
            LevelCap = 30,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 8,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Bitoso" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.SpoolOfSilkThread, 10000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.SpoolOfSilkThread, 5000 },
                }),
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.AshigaruEarring, 500 },
                    { Item.BeatersEarring, 500 },
                    { Item.EsquiresEarring, 500 },
                    { Item.GeninEarring, 500 },
                    { Item.HealersEarring, 500 },
                    { Item.KillerEarring, 500 },
                    { Item.MagiciansEarring, 500 },
                    { Item.MercenarysEarring, 500 },
                    { Item.PilferersEarring, 500 },
                    { Item.SingersEarring, 500 },
                    { Item.TrimmersEarring, 500 },
                    { Item.WarlocksEarring, 500 },
                    { Item.WrestlersEarring, 500 },
                    { Item.WizardsEarring, 500 },
                    { Item.WyvernEarring, 500 },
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
                    { Item.SheetOfBastParchment, 4500 },
                    { Item.ScrollOfMagicFinale, 2000 },
                    { Item.ScrollOfErase, 1000 },
                    { Item.ScrollOfDispel, 1000 },
                    { Item.ScrollOfUtsusemiNi, 1000 },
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
