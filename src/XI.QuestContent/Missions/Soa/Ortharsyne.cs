// Ortharsyne (Seekers of Adoulin Mission 2-2-1, Log ID 12, Mission ID 15), a line-for-line port of
// scripts/missions/soa/2_2_1_Ortharsyne.lua (quest rework C3 S1). Yorcia Weald !zone 263 (the Lua header says !zone
// 264, which is Yorcia Weald [U]: zone.codegen.lua:270-271). Its one section (current): the Yorcia Weald zone-in
// plays 1, whose finish completes the mission (In the Presence of Royalty next).
// Kept as the Lua has it: 1's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Ortharsyne : MissionScript
    {
        public Ortharsyne() : base(XI.Quests.MissionLog.SoA, "ORTHARSYNE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_2_1_Ortharsyne";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.InThePresenceOfRoyalty,
            });

            b.State(current: true)
                .OnZoneIn(Zone.YorciaWeald, q => QuestReply.Event(1))
                .OnEventFinish(Zone.YorciaWeald, 1, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
