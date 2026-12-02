// The Lion's Roar (Rhapsodies of Vana'diel Mission 1-9, Log ID 13, Mission ID 20), a line-for-line port of
// scripts/missions/rov/1_09_The_Lions_Roar.lua (quest rework C3, R1). Undulating Confluence
// !pos -204.531 -20.027 75.318 126. Its one section (current): Qufim Island's Undulating Confluence pops Ophiotaurus
// (npcUtil.popFromQM with { look = true, hide = 0 }, the claim popFromQM's default) and shows SENSE_OF_FOREBODING, or
// WAIT_A_BIT_LONGER when it does not pop (the mob already up); Ophiotaurus' death completes the mission for every
// alliance member in the zone who has it current (OnMobDeath's ForAlliance loop; Eddies of Despair (I) next). Kept as
// the Lua has it: the messages are Message priority, so the talk alternates with
// the NPC's own script (npcs/Undulating_Confluence.lua's 65); the pop runs at each talk whichever reply plays; the
// death ignores mission:complete's answer. The one mob id goes to popFromQM as a one-entry list, which popFromQM reads
// as it reads the id (globals/npc_util.lua:59-68).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class TheLionsRoar : MissionScript
    {
        public TheLionsRoar() : base(XI.Quests.MissionLog.RoV, "THE_LIONS_ROAR") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_09_The_Lions_Roar";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.EddiesOfDespairI,
            });

            b.State(current: true)
                .Npc(Zone.QufimIsland, Npc.QufimIsland.UndulatingConfluence).OnTrigger(q =>
                {
                    if (q.Player.PopFromQmSeries(Mob.QufimIsland.OPHIOTAURUS, 1, hide: 0, claim: true, look: true))
                    {
                        return QuestReply.MessageSpecial(Text.QufimIsland.SENSE_OF_FOREBODING);
                    }
                    else
                    {
                        return QuestReply.MessageSpecial(Text.QufimIsland.WAIT_A_BIT_LONGER);
                    }
                })
                .Npc(Zone.QufimIsland, Npc.QufimIsland.Ophiotaurus).OnMobDeath(q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
