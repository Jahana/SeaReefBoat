// Lender Beware! Read the Fine Print (A Moogle Kupo d'Etat Mission 8, Log ID 10, Mission ID 7), a line-for-line port
// of scripts/missions/amk/08_Lender_Beware_Read_the_Fine_Print.lua (quest rework C3 A2): SeaSerpentGrottoMission's
// sections, Rescue! A Moogle's Labor of Love next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class LenderBewareReadTheFinePrint : SeaSerpentGrottoMission
    {
        public LenderBewareReadTheFinePrint()
            : base("LENDER_BEWARE_READ_THE_FINE_PRINT", Mission.Amk.RescueAMooglesLaborOfLove) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/08_Lender_Beware_Read_the_Fine_Print";
    }
}
