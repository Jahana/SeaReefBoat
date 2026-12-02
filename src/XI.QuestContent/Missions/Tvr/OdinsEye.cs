// Odin's Eye (The Voracious Resurgence Mission 10-6, Log ID 14, Mission ID 42), a line-for-line port of
// scripts/missions/tvr/10_6_Odins_Eye.lua (quest rework C3 V4): one section, the mission current, with no handler; the
// reward Moglesse Oblige next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class OdinsEye : TvrMission
    {
        public OdinsEye()
            : base("ODINS_EYE", Mission.Tvr.MoglesseOblige)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/10_6_Odins_Eye";
    }
}
