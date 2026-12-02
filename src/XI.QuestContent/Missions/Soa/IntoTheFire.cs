// ...Into the Fire (Seekers of Adoulin Mission 4-1-0, Log ID 12, Mission ID 71), a line-for-line port of
// scripts/missions/soa/4_1_0_Into_the_Fire.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256, Kipligg !pos
// -32 0 22 256. Its one section (current): Western Adoulin's Kipligg plays a progressEvent 155 (256, 932, 256), whose
// finish completes the mission (Melvien de Malecroix next); Levil plays 161 (an event).
// Kept as the Lua has it: 155's finish completes on any option (and does not read complete's answer).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class IntoTheFire : MissionScript
    {
        public IntoTheFire() : base(XI.Quests.MissionLog.SoA, "INTO_THE_FIRE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_1_0_Into_the_Fire";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.MelvienDeMalecroix,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Kipligg)
                    .OnTrigger(QuestReply.ProgressEvent(155, 256, 932, 256))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(161))
                .OnEventFinish(Zone.WesternAdoulin, 155, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
