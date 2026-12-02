// Return of the Exorcist (Seekers of Adoulin Mission 3-1-0, Log ID 12, Mission ID 37), a line-for-line port of
// scripts/missions/soa/3_1_0_Return_of_the_Exorcist.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256.
// Its one section (current): Western Adoulin's Levil plays 138 (an event); entering Western Adoulin's trigger area 1
// (the Approaching Airship Docks cuboid, registered by the zone's onInitialize) plays 130 (256, 23, 2964), whose
// finish completes the mission (The Merciless One next).
// Kept as the Lua has it: 130's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ReturnOfTheExorcist : MissionScript
    {
        public ReturnOfTheExorcist() : base(XI.Quests.MissionLog.SoA, "RETURN_OF_THE_EXORCIST") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_1_0_Return_of_the_Exorcist";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheMercilessOne,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(138))
                .OnTriggerAreaEnter(Zone.WesternAdoulin, 1, q => QuestReply.ProgressEvent(130, 256, 23, 2964))
                .OnEventFinish(Zone.WesternAdoulin, 130, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
