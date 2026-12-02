// Spirits Awoken (Rhapsodies of Vana'diel Mission 2-1, Log ID 13, Mission ID 44), a line-for-line port of
// scripts/missions/rov/2_01_Spirits_Awoken.lua (quest rework C3, R2). Its one section (current): Lower Delkfutt's
// Tower's zone-in from Qufim Island plays 51; 51's update on option 1 answers (0, completedVessel, 0, 0, 0, 0), with
// completedVessel 1 from CoP The Road Forks (325) on, else 0; 51's finish completes the mission (Crashing Waves next).
// Kept as the Lua has it: the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class SpiritsAwoken : MissionScript
    {
        public SpiritsAwoken() : base(XI.Quests.MissionLog.RoV, "SPIRITS_AWOKEN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_01_Spirits_Awoken";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.CrashingWaves,
            });

            b.State(current: true)
                .OnZoneIn(Zone.LowerDelkfuttsTower, q =>
                {
                    if (q.Player.PreviousZone == Zone.QufimIsland)
                    {
                        return QuestReply.Event(51);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.LowerDelkfuttsTower, 51, q =>
                {
                    if (q.Option == 1)
                    {
                        // Note: The below variable has a value of 2 in caps where the player is on "The Road Forks";
                        // however, the same version of the event is played.  This is the blocking event for progress
                        // in the next mission, but will complete successfully here.
                        int completedVessel =
                            q.Player.CurrentMission(MissionLog.Cop) >= Mission.Cop.TheRoadForks ? 1 : 0;

                        q.Player.UpdateEvent(0, completedVessel, 0, 0, 0, 0);
                    }
                })
                .OnEventFinish(Zone.LowerDelkfuttsTower, 51, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
