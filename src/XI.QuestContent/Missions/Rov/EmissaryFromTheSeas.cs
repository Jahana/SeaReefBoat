// Emissary from the Seas (Rhapsodies of Vana'diel Mission 1-3, Log ID 13, Mission ID 3), a line-for-line port of
// scripts/missions/rov/1_03_Emissary_from_the_Seas.lua (quest rework C3, R1). Naillina !pos -66.8 -11.3 -0.8 248;
// Numi Adaligo !pos -80.3 -24 34.8 249. Its one section (current): Selbina's Naillina plays the progress event 14
// (0, 0, 0, 0, 0, 0, 0, 1) at status 1, whose finish on option 1 completes the mission (Set Free next) and sets status
// 1 again; Mhaura's Numi Adaligo plays the progress event 50 (the same arguments) at status 2, whose finish on option
// 1 completes it and sets status 2 again. Kept as the Lua has it: each finish is the zone's, so the NPC's default event
// (Naillina's 14, Numi Adaligo's 50, DefaultActions.lua), which plays at the other status, completes the mission on
// option 1 as well and sets that zone's path status; mission:complete's answer is not read.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class EmissaryFromTheSeas : MissionScript
    {
        public EmissaryFromTheSeas() : base(XI.Quests.MissionLog.RoV, "EMISSARY_FROM_THE_SEAS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_03_Emissary_from_the_Seas";

        // mission.areaId
        const int AreaId = MissionLog.Rov;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.SetFree,
            });

            b.State(current: true)
                .Npc(Zone.Selbina, Npc.Selbina.Naillina).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 1)
                    {
                        return QuestReply.ProgressEvent(14, 0, 0, 0, 0, 0, 0, 0, 1);
                    }

                    return null;
                })
                .OnEventFinish(Zone.Selbina, 14, q =>
                {
                    if (q.Option == 1)
                    {
                        // Note: missionStatus is reset on mission:complete(), both event
                        // finish functions should restore their previous values.
                        q.Mission.Complete();
                        q.Player.SetMissionStatus(AreaId, 1);
                    }
                })
                .Npc(Zone.Mhaura, Npc.Mhaura.NumiAdaligo).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 2)
                    {
                        return QuestReply.ProgressEvent(50, 0, 0, 0, 0, 0, 0, 0, 1);
                    }

                    return null;
                })
                .OnEventFinish(Zone.Mhaura, 50, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                        q.Player.SetMissionStatus(AreaId, 2);
                    }
                });
        }
    }
}
