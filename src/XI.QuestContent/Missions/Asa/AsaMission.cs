// The A Shantotto Ascension missions 6 to 15 but 4, which have no handler (quest rework C3 A3 for 6 to 8, A4 for 9
// to 15): each Lua file (scripts/missions/asa/06_Enemy_Of_The_Empire_II.lua to 15_A_Shantotto_Ascension_Fin.lua, but
// 04) holds one section, the mission current, with no zone or interaction (a "TODO: Add zones and interactions"
// comment), and a reward whose next mission is the log's next one; 15's reward is the empty table. Each port is a
// subclass with its own constant, LegacyPath and next mission (none for 15). No handler here completes a mission, so
// the rewards are data only, kept as the Lua has them.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public abstract class AsaMission : MissionScript
    {
        readonly int? nextMission_;

        // nextMission: the reward's next ASA mission (null: the Lua's empty reward table)
        protected AsaMission(string constName, int? nextMission) : base(XI.Quests.MissionLog.ASA, constName)
        {
            nextMission_ = nextMission;
        }

        protected override void Build(MissionScriptBuilder b)
        {
            if (nextMission_ is int next)
            {
                b.Reward(new MissionReward
                {
                    NextLog = XI.Quests.MissionLog.ASA,
                    NextMission = next,
                });
            }
            else
            {
                // mission.reward = {}
                b.Reward(new MissionReward());
            }

            b.State(current: true);
        }
    }
}
