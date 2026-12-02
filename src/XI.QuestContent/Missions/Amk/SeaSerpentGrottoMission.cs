// What AMK 8 (Lender Beware! Read the Fine Print) and AMK 10 (Roar! A Cat Burglar Bares Her Fangs) share (quest rework
// C3 A2): scripts/missions/amk/10_Roar_A_Cat_Burglar_Bares_Her_Fangs.lua is a copy of
// 08_Lender_Beware_Read_the_Fine_Print.lua with its own constant and next mission, so both are this base, line for
// line (abstract: discovery skips it). Shady Sconce !pos -179.563 24.093 274.055 176; Waterfall Basin !pos 104.888
// 0.477 -114.185 176; Inconspicuous Door !pos -15 1.300 68 244. Three sections on the AMK status, the mission current:
// status 0, Sea Serpent Grotto's Shady Sconce plays 19 (176), whose finish on option 1 sets status 1; status 1, the
// Shady Sconce plays 22 (event, not progressEvent) and the Waterfall Basin 20, whose finish sets status 2; status 2,
// Upper Jeuno's Inconspicuous Door plays 10184, whose finish completes the mission (the next one the subclass names).
// Kept as the Lua has it: 19's finish answers only option 1, 20's and 10184's read no option, and 10184's ignores
// mission:complete's answer; AMK 10's sections are AMK 8's (its Lua header drops AMK 8's three !pos lines and has only
// its own !addmission and title), and its fight in the Chamber of Oracles (battlefield.cat_burglar_bares_fangs) is
// read by none of them.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public abstract class SeaSerpentGrottoMission : MissionScript
    {
        private readonly int nextMission_;

        protected SeaSerpentGrottoMission(string constName, int nextMission) : base(XI.Quests.MissionLog.AMK, constName)
        {
            nextMission_ = nextMission;
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = nextMission_,
            });

            // 0: Shady Sconce
            b.State(current: true, status: 0)
                .Npc(Zone.SeaSerpentGrotto, Npc.SeaSerpentGrotto.ShadySconce)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(19, 176);
                })
                .OnEventFinish(Zone.SeaSerpentGrotto, 19, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetMissionStatus(MissionLog.Amk, 1);
                    }
                });

            // 1: Waterfall Basin
            b.State(current: true, status: 1)
                .Npc(Zone.SeaSerpentGrotto, Npc.SeaSerpentGrotto.ShadySconce)
                .OnTrigger(q =>
                {
                    return QuestReply.Event(22);
                })
                .Npc(Zone.SeaSerpentGrotto, Npc.SeaSerpentGrotto.WaterfallBasin)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(20);
                })
                .OnEventFinish(Zone.SeaSerpentGrotto, 20, q =>
                {
                    q.Player.SetMissionStatus(MissionLog.Amk, 2);
                });

            // 2: Inconspicuous Door
            b.State(current: true, status: 2)
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(10184);
                })
                .OnEventFinish(Zone.UpperJeuno, 10184, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
