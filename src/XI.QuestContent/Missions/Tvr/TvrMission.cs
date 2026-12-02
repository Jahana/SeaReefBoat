// The Voracious Resurgence missions, which have no handler (quest rework C3 V1-V4): each Lua file
// (scripts/missions/tvr/1_1_The_Voracious_Resurgence.lua to Epilogue.lua) holds one section, the mission current, with
// no zone or interaction (a "TODO: Add zones and interactions" comment), and a reward whose next mission is the log's
// next one (the Epilogue's reward is an empty table). Each port is a subclass with its own constant, LegacyPath and
// next mission. No script outside the log names a TVR mission, and no handler here completes one, so the rewards are
// data only, kept as the Lua has them. Every Lua header carries "TODO: Add correct !addmission command".
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Tvr
{
    public abstract class TvrMission : MissionScript
    {
        readonly int? nextMission_;

        // nextMission: the reward's next TVR mission; null for the Lua's empty reward table
        protected TvrMission(string constName, int? nextMission) : base(XI.Quests.MissionLog.TVR, constName)
        {
            nextMission_ = nextMission;
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(nextMission_ == null
                ? new MissionReward()
                : new MissionReward
                {
                    NextLog = XI.Quests.MissionLog.TVR,
                    NextMission = nextMission_.Value,
                });

            b.State(current: true);
        }
    }
}
