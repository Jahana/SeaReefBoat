// Tateeya's Worries (The Voracious Resurgence Mission 5-3, Log ID 14, Mission ID 20), a line-for-line port of
// scripts/missions/tvr/5_3_Tateeyas_Worries.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward The Seagull Phratrie next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TateeyasWorries : TvrMission
    {
        public TateeyasWorries()
            : base("TATEEYAS_WORRIES", Mission.Tvr.TheSeagullPhratrie)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/5_3_Tateeyas_Worries";
    }
}
