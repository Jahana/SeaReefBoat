// Roar! A Cat Burglar Bares Her Fangs (Chamber of Oracles, A Moogle Kupo d'Etat Mission 10's fight), a line-for-line
// port of scripts/battlefields/Chamber_of_Oracles/cat_burglar_bares_fangs.lua (quest rework C3 A2). !pos -221 -24 19
// 206. A BattlefieldMission of 30 minutes for six, trusts allowed, no experience lost, capped at
// xi.settings.main.MAX_LEVEL, entered at SC_Entrance (index 8) in area 1 only (allowedAreas) and left at
// Shimmering_Circle, marked experimental (the framework doubles its mobs' levels and tells each entrant;
// xi.settings.map.BCNM_ENABLE_EXPERIMENTAL off leaves it out of the menu). The mission is the AMK log's Roar! A Cat
// Burglar Bares Her Fangs, entered at AMK status 0 with the Navaratna Talisman, which the initiator alone needs and
// entry takes (onlyInitiator, no message). Three groups by id from NANAA_MIHGO, stride 6 per area, all in superlink
// group 1: Nanaa Mihgo (+0), whose allDeath wins the fight; three spawned helpers (+3 to +5); two more not spawned
// (+1, +2). No hook is overridden: the win is BattlefieldMission's (battlefieldWin while the mission is current, the
// 32001), and its 32001 finish gives no title and no experience. Kept as the Lua has it: no mission script reads the
// win (the Lua's "AMK does not depend on this fight" TODO), so it moves no mission; the groups list every area though
// only area 1 may be entered.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ChamberOfOracles
{
    public sealed class CatBurglarBaresFangs : BattlefieldScript
    {
        public CatBurglarBaresFangs() : base("CAT_BURGLAR_BARES_FANGS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Chamber_of_Oracles/cat_burglar_bares_fangs";

        // chamberOfOraclesID.mob.NANAA_MIHGO + offset
        static BattlefieldMobId N(int offset) => new BattlefieldMobId(Mob.ChamberOfOracles.NANAA_MIHGO, offset);

        public override BattlefieldData Data { get; } = new BattlefieldMissionData
        {
            ZoneId = Zone.ChamberOfOracles,
            BattlefieldId = Battlefield.CatBurglarBaresFangs,
            CanLoseExp = false,
            IsMission = true,
            AllowTrusts = true,
            MaxPlayers = 6,
            LevelCapSetting = "MAX_LEVEL",
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 8,
            AllowedAreas = new[] { 1 },
            EntryNpcs = new[] { Npc.ChamberOfOracles.SCEntrance },
            ExitNpcs = new[] { Npc.ChamberOfOracles.ShimmeringCircle },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.NavaratnaTalisman },
                OnlyInitiator = true,
            },

            // TODO: Currently AMK does not depend on this fight in mission scripts.  Verify
            // that this mission status is updated/correct once doing so.
            MissionArea = XI.Quests.MissionLog.AMK,
            Mission = XI.QuestContent.Mission.Amk.RoarACatBurglarBaresHerFangs,
            MissionStatusArea = XI.Quests.MissionLog.AMK,
            RequiredMissionStatus = 0,

            Experimental = true,

            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { N(0) },
                        new[] { N(6) },
                        new[] { N(12) },
                    },

                    SuperlinkGroup = 1,
                    AllDeath = (q, mob) =>
                    {
                        q.Battlefield.SetStatus(BattlefieldConst.StatusWon);
                    },
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { N(3), N(4), N(5) },
                        new[] { N(9), N(10), N(11) },
                        new[] { N(15), N(16), N(17) },
                    },

                    SuperlinkGroup = 1,
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { N(1), N(2) },
                        new[] { N(7), N(8) },
                        new[] { N(13), N(14) },
                    },

                    Spawned = false,
                    SuperlinkGroup = 1,
                },
            },
        };
    }
}
