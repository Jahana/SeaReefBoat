// The Charlatan (Seekers of Adoulin Mission 4-6-1, Log ID 12, Mission ID 105), a line-for-line port of
// scripts/missions/soa/4_6_1_The_Charlatan.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257. Its one section (current):
// - Western Adoulin's Levil plays an event 40 (256, 0, 127, 0, 0, 0, 1999, 4);
// - Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1538 (257, 16744959, utils.MAX_UINT32 - 1, 0, 0, 1487,
//   1997, 0) while the mission's Option var is 0, else a progressEvent 1548 (257, 23, 2964, 0, 0, 1487, 1997, 0);
// - 1538's and 1548's updates on option 4 send updateEvent(0, 0, 65535, 900, 0, 0, 0, 0), on any other
//   updateEvent(option);
// - 1538's finish gives rewardItems[option] (Adoulin's Refuge +1, Ygnas's Resolve +1, Arciela's Grace +1 for 1 to 3)
//   with npcUtil.giveItem; when that answers true it completes the mission (Royal Blessings next), else it sets the
//   Option var to 1; then it gives 500 exp at EXP_RATE; 1548's finish completes the mission when the give answers true,
//   and does nothing on false.
// Fixed from the Lua (2026-12-05): 1538's finish read xi.settings.EXP_RATE, which is nil (the setting is
// xi.settings.main.EXP_RATE), so `500 * xi.settings.EXP_RATE` raised after the item, the completion and the var and
// no exp was ever given (The Lightsland, 4-3-8, had the same line); the port gives 500 * xi.settings.main.EXP_RATE.
// Kept as the Lua has it (Lua bugs): an option outside 1 to 3 indexes past
// rewardItems: npcUtil.giveItem of nil gives nothing and answers true, so the mission completes with no item. The
// completion's answer is not read.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheCharlatan : MissionScript
    {
        public TheCharlatan() : base(XI.Quests.MissionLog.SoA, "THE_CHARLATAN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_6_1_The_Charlatan";

        private static readonly int[] RewardItems =
        {
            Item.AdoulinsRefugeP1,
            Item.YgnassResolveP1,
            Item.ArcielasGraceP1,
        };

        // rewardItems[option]: nil outside 1 to 3
        private static int? RewardItem(int option) =>
            option >= 1 && option <= RewardItems.Length ? RewardItems[option - 1] : (int?)null;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.RoyalBlessings,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 127, 0, 0, 0, 1999, 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.ProgressEvent(1538, 257, 16744959, unchecked((int)(uint.MaxValue - 1)), 0, 0,
                            1487, 1997, 0);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(1548, 257, 23, 2964, 0, 0, 1487, 1997, 0);
                    }
                })
                .OnEventUpdate(Zone.EasternAdoulin, 1538, q =>
                {
                    if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(0, 0, 65535, 900, 0, 0, 0, 0);
                    }
                    else
                    {
                        q.Player.UpdateEvent(q.Option);
                    }
                })
                .OnEventUpdate(Zone.EasternAdoulin, 1548, q =>
                {
                    if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(0, 0, 65535, 900, 0, 0, 0, 0);
                    }
                    else
                    {
                        q.Player.UpdateEvent(q.Option);
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1538, q =>
                {
                    if (q.Player.GiveItemOrNil(RewardItem(q.Option)))
                    {
                        q.Mission.Complete();
                    }
                    else
                    {
                        q.Mission.SetVar("Option", 1);
                    }

                    // Experience is given after this cutscene regardless of mission complete. (The Lua's
                    // `500 * xi.settings.EXP_RATE` read a nil field and raised here, so no exp was ever given:
                    // fixed to the setting it meant, xi.settings.main.EXP_RATE.)
                    q.Player.AddExp(RateAmount(500, q.Settings.MainNumber("EXP_RATE")));
                })
                .OnEventFinish(Zone.EasternAdoulin, 1548, q =>
                {
                    if (q.Player.GiveItemOrNil(RewardItem(q.Option)))
                    {
                        q.Mission.Complete();
                    }
                });
        }

        private static int RateAmount(int n, double rate) =>
            (int)System.Math.Round(n * rate, System.MidpointRounding.AwayFromZero);
    }
}
