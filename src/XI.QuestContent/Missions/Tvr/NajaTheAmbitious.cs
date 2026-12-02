// Naja the Ambitious (The Voracious Resurgence Mission 4-3, Log ID 14, Mission ID 16), a line-for-line port of
// scripts/missions/tvr/4_3_Naja_the_Ambitious.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward Raubahn the Blue next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class NajaTheAmbitious : TvrMission
    {
        public NajaTheAmbitious()
            : base("NAJA_THE_AMBITIOUS", Mission.Tvr.RaubahnTheBlue)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/4_3_Naja_the_Ambitious";
    }
}
