// The Watergarden Coliseum (Seekers of Adoulin Mission 2-4-1, Log ID 12, Mission ID 19), a line-for-line port of
// scripts/missions/soa/2_4_1_The_Watergarden_Coliseum.lua (quest rework C3 S2). Yeggha Dolashi !pos 260 -5.768 60
// 258. Its one section (current, status 0): Yeggha Dolashi plays 0, whose finish completes the mission (Friction and
// Fissures next) and, when the completion answers true, sets Friction and Fissures' Timer var to tomorrow
// (VanadielUniqueDay() + 1).
// Kept as the Lua has it: 0's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheWatergardenColiseum : MissionScript
    {
        public TheWatergardenColiseum() : base(XI.Quests.MissionLog.SoA, "THE_WATERGARDEN_COLISEUM") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_4_1_The_Watergarden_Coliseum";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.FrictionAndFissures,
            });

            b.State(current: true, status: 0)
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.YegghaDolashi).OnTrigger(q => QuestReply.ProgressEvent(0))
                .OnEventFinish(Zone.RalaWaterways, 0, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.FrictionAndFissures, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                    }
                });
        }
    }
}
