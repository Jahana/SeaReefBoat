// Anagnorisis (Seekers of Adoulin Mission 4-5-1, Log ID 12, Mission ID 100), a line-for-line port of
// scripts/missions/soa/4_5_1_Anagnorisis.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256, Ploh Trishbahk
// !pos 100.580 -40.150 -63.830 257. Its one section (current):
// - Western Adoulin's Levil plays an event 40 (256, 0, 0, 0, 4063, 1999, 4480, 0);
// - findRewardItem: the first of Adoulin's Refuge, Ygnas's Resolve and Arciela's Grace (The Lightsland's reward, in
//   that order) the char holds (player:hasItem), else 0;
// - Eastern Adoulin's Ploh Trishbahk, on a trade that matches that item alone (npcUtil.tradeMatches, one of it),
//   plays a progressEvent 1544 (the item, 23, 2964, 975, 4063, 1999, 1999, 4), else answers nothing; on a trigger
//   plays a progressEvent 1545 (257, 23, 2964, 0, 4063, 1999, 1999, 0) while the char holds one, else a progressEvent
//   1553 (257, 1, 1, 0, 66584575, 688478, 4905, 0);
// - 1544's finish completes the mission (Just the Thing next) and, when the completion answers true, takes the trade;
//   1553's finish completes the mission.
// Kept as the Lua has it: with no necklace held the trade matches against item 0 (tradeMatches answers false for any
// trade); 1545 has no finish of its own; the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Anagnorisis : MissionScript
    {
        public Anagnorisis() : base(XI.Quests.MissionLog.SoA, "ANAGNORISIS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_5_1_Anagnorisis";

        private static readonly int[] RewardItems =
        {
            Item.AdoulinsRefuge,
            Item.YgnassResolve,
            Item.ArcielasGrace,
        };

        // the first necklace the char holds, in the table's order, else 0
        private static int FindRewardItem(IQuestContext q)
        {
            foreach (int necklaceItem in RewardItems)
            {
                if (q.Player.HasItem(necklaceItem))
                {
                    return necklaceItem;
                }
            }

            return 0;
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.JustTheThing,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 0, 0, 4063, 1999, 4480, 0))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                    .OnTrade(q =>
                    {
                        int rewardItem = FindRewardItem(q);

                        if (q.Trade.Matches((rewardItem, 1)))
                        {
                            return QuestReply.ProgressEvent(1544, rewardItem, 23, 2964, 975, 4063, 1999, 1999, 4).FinishingAtStart();
                        }

                        return null;
                    })
                    .OnTrigger(q =>
                    {
                        if (FindRewardItem(q) != 0)
                        {
                            return QuestReply.ProgressEvent(1545, 257, 23, 2964, 0, 4063, 1999, 1999, 0);
                        }
                        else
                        {
                            return QuestReply.ProgressEvent(1553, 257, 1, 1, 0, 66584575, 688478, 4905, 0);
                        }
                    })
                .OnEventFinish(Zone.EasternAdoulin, 1544, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Trade.Complete();
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1553, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
