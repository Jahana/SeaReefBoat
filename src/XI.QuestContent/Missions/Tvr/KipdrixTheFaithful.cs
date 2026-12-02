// Kipdrix the Faithful (The Voracious Resurgence Mission 10-4, Log ID 14, Mission ID 40), a line-for-line port of
// scripts/missions/tvr/10_4_Kipdrix_the_Faithful.lua (quest rework C3 V4): one section, the mission current, with no
// handler; the reward Duke Alloces's Decision next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class KipdrixTheFaithful : TvrMission
    {
        public KipdrixTheFaithful()
            : base("KIPDRIX_THE_FAITHFUL", Mission.Tvr.DukeAllocessDecision)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/10_4_Kipdrix_the_Faithful";
    }
}
