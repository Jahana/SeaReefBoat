// The Princess's Dilemma (Seekers of Adoulin Mission 3-2-0, Log ID 12, Mission ID 42), a line-for-line port of
// scripts/missions/soa/3_2_0_The_Princesss_Dilemma.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current): Western Adoulin's Levil plays 140 (an event); every zone-in to the Celennia Memorial Library
// plays 2, whose update answers option 1 with updateEvent(0, 0, 1756), 2 with (3, 0, 1756), 3 with (5, 1, 1756) and 4
// with (0, 511900, 1756), and whose finish on option 2 completes the mission (Dark Clouds Ahead next).
// Kept as the Lua has it: the zone-in has no condition but the current mission; any other option leaves the mission
// as it is.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ThePrincesssDilemma : MissionScript
    {
        public ThePrincesssDilemma() : base(XI.Quests.MissionLog.SoA, "THE_PRINCESSS_DILEMMA") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_2_0_The_Princesss_Dilemma";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.DarkCloudsAhead,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(140))
                .OnZoneIn(Zone.CelenniaMemorialLibrary, q => QuestReply.Event(2))
                .OnEventUpdate(Zone.CelenniaMemorialLibrary, 2, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(0, 0, 1756);
                    }
                    else if (q.Option == 2)
                    {
                        q.Player.UpdateEvent(3, 0, 1756);
                    }
                    else if (q.Option == 3)
                    {
                        q.Player.UpdateEvent(5, 1, 1756);
                    }
                    else if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(0, 511900, 1756);
                    }
                })
                .OnEventFinish(Zone.CelenniaMemorialLibrary, 2, q =>
                {
                    if (q.Option == 2)
                    {
                        q.Mission.Complete();
                    }
                });
        }
    }
}
