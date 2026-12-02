// The Disappearance of Nyline (Seekers of Adoulin Mission 3-3-3, Log ID 12, Mission ID 48), a line-for-line port of
// scripts/missions/soa/3_3_3_The_Disappearance_of_Nyline.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655
// 256; Boarding House !pos -41.693 -0.15 -38.29 257. Its one section (current): Western Adoulin's Levil plays 141 (an
// event); Eastern Adoulin's Boarding House door plays 1512 (an event) while the mission's Option var is 0, else
// nothing, and 1512's finish sets Option 1; entering Foret de Hennetiel's trigger area 1 (the Ergon Locus cylinder,
// registered by the zone's onInitialize) plays 517, whose finish completes the mission (Shared Consciousness next).
// Kept as the Lua has it: 517 needs neither the door's event nor Option; 517's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheDisappearanceOfNyline : MissionScript
    {
        public TheDisappearanceOfNyline() : base(XI.Quests.MissionLog.SoA, "THE_DISAPPEARANCE_OF_NYLINE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_3_3_The_Disappearance_of_Nyline";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.SharedConsciousness,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(141))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.DoorBoardingHouse).OnTrigger(q =>
                {
                    if (q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.Event(1512);
                    }

                    return null;
                })
                .OnEventFinish(Zone.EasternAdoulin, 1512, q =>
                {
                    q.Mission.SetVar("Option", 1);
                })
                .OnTriggerAreaEnter(Zone.ForetDeHennetiel, 1, q => QuestReply.ProgressEvent(517))
                .OnEventFinish(Zone.ForetDeHennetiel, 517, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
