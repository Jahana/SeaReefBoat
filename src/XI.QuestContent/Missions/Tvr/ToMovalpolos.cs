// To Movalpolos! (The Voracious Resurgence Mission 10-1, Log ID 14, Mission ID 37), a line-for-line port of
// scripts/missions/tvr/10_1_To_Movalpolos.lua (quest rework C3 V4): one section, the mission current, with no handler;
// the reward Magh Bihu on the Prowl next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class ToMovalpolos : TvrMission
    {
        public ToMovalpolos()
            : base("TO_MOVALPOLOS", Mission.Tvr.MaghBihuOnTheProwl)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/10_1_To_Movalpolos";
    }
}
