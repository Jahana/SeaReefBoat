// The Key (Seekers of Adoulin Mission 3-1-4, Log ID 12, Mission ID 41), a line-for-line port of
// scripts/missions/soa/3_1_4_The_Key.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256. Its one section
// (current): Levil plays 131 once the mission's Timer var has come (VanadielUniqueDay() or later; The Purgation sets it
// to tomorrow), else 138 (an event); 131's finish completes the mission (The Princess's Dilemma next).
// Kept as the Lua has it: 131's finish completes on any option; a Timer of 0 has come.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheKey : MissionScript
    {
        public TheKey() : base(XI.Quests.MissionLog.SoA, "THE_KEY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_1_4_The_Key";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ThePrincesssDilemma,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(131);
                    }
                    else
                    {
                        return QuestReply.Event(138);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 131, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
