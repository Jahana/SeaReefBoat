// An Aimless Journey (Seekers of Adoulin Mission 2-2-0, Log ID 12, Mission ID 14), a line-for-line port of
// scripts/missions/soa/2_2_0_An_Aimless_Journey.lua (quest rework C3 S1). Ergon Locus !pos -140.000 10.000 60.000 270.
// Its one section (current): entering Cirdas Caverns' trigger area 1 (the cuboid 15 yalms around the Ergon Locus,
// registered by the zone's onInitialize) plays 12, whose finish completes the mission (Ortharsyne next).
// Kept as the Lua has it: 12's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AnAimlessJourney : MissionScript
    {
        public AnAimlessJourney() : base(XI.Quests.MissionLog.SoA, "AN_AIMLESS_JOURNEY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_2_0_An_Aimless_Journey";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Ortharsyne,
            });

            b.State(current: true)
                .OnTriggerAreaEnter(Zone.CirdasCaverns, 1, q => QuestReply.ProgressEvent(12))
                .OnEventFinish(Zone.CirdasCaverns, 12, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
