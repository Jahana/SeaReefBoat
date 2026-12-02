// The Seagull Phratrie (The Voracious Resurgence Mission 5-4, Log ID 14, Mission ID 21), a line-for-line port of
// scripts/missions/tvr/5_4_The_Seagull_Phratrie.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward The Sea Sage next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheSeagullPhratrie : TvrMission
    {
        public TheSeagullPhratrie()
            : base("THE_SEAGULL_PHRATRIE", Mission.Tvr.TheSeaSage)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/5_4_The_Seagull_Phratrie";
    }
}
