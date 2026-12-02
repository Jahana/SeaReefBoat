// Honor and Audacity (Seekers of Adoulin Mission 2-4-0, Log ID 12, Mission ID 18), a line-for-line port of
// scripts/missions/soa/2_4_0_Honor_and_Audacity.lua (quest rework C3 S2). Rala Waterways !zone 258. Its one section
// (current): Western Adoulin's Levil plays 127 (an event); every zone-in to Rala Waterways plays 342, whose finish
// completes the mission (The Watergarden Coliseum next).
// Kept as the Lua has it: the zone-in has no condition but the current mission, and 342's finish completes on any
// option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class HonorAndAudacity : MissionScript
    {
        public HonorAndAudacity() : base(XI.Quests.MissionLog.SoA, "HONOR_AND_AUDACITY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_4_0_Honor_and_Audacity";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheWatergardenColiseum,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(127))
                .OnZoneIn(Zone.RalaWaterways, q => QuestReply.Event(342))
                .OnEventFinish(Zone.RalaWaterways, 342, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
