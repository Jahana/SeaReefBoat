// Behind the Sluices (Seekers of Adoulin Mission 2-7-1, Log ID 12, Mission ID 31), a line-for-line port of
// scripts/missions/soa/2_7_1_Behind_the_Sluices.lua (quest rework C3 S2). Storage Container !pos -150.198 -7.115
// 28.965 258; Sluice Gate #6 !pos -561.522 -7.500 60.002 258; Antiquated Sluice Gate !pos -529.361 -7.000 59.988 258.
// Section 1 (current, without the Waterway Facility Crank, status 0): Sluice Gate #6 shows PERHAPS_THE_WISEST (the
// crank) and the Storage Container gives the crank (a key item action). Section 2 (current, with the crank, status
// 0): Sluice Gate #6 plays 359 (258, 102), whose finish sets status 1. Section 3 (current, with the crank, any
// status): Sluice Gate #6 plays 361, whose finish on option 1 sets status 2 (the entry to Rala Waterways [U]'s Behind
// the Sluices instance, scripts/zones/Rala_Waterways_U/instances/behind_the_sluices.lua, which takes the crank and on
// completion sets status 3). Section 4 (current, status 3): the Rala Waterways zone-in plays 353, whose finish
// completes the mission (The Leafkin Monarch next). Section 5 (the mission completed): Sluice Gate #6 plays 361, an
// event that replaces the zone's default.
// Kept as the Lua has it: sections 2 and 3 both hold at status 0 with the crank, so Sluice Gate #6 has two
// progressEvents of one priority there and the lookup takes them in turn; 353's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class BehindTheSluices : MissionScript
    {
        public BehindTheSluices() : base(XI.Quests.MissionLog.SoA, "BEHIND_THE_SLUICES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_7_1_Behind_the_Sluices";

        // mission.areaId and mission.missionId
        const int AreaId = MissionLog.Soa;
        const int MissionId = Mission.Soa.BehindTheSluices;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheLeafkinMonarch,
            });

            // Get entry KI
            b.State(current: true, status: 0, when: q => !q.Player.HasKeyItem(KeyItem.WaterwayFacilityCrank))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SluiceGate6)
                    .OnTrigger(QuestReply.MessageSpecial(Text.RalaWaterways.PERHAPS_THE_WISEST,
                        KeyItem.WaterwayFacilityCrank))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.StorageContainer)
                    .OnTrigger(q => QuestReply.KeyItem(KeyItem.WaterwayFacilityCrank));

            // Got the KI -> Cutscene at Gate
            b.State(current: true, status: 0, when: q => q.Player.HasKeyItem(KeyItem.WaterwayFacilityCrank))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SluiceGate6)
                    .OnTrigger(q => QuestReply.ProgressEvent(359, 258, 102))
                .OnEventFinish(Zone.RalaWaterways, 359, q =>
                {
                    q.Player.SetMissionStatus(AreaId, 1);
                });

            // Enter Gate
            b.State(current: true, when: q => q.Player.HasKeyItem(KeyItem.WaterwayFacilityCrank))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SluiceGate6).OnTrigger(q => QuestReply.ProgressEvent(361))
                .OnEventFinish(Zone.RalaWaterways, 361, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetMissionStatus(AreaId, 2);
                    }
                });

            // Instance fight handled in Rala_Waterways_U\instances\behind_the_sluices.lua

            // Returning from instanced battle (missionStatus == 3)
            b.State(current: true, status: 3)
                .OnZoneIn(Zone.RalaWaterways, q => QuestReply.Event(353))
                .OnEventFinish(Zone.RalaWaterways, 353, q =>
                {
                    q.Mission.Complete();
                });

            b.State(current: null, when: q => q.Player.HasCompletedMission(AreaId, MissionId))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SluiceGate6)
                    .OnTrigger(QuestReply.Event(361).ReplaceDefault());
        }
    }
}
