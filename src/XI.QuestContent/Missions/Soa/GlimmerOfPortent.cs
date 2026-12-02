// Glimmer of Portent (Seekers of Adoulin Mission 3-6-5, Log ID 12, Mission ID 70), a line-for-line port of
// scripts/missions/soa/3_6_5_Glimmer_of_Portent.lua (quest rework C3 S4). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Levil plays a progressEvent 154 (256, 0, 255, 0) once the mission's Timer var has come
// (VanadielUniqueDay() or later; Salvation sets it to tomorrow), else 152 (an event); 154's finish on option 1
// completes the mission (Into the Fire next).
// Kept as the Lua has it: a Timer of 0 has come.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class GlimmerOfPortent : MissionScript
    {
        public GlimmerOfPortent() : base(XI.Quests.MissionLog.SoA, "GLIMMER_OF_PORTENT") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_6_5_Glimmer_of_Portent";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.IntoTheFire,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(154, 256, 0, 255, 0);
                    }
                    else
                    {
                        return QuestReply.Event(152);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 154, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                    }
                });
        }
    }
}
