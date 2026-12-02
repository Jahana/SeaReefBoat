// Hostile Herbivores (Horlais Peak, BCNM50, Comet Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/hostile_herbivores.lua (quest rework C3, B3). A plain Battlefield: index 4, 30
// minutes for 6, level cap 50, the Comet Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Fighting_Sheep (three per arena) is the essential mob name; the
// last one's death opens the armoury crate with the 4 loot groups below. The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class HostileHerbivores : BattlefieldScript
    {
        public HostileHerbivores() : base("HOSTILE_HERBIVORES") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/hostile_herbivores";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.HostileHerbivores,
            MaxPlayers = 6,
            LevelCap = 50,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 4,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CometOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Fighting_Sheep" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.OceanBelt, 1000 },
                    { Item.JungleBelt, 1000 },
                    { Item.SteppeBelt, 1000 },
                    { Item.DesertBelt, 1000 },
                    { Item.ForestBelt, 1000 },
                    { Item.OceanStone, 1000 },
                    { Item.JungleStone, 1000 },
                    { Item.SteppeStone, 1000 },
                    { Item.DesertStone, 1000 },
                    { Item.ForestStone, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.GuardiansRing, 625 },
                    { Item.KampferRing, 625 },
                    { Item.ConjurersRing, 625 },
                    { Item.ShinobiRing, 625 },
                    { Item.SlayersRing, 625 },
                    { Item.SorcerersRing, 625 },
                    { Item.SoldiersRing, 625 },
                    { Item.TamersRing, 625 },
                    { Item.TrackersRing, 625 },
                    { Item.DrakeRing, 625 },
                    { Item.FencersRing, 625 },
                    { Item.MinstrelsRing, 625 },
                    { Item.MedicineRing, 625 },
                    { Item.RoguesRing, 625 },
                    { Item.RoninRing, 625 },
                    { Item.PlatinumRing, 625 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.Reraiser, 2500 },
                    { Item.VileElixir, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfQuake, 500 },
                    { Item.ScrollOfFreeze, 500 },
                    { Item.ScrollOfRaiseIi, 500 },
                    { Item.ScrollOfRegenIii, 500 },
                    { Item.LightSpiritPact, 500 },
                    { Item.MahoganyLog, 500 },
                    { Item.EbonyLog, 500 },
                    { Item.PetrifiedLog, 500 },
                    { Item.PieceOfWisteriaLumber, 500 },
                    { Item.MythrilIngot, 500 },
                    { Item.GoldIngot, 500 },
                    { Item.DarksteelIngot, 500 },
                    { Item.PlatinumIngot, 500 },
                    { Item.RamSkin, 500 },
                    { Item.ManticoreHide, 500 },
                    { Item.WyvernSkin, 500 },
                    { Item.RamHorn, 500 },
                    { Item.DemonHorn, 500 },
                    { Item.CoralFragment, 500 },
                    { Item.HandfulOfWyvernScales, 500 },
                },
            },
        };
    }
}
