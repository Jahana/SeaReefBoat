// Sajj'aka (Seekers of Adoulin Mission 4-2-1, Log ID 12, Mission ID 78), a line-for-line port of
// scripts/missions/soa/4_2_1_Sajjaka.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256. Its one section
// (current): Western Adoulin's Levil plays 165 (an event); the Celennia Memorial Library's zone-in plays 5; 5's update
// on option 1 sends updateEvent(0, 2339983, 1756, 0, 0, 0, 0, 0), on option 4 updateEvent(3, 0, 1756, 0, 0, 0, 0, 0);
// 5's finish completes the mission (Studying Up next).
// Kept as the Lua has it: the library zone-in has no condition but the current mission; the Lua's note on 5's update
// (to be verified: other parameters may change the event); 5's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Sajjaka : MissionScript
    {
        public Sajjaka() : base(XI.Quests.MissionLog.SoA, "SAJJAKA") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_2_1_Sajjaka";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.StudyingUp,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(165))
                .OnZoneIn(Zone.CelenniaMemorialLibrary, q => QuestReply.Event(5))
                .OnEventUpdate(Zone.CelenniaMemorialLibrary, 5, q =>
                {
                    // TODO: Verify if this is necessary, or if there are other parameters
                    // that could impact this event.
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(0, 2339983, 1756, 0, 0, 0, 0, 0);
                    }
                    else if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(3, 0, 1756, 0, 0, 0, 0, 0);
                    }
                })
                .OnEventFinish(Zone.CelenniaMemorialLibrary, 5, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
