// A Land After Time (Rhapsodies of Vana'diel Mission 1-11, Log ID 13, Mission ID 26), a line-for-line port of
// scripts/missions/rov/1_11_A_Land_After_Time.lua (quest rework C3, R1). Shattered Telepoint (Konschtat)
// !pos 135 19 220 108; (La Theine) !pos 334 19 -60 102; (Tahrongi) !pos 179 35 255 117. Its one section (current): the
// Shattered Telepoint of Konschtat Highlands, La Theine Plateau and Tahrongi Canyon, while the hasSeenEvent var is 0,
// sets the char var Mission[13][30]wasBlocked 1 (What Lies Beyond's var) when the char's rank in its own nation is
// under 6, and plays 4, 15 and 42 at priority 1005 with (the zone id, 0, 0, 0, 0, 0, rank 6 or more as 1 or 0,
// isLionGhost: Zilart's The Celestial Nexus completed as 1 or 0); with hasSeenEvent set it completes the mission and
// answers noAction. Each event's finish completes the mission (the Cipher of Lion's alter ego II, Rhapsody in Umber,
// Fate's Call next), and when that fails (no room for the cipher) sets hasSeenEvent 1. Kept as the Lua has it: the
// three telepoints' code is one copy each in the Lua (TelepointTrigger and TelepointFinish here, one call per zone);
// the noAction arm answers whether or not the completion succeeds.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class ALandAfterTime : MissionScript
    {
        public ALandAfterTime() : base(XI.Quests.MissionLog.RoV, "A_LAND_AFTER_TIME") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_11_A_Land_After_Time";

        // a Shattered Telepoint's onTrigger, with its zone's csid
        static QuestReply TelepointTrigger(IQuestContext q, int csid)
        {
            if (q.Mission.Var("hasSeenEvent") == 0)
            {
                int rank6 = (q.Player.Rank(q.Player.Nation) >= 6) ? 1 : 0;
                int isLionGhost =
                    q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 1 : 0;

                // We will need to access this for an event in M1-13, store here, as this event displays the blocking
                // message.
                if (rank6 == 0)
                {
                    q.Player.SetCharVar("Mission[13][30]wasBlocked", 1);
                }

                return QuestReply.Event(csid, q.Zone, 0, 0, 0, 0, 0, rank6, isLionGhost).SetPriority(1005);
            }
            else
            {
                // Note: mission:complete() calls npcUtil.completeMission() and checks giving item
                // reward first.  We can spam this until the player can successfully receive everything.
                q.Mission.Complete();
                return QuestReply.NoAction();
            }
        }

        // a Shattered Telepoint event's onEventFinish
        static void TelepointFinish(IQuestContext q)
        {
            if (!q.Mission.Complete())
            {
                q.Mission.SetVar("hasSeenEvent", 1);
            }
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Item = Item.CipherOfLionsAlterEgoIi,
                KeyItem = KeyItem.RhapsodyInUmber,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.FatesCall,
            });

            b.State(current: true)
                .Npc(Zone.KonschtatHighlands, Npc.KonschtatHighlands.ShatteredTelepoint)
                .OnTrigger(q => TelepointTrigger(q, 4))
                .OnEventFinish(Zone.KonschtatHighlands, 4, TelepointFinish)
                .Npc(Zone.LaTheinePlateau, Npc.LaTheinePlateau.ShatteredTelepoint)
                .OnTrigger(q => TelepointTrigger(q, 15))
                .OnEventFinish(Zone.LaTheinePlateau, 15, TelepointFinish)
                .Npc(Zone.TahrongiCanyon, Npc.TahrongiCanyon.ShatteredTelepoint)
                .OnTrigger(q => TelepointTrigger(q, 42))
                .OnEventFinish(Zone.TahrongiCanyon, 42, TelepointFinish);
        }
    }
}
