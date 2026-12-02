// Magh Bihu on the Prowl (The Voracious Resurgence Mission 10-2, Log ID 14, Mission ID 38), a line-for-line port of
// scripts/missions/tvr/10_2_Magh_Bihu_on_the_Prowl.lua (quest rework C3 V4): one section, the mission current, with no
// handler; the reward 101 Dazbogs next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class MaghBihuOnTheProwl : TvrMission
    {
        public MaghBihuOnTheProwl()
            : base("MAGH_BIHU_ON_THE_PROWL", Mission.Tvr.Dazbogs101)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/10_2_Magh_Bihu_on_the_Prowl";
    }
}
