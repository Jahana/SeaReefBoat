// Salvation (Seekers of Adoulin Mission 3-6-4, Log ID 12, Mission ID 69), a line-for-line port of
// scripts/missions/soa/3_6_4_Salvation.lua (quest rework C3 S4). Crawling Cave !pos -349.302 40.339 -379.79 267. Its
// one section (current): Western Adoulin's Levil plays 152 (an event); Kamihr Drifts' Crawling Cave plays a
// progressEvent 33; 33's update sends updateEvent(1, 0, 0, 0) on option 1, (4, 1, 0, 0) on option 2, (3, 0, 0, 0) on
// option 3, nothing on any other; 33's finish on option 3 takes the Soul Siphon (player:delKeyItem), sends Kamihr
// Drifts' LOST_KEYITEM with it, sets Glimmer of Portent's Timer var to tomorrow (VanadielUniqueDay() + 1) and
// completes the mission (Glimmer of Portent next).
// Kept as the Lua has it: LOST_KEYITEM is sent whether or not the char held the Soul Siphon; the completion's answer
// is not read.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Salvation : MissionScript
    {
        public Salvation() : base(XI.Quests.MissionLog.SoA, "SALVATION") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_6_4_Salvation";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.GlimmerOfPortent,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(152))
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.CrawlingCave).OnTrigger(QuestReply.ProgressEvent(33))
                .OnEventUpdate(Zone.KamihrDrifts, 33, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(1, 0, 0, 0);
                    }
                    else if (q.Option == 2)
                    {
                        q.Player.UpdateEvent(4, 1, 0, 0);
                    }
                    else if (q.Option == 3)
                    {
                        q.Player.UpdateEvent(3, 0, 0, 0);
                    }
                })
                .OnEventFinish(Zone.KamihrDrifts, 33, q =>
                {
                    if (q.Option == 3)
                    {
                        q.Player.DelKeyItem(KeyItem.SoulSiphon);
                        q.Text.Special(Text.KamihrDrifts.LOST_KEYITEM, KeyItem.SoulSiphon);
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.GlimmerOfPortent, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                        q.Mission.Complete();
                    }
                });
        }
    }
}
