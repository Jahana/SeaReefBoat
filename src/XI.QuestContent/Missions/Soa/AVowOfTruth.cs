// A Vow of Truth (Seekers of Adoulin Mission 4-2-3, Log ID 12, Mission ID 80), a line-for-line port of
// scripts/missions/soa/4_2_3_A_Vow_of_Truth.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Western Adoulin's Levil plays 165 (an event); Woh Gates' zone-in plays 7, whose finish completes
// the mission (Darrcuiln next).
// Kept as the Lua has it: the Woh Gates zone-in has no condition but the current mission; 7's finish completes on any
// option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AVowOfTruth : MissionScript
    {
        public AVowOfTruth() : base(XI.Quests.MissionLog.SoA, "A_VOW_OF_TRUTH") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_2_3_A_Vow_of_Truth";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Darrcuiln,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(165))
                .OnZoneIn(Zone.WohGates, q => QuestReply.Event(7))
                .OnEventFinish(Zone.WohGates, 7, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
