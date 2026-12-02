// The Heirloom (Seekers of Adoulin Mission 2-1-2, Log ID 12, Mission ID 13), a line-for-line port of
// scripts/missions/soa/2_1_2_The_Heirloom.lua (quest rework C3 S1). Ploh Trishbahk's trigger area !pos 100.580 -40.150
// -63.830 257. Its one section (current): Western Adoulin's Levil plays 103 (an event); entering Eastern Adoulin's
// trigger area 1 (the cuboid 7 yalms around Ploh Trishbahk, registered by the zone's onInitialize) plays 1502, whose
// finish completes the mission (An Aimless Journey next).
// Kept as the Lua has it: 1502's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheHeirloom : MissionScript
    {
        public TheHeirloom() : base(XI.Quests.MissionLog.SoA, "THE_HEIRLOOM") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_1_2_The_Heirloom";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AnAimlessJourney,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(103))
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 1, q => QuestReply.ProgressEvent(1502))
                .OnEventFinish(Zone.EasternAdoulin, 1502, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
