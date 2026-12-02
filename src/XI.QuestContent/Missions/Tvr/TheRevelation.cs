// The Revelation (The Voracious Resurgence Mission 5-2, Log ID 14, Mission ID 19), a line-for-line port of
// scripts/missions/tvr/5_2_The_Revelation.lua (quest rework C3 V2): one section, the mission current, with no handler;
// the reward Tateeya's Worries next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheRevelation : TvrMission
    {
        public TheRevelation()
            : base("THE_REVELATION", Mission.Tvr.TateeyasWorries)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/5_2_The_Revelation";
    }
}
