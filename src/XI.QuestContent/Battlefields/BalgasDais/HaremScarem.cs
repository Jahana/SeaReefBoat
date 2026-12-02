// Harem Scarem (Balga's Dais, BCNM30, Sky Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/harem_scarem.lua (quest rework C3, B2). A plain Battlefield: index 10, 30 minutes
// for 6, level cap 30, the Sky Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Nenaunir, Nenaunirs_Wife are the essential mobs, whose deaths open the
// armoury crate with the 9 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class HaremScarem : BattlefieldScript
    {
        public HaremScarem() : base("HAREM_SCAREM") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/harem_scarem";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.HaremScarem,
            MaxPlayers = 6,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 10,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Nenaunir", "Nenaunirs_Wife" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 4000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.SliceOfDhalmelMeat, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.BeatersMantle, 2500 },
                    { Item.EsquiresMantle, 2500 },
                    { Item.HealersMantle, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.WizardsShield, 2500 },
                    { Item.TrimmersAspis, 2500 },
                    { Item.WyvernTarge, 2500 },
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
                    { Item.ScrollOfErase, 714 },
                    { Item.ScrollOfDispel, 713 },
                    { Item.ScrollOfMagicFinale, 1430 },
                    { Item.ScrollOfUtsusemiNi, 713 },
                    { Item.ScrollOfRegen, 1430 },
                },
                new BattlefieldLootGroup
                {
                    { Item.SquareOfVelvetCloth, 3333 },
                    { Item.SquareOfLinenCloth, 3333 },
                    { Item.SquareOfWoolCloth, 3334 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MannequinHands, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9500 },
                    { Item.MannequinHead, 500 },
                },
            },
        };
    }
}
