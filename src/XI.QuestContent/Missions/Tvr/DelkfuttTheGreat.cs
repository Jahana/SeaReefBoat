// Delkfutt the Great (The Voracious Resurgence Mission 8-3, Log ID 14, Mission ID 32), a line-for-line port of
// scripts/missions/tvr/8_3_Delkfutt_the_Great.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Oshasha Violation next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class DelkfuttTheGreat : TvrMission
    {
        public DelkfuttTheGreat()
            : base("DELKFUTT_THE_GREAT", Mission.Tvr.OshashasViolation)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/8_3_Delkfutt_the_Great";
    }
}
