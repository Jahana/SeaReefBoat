// Heartwings and the Kindhearted (Seekers of Adoulin Mission 1-4, Log ID 12, Mission ID 5), a line-for-line port of
// scripts/missions/soa/1_4_Heartwings_and_the_Kindhearted.lua (quest rework C3 S1). Western Adoulin !zone 256. Its
// one section (current): the Western Adoulin zone-in plays 2, whose finish completes the mission (Pioneer
// Registration next).
// Kept as the Lua has it: Western Adoulin's Zone.lua holds the same zone-in (2 while this mission is current, after
// Raptor Rapture's call) and a csid 2 finish of its own, which runs after this one and completes the mission and adds
// Pioneer Registration again with player:completeMission / addMission: the engine warns twice.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class HeartwingsAndTheKindhearted : MissionScript
    {
        public HeartwingsAndTheKindhearted() : base(XI.Quests.MissionLog.SoA, "HEARTWINGS_AND_THE_KINDHEARTED") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_4_Heartwings_and_the_Kindhearted";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.PioneerRegistration,
            });

            b.State(current: true)
                .OnZoneIn(Zone.WesternAdoulin, q => QuestReply.Event(2))
                .OnEventFinish(Zone.WesternAdoulin, 2, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
