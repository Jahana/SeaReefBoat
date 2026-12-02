// The Wyrmking Descends (Riverne Site #B01), a line-for-line port of
// scripts/battlefields/Riverne_Site_B01/wyrmking_descends.lua (quest rework C3, B8). A plain Battlefield: index 1, 60
// minutes for 18, capped at xi.settings.main.MAX_LEVEL, the fixed area 1, entered at Unstable_Displacement with the
// item MONARCHS_ORB traded (requiredItems), SD_BCNM_Exit the exit. entryRequirement wants the Jeuno quest Storms of
// Fate completed; battlefieldEntry heals the char (the file's local healCharacter: Shared/HealCharacter.cs). Eleven
// groups by name: Bahamut_bv2 (superlinkGroup 1), whose death wins (handleAllMonstersDefeated; no armoury crate, no
// loot), then Ouryu_bv2, Tiamat_bv2, Jormungand_bv2, Vrtra_bv2 (superlinkGroup 1), Ziryu, Water_Elemental,
// Earth_Elemental (superlink false) and Pey, Iruci, Airi (superlinkGroup 1), all spawned false.
using XI.Quests.Authoring;
using XI.QuestContent.Battlefields.Shared;

namespace XI.QuestContent.Battlefields.RiverneSiteB01
{
    public sealed class WyrmkingDescends : BattlefieldScript
    {
        public WyrmkingDescends() : base("WYRMKING_DESCENDS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Riverne_Site_B01/wyrmking_descends";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.RiverneSiteB01,
            BattlefieldId = Battlefield.WyrmkingDescends,
            MaxPlayers = 18,
            LevelCapSetting = "MAX_LEVEL",
            // utils.minutes(60)
            TimeLimit = 60 * 60,
            Index = 1,
            Area = 1,
            EntryNpcs = new[] { Npc.RiverneSiteB01.UnstableDisplacement },
            ExitNpcs = new[] { Npc.RiverneSiteB01.SDBCNMExit },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MonarchsOrb },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Bahamut_bv2" },
                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Ouryu_bv2" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Tiamat_bv2" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Jormungand_bv2" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Vrtra_bv2" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Ziryu" },
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Water_Elemental" },
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Earth_Elemental" },
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Pey" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Iruci" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Airi" },
                    SuperlinkGroup = 1,
                    Spawned = false,
                },
            },
        };

        public override bool EntryRequirement(IBattlefieldContext q, bool isRegistrant)
        {
            return q.Player.HasCompletedQuest(XI.Quests.QuestLog.Jeuno, "STORMS_OF_FATE");
        }

        // Players are healed when entering the battlefield (the file's local healCharacter, Shared/HealCharacter.cs)
        public override void BattlefieldEntry(IBattlefieldContext q)
        {
            HealCharacter.Heal(q.Player);
        }
    }
}
