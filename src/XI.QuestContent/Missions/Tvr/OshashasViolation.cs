// Oshasha Violation (The Voracious Resurgence Mission 9-1, Log ID 14, Mission ID 33), a line-for-line port of
// scripts/missions/tvr/9_1_Oshasha_Violation.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Phantasmic Heroes next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class OshashasViolation : TvrMission
    {
        public OshashasViolation()
            : base("OSHASHAS_VIOLATION", Mission.Tvr.PhantasmicHeroes)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/9_1_Oshasha_Violation";
    }
}
