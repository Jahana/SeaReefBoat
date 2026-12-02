// Your Decision (The Voracious Resurgence Mission 11-3, Log ID 14, Mission ID 45), a line-for-line port of
// scripts/missions/tvr/11_3_Your_Decision.lua (quest rework C3 V4): one section, the mission current, with no handler;
// the reward Epilogue Quests next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class YourDecision : TvrMission
    {
        public YourDecision()
            : base("YOUR_DECISION", Mission.Tvr.Epilogue)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/11_3_Your_Decision";
    }
}
