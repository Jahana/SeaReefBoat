// Run, Excenmille, Run! (The Voracious Resurgence Mission 3-4, Log ID 14, Mission ID 12), a line-for-line port of
// scripts/missions/tvr/3_4_Run_Excenmille_Run.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Of Knights and Orcs next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class RunExcenmilleRun : TvrMission
    {
        public RunExcenmilleRun()
            : base("RUN_EXCENMILLE_RUN", Mission.Tvr.OfKnightsAndOrcs)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/3_4_Run_Excenmille_Run";
    }
}
