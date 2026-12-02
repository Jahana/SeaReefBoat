// Skokkr Undrborn's Temptation (The Voracious Resurgence Mission 9-3, Log ID 14, Mission ID 35), a line-for-line port
// of scripts/missions/tvr/9_3_Skokkr_Undrborns_Temptation.lua (quest rework C3 V3): one section, the mission current,
// with no handler; the reward The Prime Weapons next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class SkokkrUndrbornsTemptation : TvrMission
    {
        public SkokkrUndrbornsTemptation()
            : base("SKOKKR_UNDRBORNS_TEMPTATION", Mission.Tvr.ThePrimeWeapons)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/9_3_Skokkr_Undrborns_Temptation";
    }
}
