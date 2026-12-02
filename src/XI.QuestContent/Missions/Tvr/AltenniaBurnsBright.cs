// Altennia Burns Bright (The Voracious Resurgence Mission 7-4, Log ID 14, Mission ID 29), a line-for-line port of
// scripts/missions/tvr/7_4_Altennia_Burns_Bright.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Maat on the Rampage next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class AltenniaBurnsBright : TvrMission
    {
        public AltenniaBurnsBright()
            : base("ALTENNIA_BURNS_BRIGHT", Mission.Tvr.MaatOnTheRampage)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/7_4_Altennia_Burns_Bright";
    }
}
