// The Seventh Guardian (Seekers of Adoulin Mission 5-3-1, Log ID 12, Mission ID 117), a line-for-line port of
// scripts/missions/soa/5_3_1_The_Seventh_Guardian.lua (quest rework C3 S8). Levil !pos -87.204 3.350 12.655 256,
// Yeggha Dolashi !pos 260 -5.768 60 258. Its one section (current): Western Adoulin's Levil plays an event 40 (256, 0,
// 5, 0, 0, 0, 0, 4); Rala Waterways' Yeggha Dolashi plays a progressEvent 374 (258, 3642015, 1756, 0,
// utils.MAX_UINT32 - 133696, utils.MAX_UINT32 - 796, 433102, 8); 374's update on option 1 sends updateEvent(1, 0,
// 1756, 0, utils.MAX_UINT32 - 796, 433102, 8); 374's finish completes the mission (Watery Grave next).
// Kept as the Lua has it: 374's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheSeventhGuardian : MissionScript
    {
        public TheSeventhGuardian() : base(XI.Quests.MissionLog.SoA, "THE_SEVENTH_GUARDIAN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_3_1_The_Seventh_Guardian";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.WateryGrave,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 5, 0, 0, 0, 0, 4))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.YegghaDolashi)
                .OnTrigger(QuestReply.ProgressEvent(374, 258, 3642015, 1756, 0,
                    unchecked((int)(uint.MaxValue - 133696)), unchecked((int)(uint.MaxValue - 796)), 433102, 8))
                .OnEventUpdate(Zone.RalaWaterways, 374, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(1, 0, 1756, 0, unchecked((int)(uint.MaxValue - 796)), 433102, 8);
                    }
                })
                .OnEventFinish(Zone.RalaWaterways, 374, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
