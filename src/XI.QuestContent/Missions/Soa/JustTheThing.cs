// Just the Thing (Seekers of Adoulin Mission 4-5-2, Log ID 12, Mission ID 101), a line-for-line port of
// scripts/missions/soa/4_5_2_Just_the_Thing.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256, Andreine
// !pos -91.944 -2.14 -91.538 284. Its one section (current): Western Adoulin's Levil plays an event 40 (256, 0, 255,
// 0, 0, 26018, 4095, 4); the Celennia Memorial Library's Andreine plays a progressEvent 7 (284, 1316886, 2963, 28635,
// 0, 0, 0, 0), whose finish completes the mission (the Suffering Sacchariferous, Sugarcoated Salvation next).
// Kept as the Lua has it: 7's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class JustTheThing : MissionScript
    {
        public JustTheThing() : base(XI.Quests.MissionLog.SoA, "JUST_THE_THING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_5_2_Just_the_Thing";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.SufferingSacchariferous,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.SugarcoatedSalvation,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 255, 0, 0, 26018, 4095, 4))
                .Npc(Zone.CelenniaMemorialLibrary, Npc.CelenniaMemorialLibrary.Andreine)
                .OnTrigger(QuestReply.ProgressEvent(7, 284, 1316886, 2963, 28635, 0, 0, 0, 0))
                .OnEventFinish(Zone.CelenniaMemorialLibrary, 7, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
