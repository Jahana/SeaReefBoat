// Life on the Frontier (Seekers of Adoulin Mission 1-6, Log ID 12, Mission ID 7), a line-for-line port of
// scripts/missions/soa/1_6_Life_on_the_Frontier.lua (quest rework C3 S1). Brenton !pos -86.036 3.349 18.121 256. Its
// one section (current and xi.soa.helpers.imprimaturGate(player, 10)): Brenton plays 4, whose finish completes the
// mission (Meeting of the Minds next) and, when that answers true, gives the Dinner Invitation.
// Kept as the Lua has it: the gate is the Lua global, looked up at each call, so
// modules/custom/lua/soa_remove_imprimatur_gate.lua's override (always true) is the one that runs where it is loaded;
// without it the helper reads 0 imprimaturs spent against 100 - fame level * 10, so it is false at every fame level
// (the highest is 9) and the section never answers; the key item is given only when mission:complete answers true
// (it always does: the reward holds no item).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class LifeOnTheFrontier : MissionScript
    {
        public LifeOnTheFrontier() : base(XI.Quests.MissionLog.SoA, "LIFE_ON_THE_FRONTIER") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_6_Life_on_the_Frontier";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.MeetingOfTheMinds,
            });

            b.State(current: true, when: q => q.Player.SoaImprimaturGate(10))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Brenton).OnTrigger(q => QuestReply.ProgressEvent(4))
                .OnEventFinish(Zone.WesternAdoulin, 4, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.GiveKeyItem(KeyItem.DinnerInvitation);
                    }
                });
        }
    }
}
