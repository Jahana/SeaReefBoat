// Arboreal Rumors (Seekers of Adoulin Mission 5-1, Log ID 12, Mission ID 108), a line-for-line port of
// scripts/missions/soa/5_1_0_Arboreal_Rumors.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257. Its one section (current): Western Adoulin's Levil plays an event 183
// (256, 0, 3, 0, 67108863, 2811819, 4095, 4); Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1539 (257, 8),
// whose finish completes the mission (the Hastily Scribbled Note, Arciela's Missive next).
// Kept as the Lua has it: 1539's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ArborealRumors : MissionScript
    {
        public ArborealRumors() : base(XI.Quests.MissionLog.SoA, "ARBOREAL_RUMORS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_1_0_Arboreal_Rumors";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.HastilyScribbledNote,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ArcielasMissive,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(183, 256, 0, 3, 0, 67108863, 2811819, 4095, 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                .OnTrigger(QuestReply.ProgressEvent(1539, 257, 8))
                .OnEventFinish(Zone.EasternAdoulin, 1539, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
