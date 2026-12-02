// Calamity in the Kitchen (Seekers of Adoulin Mission 2-6-1, Log ID 12, Mission ID 27), a line-for-line port of
// scripts/missions/soa/2_6_1_Calamity_in_the_Kitchen.lua (quest rework C3 S2). Chalvava !pos -318.000 -1.000 -318.000
// 258. Reward: the Box of Adoulinian Tomatoes, Arciela's Promise next. Its one section (current): Rala Waterways'
// Chalvava plays 344 (258) at status 0, else 345 (258). 344's finish on option 1 completes the mission, on another
// option sets status 1; 345's finish on option 1 completes it.
// Kept as the Lua has it: 345's finish on another option does nothing.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class CalamityInTheKitchen : MissionScript
    {
        public CalamityInTheKitchen() : base(XI.Quests.MissionLog.SoA, "CALAMITY_IN_THE_KITCHEN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_6_1_Calamity_in_the_Kitchen";

        // mission.areaId
        const int AreaId = MissionLog.Soa;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.BoxOfAdoulinianTomatoes,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ArcielasPromise,
            });

            b.State(current: true)
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.Chalvava).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 0)
                    {
                        return QuestReply.ProgressEvent(344, 258);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(345, 258);
                    }
                })
                .OnEventFinish(Zone.RalaWaterways, 344, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                    }
                    else
                    {
                        q.Player.SetMissionStatus(AreaId, 1);
                    }
                })
                .OnEventFinish(Zone.RalaWaterways, 345, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                    }
                });
        }
    }
}
