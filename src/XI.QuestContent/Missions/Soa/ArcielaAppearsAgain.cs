// Arciela Appears Again (Seekers of Adoulin Mission 1-8, Log ID 12, Mission ID 9), a line-for-line port of
// scripts/missions/soa/1_8_Arciela_Appears_Again.lua (quest rework C3 S1). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current and xi.soa.helpers.imprimaturGate(player, 20)): Levil plays 6 at status 0, else 7. 6's finish
// on option 1 completes the mission (Budding Prospects next), on another option sets status 1; then it completes the
// mission again. 7's finish on option 1 completes the mission.
// Kept as the Lua has it: 6's finish ends with a second mission:complete after its if/else, so it completes the
// mission on every option (status 1 is set and then reset by the completion), and on option 1 it completes twice:
// the second player:completeMission finds Budding Prospects current and the engine warns, and its addMission warns
// again; so 7 plays only at a status no handler leaves. The gate is the Lua global, looked up at each call
// (modules/custom/lua/soa_remove_imprimatur_gate.lua overrides it); without the module it is true from Adoulin fame
// level 5 (0 imprimaturs spent against 100 - fame level * 20).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ArcielaAppearsAgain : MissionScript
    {
        public ArcielaAppearsAgain() : base(XI.Quests.MissionLog.SoA, "ARCIELA_APPEARS_AGAIN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_8_Arciela_Appears_Again";

        // mission.areaId
        const int AreaId = MissionLog.Soa;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.BuddingProspects,
            });

            b.State(current: true, when: q => q.Player.SoaImprimaturGate(20))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    int missionStatus = q.Player.MissionStatus(AreaId);
                    if (missionStatus == 0)
                    {
                        return QuestReply.ProgressEvent(6);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(7);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 6, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                    }
                    else
                    {
                        q.Player.SetMissionStatus(AreaId, 1);
                    }

                    q.Mission.Complete();
                })
                .OnEventFinish(Zone.WesternAdoulin, 7, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                    }
                });
        }
    }
}
