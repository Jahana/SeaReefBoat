// Dropping Like Flies (Horlais Peak, BCNM30, Sky Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/dropping_like_flies.lua (quest rework C3, B3). A plain Battlefield: index 10, 30
// minutes for 6, level cap 30, the Sky Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Huntfly and Houndfly (one and eight per arena) are the essential
// mob names; the last death opens the armoury crate with the 10 loot groups below. The file overrides no framework
// method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class DroppingLikeFlies : BattlefieldScript
    {
        public DroppingLikeFlies() : base("DROPPING_LIKE_FLIES") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/dropping_like_flies";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.DroppingLikeFlies,
            MaxPlayers = 6,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 10,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Huntfly", "Houndfly" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 4000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.InsectWing, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 6500 },
                    { Item.EmperorHairpin, 3500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.AshigaruTarge, 2500 },
                    { Item.VarletsTarge, 2500 },
                    { Item.WrestlersAspis, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.MercenaryMantle, 2500 },
                    { Item.SingersMantle, 2500 },
                    { Item.WizardsMantle, 2500 },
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
                    { Item.Sardonyx, 1250 },
                    { Item.AmberStone, 1250 },
                    { Item.LapisLazuli, 1250 },
                    { Item.Tourmaline, 1250 },
                    { Item.ClearTopaz, 1250 },
                    { Item.Amethyst, 1250 },
                    { Item.LightOpal, 1250 },
                    { Item.Onyx, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.JugOfQuadavBugBroth, 5000 },
                    { Item.ScrollOfMagicFinale, 2000 },
                    { Item.ScrollOfDispel, 1000 },
                    { Item.ScrollOfUtsusemiNi, 1000 },
                    { Item.ScrollOfErase, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.MannequinHead, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9000 },
                    { Item.MannequinBody, 500 },
                    { Item.Papillion, 500 },
                },
            },
        };
    }
}
