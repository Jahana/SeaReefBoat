// 101 Dazbogs (The Voracious Resurgence Mission 10-3, Log ID 14, Mission ID 39), a line-for-line port of
// scripts/missions/tvr/10_3_101_Dazbogs.lua (quest rework C3 V4): one section, the mission current, with no handler;
// the reward Kipdrix the Faithful next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class Dazbogs101 : TvrMission
    {
        public Dazbogs101()
            : base("DAZBOGS_101", Mission.Tvr.KipdrixTheFaithful)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/10_3_101_Dazbogs";
    }
}
