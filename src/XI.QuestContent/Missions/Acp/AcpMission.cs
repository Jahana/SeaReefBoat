// The eleven A Crystalline Prophecy missions 2 to 12, which have no handler (quest rework C3 A1): each Lua file
// (scripts/missions/acp/02_The_Echo_Awakens.lua to 12_A_Crystalline_Prophecy_Fin.lua) holds one section, the mission
// current, with no zone or interaction (a "TODO: Add zones and interactions" comment), and a reward whose next mission
// is the log's next one (12's reward is an empty table). Each port is a subclass with its own constant, LegacyPath and
// next mission. Other scripts advance the log with player:completeMission and player:addMission of their own: Qufim
// Island's qm3, Fei'Yin's Zone.lua, Qu'Bia Arena's Burning_Circle.lua (its event 5 disabled there), Hall of the Gods'
// and Lower Delkfutt's Tower's Zone.lua, which stay Lua, and the win of the battlefield Those Who Lurk in Shadows
// (Battlefields/QuBiaArena/ThoseWhoLurkInShadows.cs). No handler here completes a mission, so the rewards are data
// only, kept as the Lua has them.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Acp
{
    public abstract class AcpMission : MissionScript
    {
        readonly int? nextMission_;

        // nextMission: the reward's next ACP mission; null for the Lua's empty reward table
        protected AcpMission(string constName, int? nextMission) : base(XI.Quests.MissionLog.ACP, constName)
        {
            nextMission_ = nextMission;
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(nextMission_ == null
                ? new MissionReward()
                : new MissionReward
                {
                    NextLog = XI.Quests.MissionLog.ACP,
                    NextMission = nextMission_.Value,
                });

            b.State(current: true);
        }
    }
}
