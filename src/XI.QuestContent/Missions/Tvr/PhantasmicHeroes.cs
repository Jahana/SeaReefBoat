// Phantasmic Heroes (The Voracious Resurgence Mission 9-2, Log ID 14, Mission ID 34), a line-for-line port of
// scripts/missions/tvr/9_2_Phantasmic_Heroes.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Skokkr Undrborn's Temptation next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class PhantasmicHeroes : TvrMission
    {
        public PhantasmicHeroes()
            : base("PHANTASMIC_HEROES", Mission.Tvr.SkokkrUndrbornsTemptation)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/9_2_Phantasmic_Heroes";
    }
}
