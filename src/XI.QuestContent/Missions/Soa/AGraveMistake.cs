// A Grave Mistake (Seekers of Adoulin Mission 4-4-3, Log ID 12, Mission ID 96), a line-for-line port of
// scripts/missions/soa/4_4_3_A_Grave_Mistake.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257, Sainene !pos 315 -5.768 -300 258, Stout_Weir !pos -427.506 -1 -48.217
// 258, Waterways Overlook !pos -17.995 -6.507 37.43 258. Its one section (current):
// - Western Adoulin's Levil plays an event 40 (256, 0, 0, 3, 1, 0, utils.MAX_UINT32, 4);
// - Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1534 (257, 0, 5, 0, 67108863, 1081558, 4095, 0) when the
//   mission's Status var is 7 (bits 0, 1 and 2), else a progressEvent 1541 (257, 16744959, utils.MAX_UINT32 - 4095, 0,
//   4063, 1999, 1999, 0); 1534's finish completes the mission (An Emergency Convocation next) and, when the completion
//   answers true, takes the Broken Fuse (player:delKeyItem), sends Eastern Adoulin's LOST_KEYITEM with it and sets An
//   Emergency Convocation's mustZone (xi.mission.setMustZone);
// - Rala Waterways' Sainene plays a progressEvent 372 while Status bit 0 is clear, else an event 320; 372's finish
//   sets bit 0;
// - Rala Waterways' Stout Weir plays a progressEvent 371 while the char lacks the Broken Fuse, else an event 373;
//   371's finish sets bit 2 and gives the Broken Fuse (npcUtil.giveKeyItem);
// - Rala Waterways' Waterways Overlook sets bit 1 when it is clear, then answers with the messageSpecial
//   A_QUICK_GLANCE_REVEALS.
// Kept as the Lua has it: LOST_KEYITEM is sent whether or not the char held the fuse; the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AGraveMistake : MissionScript
    {
        public AGraveMistake() : base(XI.Quests.MissionLog.SoA, "A_GRAVE_MISTAKE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_4_3_A_Grave_Mistake";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AnEmergencyConvocation,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 0, 3, 1, 0, unchecked((int)uint.MaxValue), 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (q.Mission.Var("Status") == 7)
                    {
                        return QuestReply.ProgressEvent(1534, 257, 0, 5, 0, 67108863, 1081558, 4095, 0);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(1541, 257, 16744959, unchecked((int)(uint.MaxValue - 4095)),
                            0, 4063, 1999, 1999, 0);
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1534, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.BrokenFuse);
                        q.Text.Special(Text.EasternAdoulin.LOST_KEYITEM, KeyItem.BrokenFuse);
                        q.Player.SetMissionMustZone(MissionLog.Soa, Mission.Soa.AnEmergencyConvocation);
                    }
                })
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.Sainene).OnTrigger(q =>
                {
                    if (!q.Mission.IsVarBitsSet("Status", 0))
                    {
                        return QuestReply.ProgressEvent(372);
                    }
                    else
                    {
                        return QuestReply.Event(320);
                    }
                })
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.StoutWeir).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.BrokenFuse))
                    {
                        return QuestReply.ProgressEvent(371);
                    }
                    else
                    {
                        return QuestReply.Event(373);
                    }
                })
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.WaterwaysOverlook).OnTrigger(q =>
                {
                    if (!q.Mission.IsVarBitsSet("Status", 1))
                    {
                        q.Mission.SetVarBit("Status", 1);
                    }

                    return QuestReply.MessageSpecial(Text.RalaWaterways.A_QUICK_GLANCE_REVEALS);
                })
                .OnEventFinish(Zone.RalaWaterways, 371, q =>
                {
                    q.Mission.SetVarBit("Status", 2);
                    q.Player.GiveKeyItem(KeyItem.BrokenFuse);
                })
                .OnEventFinish(Zone.RalaWaterways, 372, q =>
                {
                    q.Mission.SetVarBit("Status", 0);
                });
        }
    }
}
