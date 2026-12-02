// Raubahn the Blue (The Voracious Resurgence Mission 4-4, Log ID 14, Mission ID 17), a line-for-line port of
// scripts/missions/tvr/4_4_Raubahn_the_Blue.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward Ghatsad's Quandary next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class RaubahnTheBlue : TvrMission
    {
        public RaubahnTheBlue()
            : base("RAUBAHN_THE_BLUE", Mission.Tvr.GhatsadsQuandary)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/4_4_Raubahn_the_Blue";
    }
}
