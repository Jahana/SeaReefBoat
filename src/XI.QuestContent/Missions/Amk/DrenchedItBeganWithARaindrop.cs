// Drenched! It Began with a Raindrop (A Moogle Kupo d'Etat Mission 2, Log ID 10, Mission ID 1), a line-for-line port
// of scripts/missions/amk/02_Drenched_It_Began_with_a_Raindrop.lua (quest rework C3 A2). Its one section (current, in
// a Mog House of the char's own nation) holds the same table in every Mog House zone (xi.moghouse.moghouseZones): a
// trade to the Moogle of exactly one Orcish Plate Armor, one Quadav Backscale and one Yagudo Caulk plays 30024
// (progressEvent); its finish completes the mission (Hasten! In a Jam in Jeuno? next) and takes the items when the
// completion succeeded. Another trade answers nothing (the Moogle's own script then). Kept as the Lua has it: the
// table is in all 21 Mog House zones, though the home-nation test holds only in the ten nation city zones, so the
// other zones' handlers never run; the finish reads no option; the reward has no item, so the completion always
// succeeds and the items are always taken.
using XI.QuestContent.OtherAreas;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class DrenchedItBeganWithARaindrop : MissionScript
    {
        public DrenchedItBeganWithARaindrop() : base(XI.Quests.MissionLog.AMK, "DRENCHED_IT_BEGAN_WITH_A_RAINDROP") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/02_Drenched_It_Began_with_a_Raindrop";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.HastenInAJamInJeuno,
            });

            var section = b.State(current: true, when: q =>
                q.Player.InMogHouseInHomeNation);

            // moogleTriggerEvent in each Mog House zone
            foreach (var (zoneId, moogle) in MogHouse.Moogles)
            {
                section
                    .Npc(zoneId, moogle)
                    .OnTrade(q =>
                    {
                        if (q.Trade.Matches((Item.OrcishPlateArmor, 1), (Item.QuadavBackscale, 1),
                                            (Item.YagudoCaulk, 1)))
                        {
                            return QuestReply.ProgressEvent(30024).FinishingAtStart();
                        }

                        return null;
                    })
                    .OnEventFinish(zoneId, 30024, q =>
                    {
                        if (q.Mission.Complete())
                        {
                            q.Trade.Complete();
                        }
                    });
            }
        }
    }
}
