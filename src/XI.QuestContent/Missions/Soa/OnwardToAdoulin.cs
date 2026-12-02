// Onward to Adoulin (Seekers of Adoulin Mission 1-3, Log ID 12, Mission ID 3), a line-for-line port of
// scripts/missions/soa/1_3_Onward_to_Adoulin.lua (quest rework C3 S1). Waypoint !pos -34.922 0.000 -30.966 245.
// Section 1 (current, status 0): Lower Jeuno's Waypoint plays 10120 (a progressEvent, over the Waypoint's own
// script), whose finish on option 1 sets status 1 and sends the char to Ceizak Battlegrounds (setPos). Section 2
// (current, status 1): the Ceizak Battlegrounds zone-in plays 3, whose finish completes the mission (Heartwings and
// the Kindhearted next).
// Kept as the Lua has it: 10120's finish on another option does nothing; the zone-in plays 3 however the char came to
// Ceizak at status 1.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class OnwardToAdoulin : MissionScript
    {
        public OnwardToAdoulin() : base(XI.Quests.MissionLog.SoA, "ONWARD_TO_ADOULIN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_3_Onward_to_Adoulin";

        // mission.areaId
        const int AreaId = MissionLog.Soa;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.HeartwingsAndTheKindhearted,
            });

            // 0: Inspect Waypoint
            b.State(current: true, status: 0)
                .Npc(Zone.LowerJeuno, Npc.LowerJeuno.Waypoint).OnTrigger(q => QuestReply.ProgressEvent(10120))
                .OnEventFinish(Zone.LowerJeuno, 10120, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetMissionStatus(AreaId, 1);
                        q.Player.SetPos(169.638, 0.491, -27.128, 207, Zone.CeizakBattlegrounds);
                    }
                });

            // 1: Arrive in Ceizak Battlegrounds
            b.State(current: true, status: 1)
                .OnZoneIn(Zone.CeizakBattlegrounds, q => QuestReply.Event(3))
                .OnEventFinish(Zone.CeizakBattlegrounds, 3, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
