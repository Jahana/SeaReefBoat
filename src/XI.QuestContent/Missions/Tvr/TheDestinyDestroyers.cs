// The Destiny Destroyers (The Voracious Resurgence Mission 1-4, Log ID 14, Mission ID 3), a line-for-line port of
// scripts/missions/tvr/1_4_The_Destiny_Destroyers.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Kupipi's Dilemma next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheDestinyDestroyers : TvrMission
    {
        public TheDestinyDestroyers()
            : base("THE_DESTINY_DESTROYERS", Mission.Tvr.KupipisDilemma)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/1_4_The_Destiny_Destroyers";
    }
}
