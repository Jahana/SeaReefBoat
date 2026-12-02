// The Voracious Beast (The Voracious Resurgence Mission 11-2, Log ID 14, Mission ID 44), a line-for-line port of
// scripts/missions/tvr/11_2_The_Voracious_Beast.lua (quest rework C3 V4): one section, the mission current, with no
// handler; the reward Your Decision next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheVoraciousBeast : TvrMission
    {
        public TheVoraciousBeast()
            : base("THE_VORACIOUS_BEAST", Mission.Tvr.YourDecision)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/11_2_The_Voracious_Beast";
    }
}
