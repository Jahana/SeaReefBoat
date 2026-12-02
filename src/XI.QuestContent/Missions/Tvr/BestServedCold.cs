// Best Served Cold (The Voracious Resurgence Mission 4-1, Log ID 14, Mission ID 14), a line-for-line port of
// scripts/missions/tvr/4_1_Best_Served_Cold.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward Cornelia's Call to Action next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class BestServedCold : TvrMission
    {
        public BestServedCold()
            : base("BEST_SERVED_COLD", Mission.Tvr.CorneliasCallToAction)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/4_1_Best_Served_Cold";
    }
}
