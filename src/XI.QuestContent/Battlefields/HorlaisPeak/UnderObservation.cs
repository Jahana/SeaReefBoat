// Under Observation (Horlais Peak, BCNM40, Star Orb), a line-for-line port of
// scripts/battlefields/Horlais_Peak/under_observation.lua (quest rework C3, B3). A plain Battlefield: index 12, 15
// minutes for 3, level cap 40, the Star Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Sobbing_Eyes and Compound_Eyes (one and two per arena) are the
// essential mob names; the last death opens the armoury crate with the 8 loot groups below. The file overrides no
// framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class UnderObservation : BattlefieldScript
    {
        public UnderObservation() : base("UNDER_OBSERVATION") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/under_observation";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.HorlaisPeak,
            BattlefieldId = Battlefield.UnderObservation,
            MaxPlayers = 3,
            LevelCap = 40,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 12,
            EntryNpcs = new[] { Npc.HorlaisPeak.BCEntrance },
            ExitNpcs = new[] { Npc.HorlaisPeak.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.StarOrb },
                WearMessage = Text.HorlaisPeak.A_CRACK_HAS_FORMED,
                WornMessage = Text.HorlaisPeak.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Sobbing_Eyes", "Compound_Eyes" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 9000 },
                    { Item.PeacockCharm, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BehourdLance, 1000 },
                    { Item.Mutilator, 1000 },
                    { Item.Raifu, 1000 },
                    { Item.TourneyPatas, 1000 },
                    { Item.TiltBelt, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.VileElixir, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BuzzardTuck, 1000 },
                    { Item.DeSaintresAxe, 1000 },
                    { Item.GrudgeSword, 1000 },
                    { Item.HimmelStock, 1000 },
                    { Item.MantraBelt, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.Reraiser, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfIceSpikes, 3000 },
                    { Item.ScrollOfRefresh, 2000 },
                    { Item.ScrollOfUtsusemiNi, 2000 },
                    { Item.GoldBeastcoin, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.FireSpiritPact, 2000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 2000 },
                    { Item.ScrollOfPhalanx, 2000 },
                    { Item.BlackPearl, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.HecteyesEye, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.VialOfMercury, 10000 },
                },
            },
        };
    }
}
