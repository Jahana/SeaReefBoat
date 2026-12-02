// What AMK 11 (Relief! A Triumphant Return) and AMK 14 (Smash! A Malevolent Menace) share (quest rework C3 A3):
// scripts/missions/amk/11_Relief_A_Triumphant_Return.lua and 14_Smash_A_Malevolent_Menace.lua hold the same section,
// each with its own constant and reward, so both are this base, line for line (abstract: discovery skips it).
// Inconspicuous Door !pos -15 1.300 68 244 (AMK 11's Lua header; AMK 14's has only its !addmission). Its one
// section (the mission current): Upper Jeuno's Inconspicuous Door plays 10185 (progressEvent), and its finish
// completes the mission. Kept as the Lua has it: the finish reads no option and ignores mission:complete's answer;
// AMK 14's reward is an empty table (no next mission), and its fight in the Throne Room
// (battlefield.smash_a_malevolent_menace) is read by neither.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public abstract class UpperJeunoDoorMission : MissionScript
    {
        private readonly int? nextMission_;

        // nextMission: the reward's next AMK mission; null for the Lua's empty reward table
        protected UpperJeunoDoorMission(string constName, int? nextMission) : base(XI.Quests.MissionLog.AMK, constName)
        {
            nextMission_ = nextMission;
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(nextMission_ == null
                ? new MissionReward()
                : new MissionReward
                {
                    NextLog = XI.Quests.MissionLog.AMK,
                    NextMission = nextMission_.Value,
                });

            b.State(current: true)
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(10185);
                })
                .OnEventFinish(Zone.UpperJeuno, 10185, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
