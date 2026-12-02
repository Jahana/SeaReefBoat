// Arciela's Missive (Seekers of Adoulin Mission 5-1-1, Log ID 12, Mission ID 109), a line-for-line port of
// scripts/missions/soa/5_1_1_Arcielas_Missive.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257, Sunrise Beacon !pos 115.167 32 177.887 256. Its one section (current):
// - Western Adoulin's Levil plays an event 183 (256, 0, 3, 0, 67108863, 2811819, 4095, 4);
// - Western Adoulin's Sunrise Beacon plays a progressEvent 179 (256, 3930, 5, 5, 65306623, 1589031, 4095, 131116) once
//   the char has seen the Hastily Scribbled Note (player:seenKeyItem), else answers nothing; 179's finish completes the
//   mission (Heroes Unite next) and, when the completion answers true, takes the note (player:delKeyItem) and sends
//   Western Adoulin's KEYITEM_LOST with it;
// - Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1554 (257, 2621, 2964, 0, utils.MAX_UINT32 - 806879872,
//   utils.MAX_UINT32 - 2013266312, 3, 0) while the mission's Option var is 0, else answers nothing; 1554's finish sets
//   the Option var to 1.
// Kept as the Lua has it: the Option var is not read by the completion (the beacon plays 179 whether or not Ploh
// Trishbahk was seen); the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ArcielasMissive : MissionScript
    {
        public ArcielasMissive() : base(XI.Quests.MissionLog.SoA, "ARCIELAS_MISSIVE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_1_1_Arcielas_Missive";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.HeroesUnite,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(183, 256, 0, 3, 0, 67108863, 2811819, 4095, 4))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.SunriseBeacon).OnTrigger(q =>
                {
                    if (q.Player.SeenKeyItem(KeyItem.HastilyScribbledNote))
                    {
                        return QuestReply.ProgressEvent(179, 256, 3930, 5, 5, 65306623, 1589031, 4095, 131116);
                    }

                    return null;
                })
                .OnEventFinish(Zone.WesternAdoulin, 179, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.HastilyScribbledNote);
                        q.Text.Special(Text.WesternAdoulin.KEYITEM_LOST, KeyItem.HastilyScribbledNote);
                    }
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.ProgressEvent(1554, 257, 2621, 2964, 0,
                            unchecked((int)(uint.MaxValue - 806879872)), unchecked((int)(uint.MaxValue - 2013266312)),
                            3, 0);
                    }

                    return null;
                })
                .OnEventFinish(Zone.EasternAdoulin, 1554, q =>
                {
                    q.Mission.SetVar("Option", 1);
                });
        }
    }
}
