// Impurity (Rhapsodies of Vana'diel Mission 1-15, Log ID 13, Mission ID 34), a line-for-line port of
// scripts/missions/rov/1_15_Impurity.lua (quest rework C3, R1). qm11 !pos -409.553 17.356 -380.626 123. Its one section
// (current): Yuhtunga Jungle's qm11 plays the progress event 212, whose finish completes the mission (The Lost Avatar
// next). Kept as the Lua has it: the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class Impurity : MissionScript
    {
        public Impurity() : base(XI.Quests.MissionLog.RoV, "IMPURITY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_15_Impurity";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.TheLostAvatar,
            });

            b.State(current: true)
                .Npc(Zone.YuhtungaJungle, Npc.YuhtungaJungle.qm11).OnTrigger(QuestReply.ProgressEvent(212))
                .OnEventFinish(Zone.YuhtungaJungle, 212, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
