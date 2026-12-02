// Sugarcoated Salvation (Seekers of Adoulin Mission 4-5-3, Log ID 12, Mission ID 102), a line-for-line port of
// scripts/missions/soa/4_5_3_Sugarcoated_Salvation.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256,
// Andreine !pos -91.944 -2.14 -91.538 284, Ploh Trishbahk !pos 100.580 -40.150 -63.830 257. Its one section (current):
// Western Adoulin's Levil plays an event 40 (256, 0, 255, 0, 0, 26018, 4095, 4); the Celennia Memorial Library's
// Andreine plays an event 8 (284, 1316886, 2963, 28635, 0, 0, 0, 0); Eastern Adoulin's Ploh Trishbahk plays a
// progressEvent 1537 (257, utils.MAX_UINT32, 255, 0, 66977790, 8338494, 4095, 0), whose finish takes the Suffering
// Sacchariferous (player:delKeyItem), sends Eastern Adoulin's LOST_KEYITEM with it and completes the mission (the
// Sepulcher Ensign, Arciela's Resolve next).
// Kept as the Lua has it: LOST_KEYITEM is sent whether or not the char held the key item; 1537's finish acts on any
// option and does not read the completion's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class SugarcoatedSalvation : MissionScript
    {
        public SugarcoatedSalvation() : base(XI.Quests.MissionLog.SoA, "SUGARCOATED_SALVATION") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_5_3_Sugarcoated_Salvation";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.SepulcherEnsign,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ArcielasResolve,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 255, 0, 0, 26018, 4095, 4))
                .Npc(Zone.CelenniaMemorialLibrary, Npc.CelenniaMemorialLibrary.Andreine)
                .OnTrigger(QuestReply.Event(8, 284, 1316886, 2963, 28635, 0, 0, 0, 0))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                .OnTrigger(QuestReply.ProgressEvent(1537, 257, unchecked((int)uint.MaxValue), 255, 0, 66977790, 8338494,
                    4095, 0))
                .OnEventFinish(Zone.EasternAdoulin, 1537, q =>
                {
                    q.Player.DelKeyItem(KeyItem.SufferingSacchariferous);
                    q.Text.Special(Text.EasternAdoulin.LOST_KEYITEM, KeyItem.SufferingSacchariferous);
                    q.Mission.Complete();
                });
        }
    }
}
