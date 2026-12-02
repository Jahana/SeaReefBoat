// Ghatsad's Quandary (The Voracious Resurgence Mission 5-1, Log ID 14, Mission ID 18), a line-for-line port of
// scripts/missions/tvr/5_1_Ghatsads_Quandary.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward The Revelation next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class GhatsadsQuandary : TvrMission
    {
        public GhatsadsQuandary()
            : base("GHATSADS_QUANDARY", Mission.Tvr.TheRevelation)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/5_1_Ghatsads_Quandary";
    }
}
