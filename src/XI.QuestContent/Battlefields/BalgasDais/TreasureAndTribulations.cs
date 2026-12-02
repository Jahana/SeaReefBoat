// Treasure and Tribulations (Balga's Dais, BCNM50, Comet Orb), a line-for-line port of
// scripts/battlefields/Balgas_Dais/treasure_and_tribulations.lua (quest rework C3, B2). A plain Battlefield: index 4,
// 30 minutes for 6, level cap 50, the Comet Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn
// orb refused (ORB_IS_CRACKED), Burning_Circle the exit. The Small, Medium and Large Box are one group by name whose
// death is the file's handleCrateDefeated (HandleCrateDefeated): the battlefield's armoury crate shown with its
// ON_TRIGGER listener, and unlike handleAllMonstersDefeated no insertEntity. The boxes' mob scripts pick which box
// holds the crate. Kept Lua quirk: the crate is not put in the battlefield (no battlefield:insertEntity, which
// handleAllMonstersDefeated makes); and the gil row's amount keeps the file's TODO (it may behave like a treasure
// chest's). The file overrides no framework method.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class TreasureAndTribulations : BattlefieldScript
    {
        public TreasureAndTribulations() : base("TREASURE_AND_TRIBULATIONS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/treasure_and_tribulations";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BalgasDais,
            BattlefieldId = Battlefield.TreasureAndTribulations,
            MaxPlayers = 6,
            LevelCap = 50,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 4,
            EntryNpcs = new[] { Npc.BalgasDais.BCEntrance },
            ExitNpcs = new[] { Npc.BalgasDais.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CometOrb },
                WearMessage = Text.BalgasDais.A_CRACK_HAS_FORMED,
                WornMessage = Text.BalgasDais.ORB_IS_CRACKED,
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Small_Box", "Medium_Box", "Large_Box" },
                    Death = HandleCrateDefeated,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 1734 },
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
                    { Item.AstralRing, 3500 },
                    { Item.PlatinumRing, 250 },
                    { Item.ScrollOfQuake, 250 },
                    { Item.RamSkin, 250 },
                    { Item.Reraiser, 250 },
                    { Item.MythrilIngot, 250 },
                    { Item.LightSpiritPact, 250 },
                    { Item.ScrollOfFreeze, 250 },
                    { Item.ScrollOfRegenIii, 250 },
                    { Item.ScrollOfRaiseIi, 250 },
                    { Item.PetrifiedLog, 250 },
                    { Item.CoralFragment, 250 },
                    { Item.MahoganyLog, 250 },
                    { Item.ChunkOfPlatinumOre, 250 },
                    { Item.ChunkOfGoldOre, 250 },
                    { Item.ChunkOfDarksteelOre, 250 },
                    { Item.ChunkOfMythrilOre, 250 },
                    { Item.GoldIngot, 250 },
                    { Item.DarksteelIngot, 250 },
                    { Item.PlatinumIngot, 250 },
                    { Item.EbonyLog, 250 },
                    { Item.RamHorn, 250 },
                    { Item.DemonHorn, 250 },
                    { Item.ManticoreHide, 250 },
                    { Item.WyvernSkin, 250 },
                    { Item.HandfulOfWyvernScales, 250 },
                },
            },
        };

        // the file's content:handleCrateDefeated(battlefield, mob), the group's death: the battlefield's armoury crate
        // shown, its ON_TRIGGER listener (utils.bind(self.handleOpenArmouryCrate, self)) added
        static void HandleCrateDefeated(IBattlefieldContext q, IBattlefieldMob mob, int deathCount)
        {
            int crateId = q.Battlefield.ArmouryCrate;
            var crate = q.Engine.NpcById(crateId);

            if (crate != null)
            {
                q.Engine.ShowCrate(crate);
                q.Engine.AddCrateListener(crate, q.Self);
            }
        }
    }
}
