// Summoned by Spirits (Seekers of Adoulin Mission 3-3-0, Log ID 12, Mission ID 45), a line-for-line port of
// scripts/missions/soa/3_3_0_Summoned_by_Spirits.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current): Western Adoulin's Levil plays 141 (an event); every zone-in to the Celennia Memorial Library
// plays 3, whose finish completes the mission (Evil Entities next).
// Kept as the Lua has it: the zone-in has no condition but the current mission, and 3's finish completes on any
// option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class SummonedBySpirits : MissionScript
    {
        public SummonedBySpirits() : base(XI.Quests.MissionLog.SoA, "SUMMONED_BY_SPIRITS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_3_0_Summoned_by_Spirits";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.EvilEntities,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(141))
                .OnZoneIn(Zone.CelenniaMemorialLibrary, q => QuestReply.Event(3))
                .OnEventFinish(Zone.CelenniaMemorialLibrary, 3, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
