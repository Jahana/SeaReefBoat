// Cornelia's Call to Action (The Voracious Resurgence Mission 4-2, Log ID 14, Mission ID 15), a line-for-line port of
// scripts/missions/tvr/4_2_Cornelias_Call_to_Action.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward Naja the Ambitious next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class CorneliasCallToAction : TvrMission
    {
        public CorneliasCallToAction()
            : base("CORNELIAS_CALL_TO_ACTION", Mission.Tvr.NajaTheAmbitious)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/4_2_Cornelias_Call_to_Action";
    }
}
