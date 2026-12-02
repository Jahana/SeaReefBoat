// Leafallia (Seekers of Adoulin Mission 4-3-6, Log ID 12, Mission ID 89), a line-for-line port of
// scripts/missions/soa/4_3_6_Leafallia.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Aged Stump !pos
// -27.233 -2 33.508 281. Its one section (current): Western Adoulin's Levil plays a progressEvent 166; Leafallia's Aged
// Stump plays a progressEvent 4 (281, 2955693, 1756, 0, 58029558, 583532, 4095, 131184), whose finish completes the
// mission (Rosulatia's Promise next).
// Kept as the Lua has it: 4's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Leafallia : MissionScript
    {
        public Leafallia() : base(XI.Quests.MissionLog.SoA, "LEAFALLIA") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_6_Leafallia";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.RosulatiasPromise,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(166))
                .Npc(Zone.Leafallia, Npc.Leafallia.AgedStump)
                .OnTrigger(QuestReply.ProgressEvent(4, 281, 2955693, 1756, 0, 58029558, 583532, 4095, 131184))
                .OnEventFinish(Zone.Leafallia, 4, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
