// The Order's Treasures (Seekers of Adoulin Mission 3-4-3, Log ID 12, Mission ID 55), a line-for-line port of
// scripts/missions/soa/3_4_3_The_Orders_Treasures.lua (quest rework C3 S4). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current): Western Adoulin's Levil plays 143 (an event); the Celennia Memorial Library's zone-in plays
// 4, whose finish completes the mission (August's Heirloom next).
// Kept as the Lua has it: the library zone-in has no condition but the current mission; 4's finish completes on any
// option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheOrdersTreasures : MissionScript
    {
        public TheOrdersTreasures() : base(XI.Quests.MissionLog.SoA, "THE_ORDERS_TREASURES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_4_3_The_Orders_Treasures";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AugustsHeirloom,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(143))
                .OnZoneIn(Zone.CelenniaMemorialLibrary, q => QuestReply.Event(4))
                .OnEventFinish(Zone.CelenniaMemorialLibrary, 4, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
