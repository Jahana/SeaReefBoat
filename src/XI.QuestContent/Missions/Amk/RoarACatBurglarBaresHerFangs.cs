// Roar! A Cat Burglar Bares Her Fangs (A Moogle Kupo d'Etat Mission 10, Log ID 10, Mission ID 9), a line-for-line
// port of scripts/missions/amk/10_Roar_A_Cat_Burglar_Bares_Her_Fangs.lua (quest rework C3 A2):
// SeaSerpentGrottoMission's sections (the Lua file is AMK 8's copy), Relief! A Triumphant Return next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class RoarACatBurglarBaresHerFangs : SeaSerpentGrottoMission
    {
        public RoarACatBurglarBaresHerFangs()
            : base("ROAR_A_CAT_BURGLAR_BARES_HER_FANGS", Mission.Amk.ReliefATriumphantReturn) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/10_Roar_A_Cat_Burglar_Bares_Her_Fangs";
    }
}
