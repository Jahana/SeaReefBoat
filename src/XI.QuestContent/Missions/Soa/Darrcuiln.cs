// Darrcuiln (Seekers of Adoulin Mission 4-2-4, Log ID 12, Mission ID 81), a line-for-line port of
// scripts/missions/soa/4_2_4_Darrcuiln.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256, Darkened Crevice
// !pos 185.752 27.311 240.72 273. Its one section (current): Western Adoulin's Levil plays 165 (an event); Woh Gates'
// Darkened Crevice plays a progressEvent 8, whose finish completes the mission (the Tuft of Golden Fur, The Gates
// next).
// Kept as the Lua has it: 8's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Darrcuiln : MissionScript
    {
        public Darrcuiln() : base(XI.Quests.MissionLog.SoA, "DARRCUILN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_2_4_Darrcuiln";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.TuftOfGoldenFur,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheGates,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(165))
                .Npc(Zone.WohGates, Npc.WohGates.DarkenedCrevice).OnTrigger(QuestReply.ProgressEvent(8))
                .OnEventFinish(Zone.WohGates, 8, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
