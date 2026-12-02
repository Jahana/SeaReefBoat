// Of Knights and Orcs (The Voracious Resurgence Mission 3-5, Log ID 14, Mission ID 13), a line-for-line port of
// scripts/missions/tvr/3_5_Of_Knights_and_Orcs.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Best Served Cold next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class OfKnightsAndOrcs : TvrMission
    {
        public OfKnightsAndOrcs()
            : base("OF_KNIGHTS_AND_ORCS", Mission.Tvr.BestServedCold)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/3_5_Of_Knights_and_Orcs";
    }
}
