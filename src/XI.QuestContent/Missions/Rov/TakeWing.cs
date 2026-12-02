// Take Wing (Rhapsodies of Vana'diel Mission 2-11, Log ID 13, Mission ID 66; the Lua header says 2-7), a line-for-line
// port of scripts/missions/rov/2_11_Take_Wing.lua (quest rework C3, R2). Its one section (current): Aht Urhgan
// Whitegate's trigger area 5 plays the progress event 168 with option 0 hasCompletedPath (CoP The Warriors Path
// completed: 1, else 0) and text table 0; 168's finish completes the mission (Prime Number next). Kept as the Lua has
// it: the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class TakeWing : MissionScript
    {
        public TakeWing() : base(XI.Quests.MissionLog.RoV, "TAKE_WING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_11_Take_Wing";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.PrimeNumber,
            });

            b.State(current: true)
                .OnTriggerAreaEnter(Zone.AhtUrhganWhitegate, 5, q =>
                {
                    int hasCompletedPath =
                        q.Player.HasCompletedMission(MissionLog.Cop, Mission.Cop.TheWarriorsPath) ? 1 : 0;

                    return QuestReply.ProgressEvent(168).Option(0, hasCompletedPath).TextTable(0);
                })
                .OnEventFinish(Zone.AhtUrhganWhitegate, 168, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
