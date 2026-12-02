// Done and Delivered (Seekers of Adoulin Mission 4-1-3, Log ID 12, Mission ID 74), a line-for-line port of
// scripts/missions/soa/4_1_3_Done_and_Delivered.lua (quest rework C3 S5). Kipligg !pos -32 0 22 256. Its one section
// (current): Western Adoulin's Levil plays 161 (an event); Kipligg plays a progressEvent 157 (256, 99, 3, 0), whose
// finish completes the mission (Ministerial Whispers next).
// Kept as the Lua has it: 157's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class DoneAndDelivered : MissionScript
    {
        public DoneAndDelivered() : base(XI.Quests.MissionLog.SoA, "DONE_AND_DELIVERED") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_1_3_Done_and_Delivered";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.MinisterialWhispers,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(161))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Kipligg)
                    .OnTrigger(QuestReply.ProgressEvent(157, 256, 99, 3, 0))
                .OnEventFinish(Zone.WesternAdoulin, 157, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
