// Curilla Unleashed (The Voracious Resurgence Mission 3-3, Log ID 14, Mission ID 11), a line-for-line port of
// scripts/missions/tvr/3_3_Curilla_Unleashed.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Run, Excenmille, Run! next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class CurillaUnleashed : TvrMission
    {
        public CurillaUnleashed()
            : base("CURILLA_UNLEASHED", Mission.Tvr.RunExcenmilleRun)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/3_3_Curilla_Unleashed";
    }
}
