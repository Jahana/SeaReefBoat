// Returning to the Trees (Seekers of Adoulin Mission 5-2-1, Log ID 12, Mission ID 113), a line-for-line port of
// scripts/missions/soa/5_2_1_Returning_to_the_Trees.lua (quest rework C3 S8). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current): Western Adoulin's Levil plays an event 40 (256, 0, 5, 0, 0, 0, 0, 4); the Leafallia zone-in
// plays 11, whose finish completes the mission (The Key to the Turris next).
// Kept as the Lua has it: the zone-in plays 11 on every zone-in; 11's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ReturningToTheTrees : MissionScript
    {
        public ReturningToTheTrees() : base(XI.Quests.MissionLog.SoA, "RETURNING_TO_THE_TREES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_2_1_Returning_to_the_Trees";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheKeyToTheTurris,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 5, 0, 0, 0, 0, 4))
                .OnZoneIn(Zone.Leafallia, q =>
                {
                    return QuestReply.Event(11);
                })
                .OnEventFinish(Zone.Leafallia, 11, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
