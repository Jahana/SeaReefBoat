// Hasten! In a Jam in Jeuno? (A Moogle Kupo d'Etat Mission 3, Log ID 10, Mission ID 2), a line-for-line port of
// scripts/missions/amk/03_Hasten_In_a_Jam_in_Jeuno.lua (quest rework C3 A2). Inconspicuous Door !pos -15 1.300 68 244.
// Its one section (current): Upper Jeuno's Inconspicuous Door plays 10178 (progressEvent), and its finish completes
// the mission (Welcome! To My Decrepit Domicile next). Kept as the Lua has it: the finish reads no option and ignores
// mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class HastenInAJamInJeuno : MissionScript
    {
        public HastenInAJamInJeuno() : base(XI.Quests.MissionLog.AMK, "HASTEN_IN_A_JAM_IN_JEUNO") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/03_Hasten_In_a_Jam_in_Jeuno";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.WelcomeToMyDecrepitDomicile,
            });

            b.State(current: true)
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(10178);
                })
                .OnEventFinish(Zone.UpperJeuno, 10178, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
