// Dance of the Tengu (The Voracious Resurgence Mission 6-3, Log ID 14, Mission ID 25), a line-for-line port of
// scripts/missions/tvr/6_3_Dance_of_the_Tengu.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward Raebrimm's Rebirth next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class DanceOfTheTengu : TvrMission
    {
        public DanceOfTheTengu()
            : base("DANCE_OF_THE_TENGU", Mission.Tvr.RaebrimmsRebirth)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/6_3_Dance_of_the_Tengu";
    }
}
