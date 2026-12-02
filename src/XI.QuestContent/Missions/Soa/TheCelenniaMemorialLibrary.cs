// The Celennia Memorial Library (Seekers of Adoulin Mission 2-5-1, Log ID 12, Mission ID 21), a line-for-line port of
// scripts/missions/soa/2_5_1_The_Celennia_Memorial_Library.lua (quest rework C3 S2). Yefafa !pos -115.639 -2.150
// -95.024 284; History !pos -116.250 -3.650 -90.147 284; Levil !pos -87.204 3.350 12.655 256. Its one section
// (current): Western Adoulin's Levil plays 124 (an event) when player:getMissionStatus(12, 21) is 0, else 125, whose
// finish completes the mission (For Whom Do We Toil? next). In the Celennia Memorial Library, Yefafa plays 1 (284)
// and History 1003 (1); 1003's update on option 1 (the char was shown the password) sets status 1 and updates the
// event with 284.
// Kept as the Lua has it: Levil's read passes the mission id (21) as the status position, which the engine refuses
// ("lua: getMissionStatus: position 21 is invalid") and answers 0, so Levil plays 124 at every status and 125 is
// never sent: 125's finish is a handler no play reaches (the flow's uncovered: line; a fake check pins it).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheCelenniaMemorialLibrary : MissionScript
    {
        public TheCelenniaMemorialLibrary() : base(XI.Quests.MissionLog.SoA, "THE_CELENNIA_MEMORIAL_LIBRARY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_5_1_The_Celennia_Memorial_Library";

        // mission.areaId and mission.missionId
        const int AreaId = MissionLog.Soa;
        const int MissionId = Mission.Soa.TheCelenniaMemorialLibrary;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ForWhomDoWeToil,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId, MissionId) == 0)
                    {
                        return QuestReply.Event(124);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(125);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 125, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.CelenniaMemorialLibrary, Npc.CelenniaMemorialLibrary.Yefafa)
                    .OnTrigger(q => QuestReply.ProgressEvent(1, 284))
                .Npc(Zone.CelenniaMemorialLibrary, Npc.CelenniaMemorialLibrary.History)
                    .OnTrigger(q => QuestReply.ProgressEvent(1003, 1))
                .OnEventUpdate(Zone.CelenniaMemorialLibrary, 1003, q =>
                {
                    // Was shown the password
                    if (q.Option == 1)
                    {
                        q.Player.SetMissionStatus(AreaId, 1);
                        q.Player.UpdateEvent(284);
                    }
                });
        }
    }
}
