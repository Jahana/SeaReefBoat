// A Crystalline Prophecy Fin (A Crystalline Prophecy Mission 12, Log ID 9, Mission ID 11), a line-for-line port of
// scripts/missions/acp/12_A_Crystalline_Prophecy_Fin.lua (quest rework C3 A1): one section, the mission current, with
// no handler; the reward an empty table (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class ACrystallineProphecyFin : AcpMission
    {
        public ACrystallineProphecyFin()
            : base("A_CRYSTALLINE_PROPHECY_FIN", null)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/12_A_Crystalline_Prophecy_Fin";
    }
}
