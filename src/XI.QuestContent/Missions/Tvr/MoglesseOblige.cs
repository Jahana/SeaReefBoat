// Moglesse Oblige (The Voracious Resurgence Mission 11-1, Log ID 14, Mission ID 43), a line-for-line port of
// scripts/missions/tvr/11_1_Moglesse_Oblige.lua (quest rework C3 V4): one section, the mission current, with no
// handler; the reward The Voracious Beast next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class MoglesseOblige : TvrMission
    {
        public MoglesseOblige()
            : base("MOGLESSE_OBLIGE", Mission.Tvr.TheVoraciousBeast)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/11_1_Moglesse_Oblige";
    }
}
