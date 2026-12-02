// The Tomatoes of Wrath (Seekers of Adoulin Mission 4-4-2, Log ID 12, Mission ID 95), a line-for-line port of
// scripts/missions/soa/4_4_2_The_Tomatoes_of_Wrath.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257, Chalvava !pos -318.000 -1.000 -318.000 258. Its one section (current):
// Western Adoulin's Levil plays an event 40 (256, 0, 255, 255, 255, 255, 255, 4); Eastern Adoulin's Ploh Trishbahk
// plays a progressEvent 1533 (257, 935, 127, 0, 4063, 1999, 1989, 0), whose finish completes the mission (A Grave
// Mistake next); Rala Waterways' Chalvava plays a progressEvent 370 (258, 3033627, 1756, utils.MAX_UINT32 - 6266,
// 20780, 121, 554049, 0) while the mission's Option var is 0, else answers nothing; 370's finish sets the Option var
// to 1.
// Kept as the Lua has it: Ploh Trishbahk's 1533 does not read the Option var (the mission completes without
// Chalvava's 370); 370's and 1533's finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheTomatoesOfWrath : MissionScript
    {
        public TheTomatoesOfWrath() : base(XI.Quests.MissionLog.SoA, "THE_TOMATOES_OF_WRATH") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_4_2_The_Tomatoes_of_Wrath";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AGraveMistake,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 255, 255, 255, 255, 255, 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                .OnTrigger(QuestReply.ProgressEvent(1533, 257, 935, 127, 0, 4063, 1999, 1989, 0))
                .OnEventFinish(Zone.EasternAdoulin, 1533, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.Chalvava).OnTrigger(q =>
                {
                    if (q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.ProgressEvent(370, 258, 3033627, 1756, unchecked((int)(uint.MaxValue - 6266)),
                            20780, 121, 554049, 0);
                    }

                    return null;
                })
                .OnEventFinish(Zone.RalaWaterways, 370, q =>
                {
                    q.Mission.SetVar("Option", 1);
                });
        }
    }
}
