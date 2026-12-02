// An Extraordinary Gentleman (Seekers of Adoulin Mission 3-4-2, Log ID 12, Mission ID 53), a line-for-line port of
// scripts/missions/soa/3_4_2_An_Extraordinary_Gentleman.lua (quest rework C3 S4). Levil !pos -87.204 3.350 12.655 256.
// Its one section (current): Levil plays a progressEvent 135 (256), whose finish completes the mission (The Order's
// Treasures next).
// Kept as the Lua has it: 135's finish completes on any option; the Lua file requires the SoA helpers and uses none.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AnExtraordinaryGentleman : MissionScript
    {
        public AnExtraordinaryGentleman() : base(XI.Quests.MissionLog.SoA, "AN_EXTRAORDINARY_GENTLEMAN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_4_2_An_Extraordinary_Gentleman";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheOrdersTreasures,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(135, 256))
                .OnEventFinish(Zone.WesternAdoulin, 135, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
