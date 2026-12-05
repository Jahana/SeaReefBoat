// The Lightsland (Seekers of Adoulin Mission 4-3-8, Log ID 12, Mission ID 91), a line-for-line port of
// scripts/missions/soa/4_3_8_The_Lightsland.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257. Its one section (current):
// - Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1529 (257, 16744959, utils.MAX_UINT32 - 1023, 0, 0, 1228,
//   327, 0) while the mission's Option var is 0, else a progressEvent 1531 (257, 23, 2964, 0, 0, 1999, 1999, 0);
// - 1529's update on option 4 sends updateEvent(257, 0, 5, utils.MAX_UINT32 - 1415568507, utils.MAX_UINT32 -
//   964509701, 201326591, 3, 4), on any other updateEvent(option); 1531's on 4 updateEvent(257, 1, 2, 0, 0, 1999, 1999,
//   4), on any other updateEvent(option);
// - 1529's finish gives rewardItems[option] (Adoulin's Refuge, Ygnas's Resolve, Arciela's Grace for 1 to 3) with
//   npcUtil.giveItem; when that answers true it completes the mission (The Light of Dawn Comes next) and sets The Light
//   of Dawn Comes' Timer var to tomorrow (VanadielUniqueDay() + 1), else it sets the Option var to 1; then it gives
//   500 exp at EXP_RATE; 1531's finish does the same as 1529's on true, and nothing on false;
// - Western Adoulin's Levil plays a progressEvent 166; Leafallia's Heroic Footprints play a progressEvent 5 (281, 0,
//   1756, 0, 58029558, 583232, 4095, 131184).
// Fixed from the Lua (2026-12-05): 1529's finish read xi.settings.EXP_RATE, which is nil (the setting is
// xi.settings.main.EXP_RATE), so `500 * xi.settings.EXP_RATE` raised after the item, the completion and the vars and
// no exp was ever given; the port gives 500 * xi.settings.main.EXP_RATE there.
// Kept as the Lua has it (Lua bugs): an option outside 1 to 3 indexes past rewardItems: npcUtil.giveItem of nil gives
// nothing and answers true, so the mission completes with no item. The completion's answer is not read.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheLightsland : MissionScript
    {
        public TheLightsland() : base(XI.Quests.MissionLog.SoA, "THE_LIGHTSLAND") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_8_The_Lightsland";

        private static readonly int[] RewardItems =
        {
            Item.AdoulinsRefuge,
            Item.YgnassResolve,
            Item.ArcielasGrace,
        };

        // rewardItems[option]: nil outside 1 to 3
        private static int? RewardItem(int option) =>
            option >= 1 && option <= RewardItems.Length ? RewardItems[option - 1] : (int?)null;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheLightOfDawnComes,
            });

            b.State(current: true)
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.ProgressEvent(1529, 257, 16744959, unchecked((int)(uint.MaxValue - 1023)), 0,
                            0, 1228, 327, 0);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(1531, 257, 23, 2964, 0, 0, 1999, 1999, 0);
                    }
                })
                .OnEventUpdate(Zone.EasternAdoulin, 1529, q =>
                {
                    if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(257, 0, 5, unchecked((int)(uint.MaxValue - 1415568507)),
                            unchecked((int)(uint.MaxValue - 964509701)), 201326591, 3, 4);
                    }
                    else
                    {
                        q.Player.UpdateEvent(q.Option);
                    }
                })
                .OnEventUpdate(Zone.EasternAdoulin, 1531, q =>
                {
                    if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(257, 1, 2, 0, 0, 1999, 1999, 4);
                    }
                    else
                    {
                        q.Player.UpdateEvent(q.Option);
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1529, q =>
                {
                    if (q.Player.GiveItemOrNil(RewardItem(q.Option)))
                    {
                        q.Mission.Complete();
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.TheLightOfDawnComes, "Timer",
                            q.Player.VanadielUniqueDay + 1);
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
                .OnEventFinish(Zone.EasternAdoulin, 1531, q =>
                {
                    if (q.Player.GiveItemOrNil(RewardItem(q.Option)))
                    {
                        q.Mission.Complete();
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.TheLightOfDawnComes, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                    }
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(166))
                .Npc(Zone.Leafallia, Npc.Leafallia.HeroicFootprints)
                .OnTrigger(QuestReply.ProgressEvent(5, 281, 0, 1756, 0, 58029558, 583232, 4095, 131184));
        }

        private static int RateAmount(int n, double rate) =>
            (int)System.Math.Round(n * rate, System.MidpointRounding.AwayFromZero);
    }
}
