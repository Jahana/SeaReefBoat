// Kupipi's Dilemma (The Voracious Resurgence Mission 2-1, Log ID 14, Mission ID 4), a line-for-line port of
// scripts/missions/tvr/2_1_Kupipis_Dilemma.lua (quest rework C3 V1): one section, the mission current, with no handler;
// the reward The Cardian's Duty next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class KupipisDilemma : TvrMission
    {
        public KupipisDilemma()
            : base("KUPIPIS_DILEMMA", Mission.Tvr.TheCardiansDuty)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/2_1_Kupipis_Dilemma";
    }
}
