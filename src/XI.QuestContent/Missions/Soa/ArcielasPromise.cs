// Arciela's Promise (Seekers of Adoulin Mission 2-6-2, Log ID 12, Mission ID 29), a line-for-line port of
// scripts/missions/soa/2_6_2_Arcielas_Promise.lua (quest rework C3 S2). Ploh Trishbahk !pos 100.580 -40.150 -63.830
// 257. Its one section (current): Rala Waterways' Chalvava plays 360 (258), an event once per zone visit; Eastern
// Adoulin's Ploh Trishbahk plays 1506 (257, 23, 2964), whose finish completes the mission (Predators and Prey next).
// Kept as the Lua has it: 1506's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ArcielasPromise : MissionScript
    {
        public ArcielasPromise() : base(XI.Quests.MissionLog.SoA, "ARCIELAS_PROMISE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_6_2_Arcielas_Promise";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.PredatorAndPrey,
            });

            b.State(current: true)
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.Chalvava).OnTrigger(QuestReply.Event(360, 258).OncePerZone())
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                    .OnTrigger(q => QuestReply.ProgressEvent(1506, 257, 23, 2964))
                .OnEventFinish(Zone.EasternAdoulin, 1506, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
