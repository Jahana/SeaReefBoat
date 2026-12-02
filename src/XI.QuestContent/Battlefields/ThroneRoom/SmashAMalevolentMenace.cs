// Smash! A Malevolent Menace (Throne Room, A Moogle Kupo d'Etat Mission 14's fight), a line-for-line port of
// scripts/battlefields/Throne_Room/smash_a_malevolent_menace.lua (quest rework C3 A3). !pos -111 -6 0.1 165. A
// BattlefieldMission of 30 minutes for six, trusts allowed, no experience lost, capped at
// xi.settings.main.MAX_LEVEL, entered at _4l1 (index 4) in area 1 only (allowedAreas) and left at _4l2, _4l3 or _4l4,
// marked experimental (the framework doubles its mobs' levels and tells each entrant;
// xi.settings.map.BCNM_ENABLE_EXPERIMENTAL off leaves it out of the menu). The mission is the AMK log's Smash! A
// Malevolent Menace, entered at AMK status 0 with the Mega Bonanza Kupon, which the initiator alone needs and entry
// takes (onlyInitiator, no message). Two groups by id from RIKO_KUPENREICH, stride 10 per area, both in superlink
// group 1: Riko Kupenreich (+0), whose allDeath wins the fight; nine more not spawned (+1 to +9). No hook is
// overridden: the win is BattlefieldMission's (battlefieldWin while the mission is current, the 32001), and its 32001
// finish gives no title and no experience. Kept as the Lua has it: no mission script reads the win (the Lua's "AMK
// does not depend on this fight" TODO), so it moves no mission; the groups list every area though only area 1 may be
// entered.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ThroneRoom
{
    public sealed class SmashAMalevolentMenace : BattlefieldScript
    {
        public SmashAMalevolentMenace() : base("SMASH_A_MALEVOLENT_MENACE") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Throne_Room/smash_a_malevolent_menace";

        // throneRoomID.mob.RIKO_KUPENREICH + offset
        static BattlefieldMobId R(int offset) => new BattlefieldMobId(Mob.ThroneRoom.RIKO_KUPENREICH, offset);

        public override BattlefieldData Data { get; } = new BattlefieldMissionData
        {
            ZoneId = Zone.ThroneRoom,
            BattlefieldId = Battlefield.SmashAMalevolentMenace,
            CanLoseExp = false,
            IsMission = true,
            AllowTrusts = true,
            MaxPlayers = 6,
            LevelCapSetting = "MAX_LEVEL",
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 4,
            AllowedAreas = new[] { 1 },
            EntryNpcs = new[] { Npc.ThroneRoom._4l1 },
            ExitNpcs = new[] { Npc.ThroneRoom._4l2, Npc.ThroneRoom._4l3, Npc.ThroneRoom._4l4 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.MegaBonanzaKupon },
                OnlyInitiator = true,
            },

            // TODO: Currently AMK does not depend on this fight in mission scripts.  Verify
            // that this mission status is updated/correct once doing so.
            MissionArea = XI.Quests.MissionLog.AMK,
            Mission = XI.QuestContent.Mission.Amk.SmashAMalevolentMenace,
            MissionStatusArea = XI.Quests.MissionLog.AMK,
            RequiredMissionStatus = 0,

            Experimental = true,

            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { R(0) },
                        new[] { R(10) },
                        new[] { R(20) },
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
                        new[] { R(1), R(2), R(3), R(4), R(5), R(6), R(7), R(8), R(9) },
                        new[] { R(11), R(12), R(13), R(14), R(15), R(16), R(17), R(18), R(19) },
                        new[] { R(21), R(22), R(23), R(24), R(25), R(26), R(27), R(28), R(29) },
                    },

                    SuperlinkGroup = 1,
                    Spawned = false,
                },
            },
        };
    }
}
