// Friction and Fissures (Seekers of Adoulin Mission 2-5-0, Log ID 12, Mission ID 20), a line-for-line port of
// scripts/missions/soa/2_5_0_Friction_and_Fissures.lua (quest rework C3 S2). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current): Levil plays 123 once the mission's Timer var has come (VanadielUniqueDay() or later; The
// Watergarden Coliseum sets it to tomorrow), else 127 (an event); 123's finish completes the mission (The Celennia
// Memorial Library next).
// Kept as the Lua has it: 123's finish completes on any option; a Timer of 0 has come.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class FrictionAndFissures : MissionScript
    {
        public FrictionAndFissures() : base(XI.Quests.MissionLog.SoA, "FRICTION_AND_FISSURES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_5_0_Friction_and_Fissures";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheCelenniaMemorialLibrary,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(123);
                    }
                    else
                    {
                        return QuestReply.Event(127);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 123, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
