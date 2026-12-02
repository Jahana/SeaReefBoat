// Duke Alloces's Decision (The Voracious Resurgence Mission 10-5, Log ID 14, Mission ID 41), a line-for-line port of
// scripts/missions/tvr/10_5_Duke_Allocess_Decision.lua (quest rework C3 V4): one section, the mission current, with no
// handler; the reward Odin's Eye next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class DukeAllocessDecision : TvrMission
    {
        public DukeAllocessDecision()
            : base("DUKE_ALLOCESS_DECISION", Mission.Tvr.OdinsEye)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/10_5_Duke_Allocess_Decision";
    }
}
