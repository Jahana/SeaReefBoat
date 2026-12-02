// The Ties that Bind (Rhapsodies of Vana'diel Mission 1-14, Log ID 13, Mission ID 32), a line-for-line port of
// scripts/missions/rov/1_14_The_Ties_that_Bind.lua (quest rework C3, R1). qm7 !pos 110.909 -0.095 -6.851 176. Its one
// section (current): Sea Serpent Grotto's qm7 plays the progress event 34, whose finish completes the mission (Impurity
// next). Kept as the Lua has it: the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class TheTiesThatBind : MissionScript
    {
        public TheTiesThatBind() : base(XI.Quests.MissionLog.RoV, "THE_TIES_THAT_BIND") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_14_The_Ties_that_Bind";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.Impurity,
            });

            b.State(current: true)
                .Npc(Zone.SeaSerpentGrotto, Npc.SeaSerpentGrotto.qm7).OnTrigger(QuestReply.ProgressEvent(34))
                .OnEventFinish(Zone.SeaSerpentGrotto, 34, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
