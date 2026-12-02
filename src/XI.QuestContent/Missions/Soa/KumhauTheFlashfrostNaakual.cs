// Kumhau, the Flashfrost Naakual (Seekers of Adoulin Mission 3-6-1, Log ID 12, Mission ID 63), a line-for-line port
// of scripts/missions/soa/3_6_1_Kumhau_the_Flashfrost_Naakual.lua (quest rework C3 S4). Crawling Cave !pos -349.302
// 40.339 -379.79 267. Its one section (current): Western Adoulin's Levil plays a progressEvent 145 while the mission's
// Option var is 0, else 152 (an event); 145's finish sets Option 1. Kamihr Drifts' Crawling Cave plays a
// progressEvent 30, whose finish sets the Status var to 1 and sends the char to Ceizak Battlegrounds (setPos 429.938
// 0.412 176.818, rotation 128); Ceizak Battlegrounds' zone-in plays 27 at Status 1; 27's update on option 1 sends
// updateEvent(109, 0, 100, 100, utils.MAX_UINT32 - 72772, 80, 1203, 196654); 27's finish sets Status 2 and sends the
// char to Kamihr Drifts (setPos -344.003 40.676 -381.140, rotation 12); Kamihr Drifts' zone-in plays 31 at Status 2,
// whose finish completes the mission (the Aureate Ball of Fur, Soul Siphon next).
// Kept as the Lua has it: 145's, 30's, 27's and 31's finishes act on any option; the Lua's note on 27's update: it may
// be unnecessary, but was observed in captures.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class KumhauTheFlashfrostNaakual : MissionScript
    {
        public KumhauTheFlashfrostNaakual() : base(XI.Quests.MissionLog.SoA, "KUMHAU_THE_FLASHFROST_NAAKUAL") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_6_1_Kumhau_the_Flashfrost_Naakual";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.AureateBallOfFur,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.SoulSiphon,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.ProgressEvent(145);
                    }
                    else
                    {
                        return QuestReply.Event(152);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 145, q =>
                {
                    q.Mission.SetVar("Option", 1);
                })
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.CrawlingCave).OnTrigger(QuestReply.ProgressEvent(30))
                .OnZoneIn(Zone.KamihrDrifts, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        return QuestReply.Event(31);
                    }

                    return null;
                })
                .OnEventFinish(Zone.KamihrDrifts, 30, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(429.938, 0.412, 176.818, 128, Zone.CeizakBattlegrounds);
                })
                .OnEventFinish(Zone.KamihrDrifts, 31, q =>
                {
                    q.Mission.Complete();
                })
                .OnZoneIn(Zone.CeizakBattlegrounds, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(27);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.CeizakBattlegrounds, 27, q =>
                {
                    // TODO: This may be unnecessary, but was observed in captures
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(109, 0, 100, 100, unchecked((int)(uint.MaxValue - 72772)), 80, 1203,
                            196654);
                    }
                })
                .OnEventFinish(Zone.CeizakBattlegrounds, 27, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(-344.003, 40.676, -381.140, 12, Zone.KamihrDrifts);
                });
        }
    }
}
