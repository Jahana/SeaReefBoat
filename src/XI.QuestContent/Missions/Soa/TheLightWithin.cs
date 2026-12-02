// The Light Within (Seekers of Adoulin Mission 5-5-1, Log ID 12, Mission ID 129), a line-for-line port of
// scripts/missions/soa/5_5_1_The_Light_Within.lua (quest rework C3 S8). Ploh Trishbahk !pos 100.580 -40.150 -63.830
// 257. No reward, and no handler completes the mission. Its one section (current):
// - the Ceizak Battlegrounds zone-in plays 30 at Status 1 once the mission's Timer var is at most VanadielUniqueDay()
//   (Undying Light's 1549 writes Status 1 and the Timer tomorrow); 30's update on option 2 sends updateEvent(10, 0,
//   100, 100, utils.MAX_UINT32 - 68382, 80, 629273, 0), on option 9 updateEvent(0, 300, 200, 100, 65955, 80, 629609,
//   0); 30's finish sets the Status var to 2, takes the Pristine Hair Ribbon (player:delKeyItem), sends Ceizak
//   Battlegrounds' KEYITEM_LOST with it, gives Arciela's Skirt and sends the char to Leafallia (setPos 5.54 0.42
//   -6.55, rotation 162);
// - the Leafallia zone-in plays 13 at Status 2; 13's update on option 0 sends updateEvent(281, 3899944, 1, 0, 6815078,
//   4654893, 4095, 393328); 13's finish sets the Status var to 3 and sends the char to Ceizak Battlegrounds (setPos
//   427.93 0.555 178.2, rotation 192);
// - Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1555 (257, 23, 2964, 0, Status - 2, 7719, 4095, 0) at
//   Status 3 or 4, else answers nothing; 1555's update on an option from 1 to 12 sends updateEvent(option, 0, 2, 4000,
//   1, 0, 0, 4), on 13 updateEvent(14, 6, 0, 0, 1, 0, 4480, 12190), on 19 updateEvent(19, 23, 2964, 2, 2, 200, 2537,
//   8449); 1555's finish on an option from 1 to 12 gives rewardItems[option] (the Adoulin, Woltaris, Weatherspoon,
//   Janniston, Renaye, Gorney, Haverton, Karieyh, Vocane, Thurandaut, Shneddick and Orvail Rings), the Councilor's
//   Garb and the Councilor's Cuffs in one npcUtil.giveItem and, when it answers true, sets the Status var to 0; on 19
//   it sets the Status var to 4.
// Kept as the Lua has it: the mission is never completed (its note: Status 0 marks the ring taken); KEYITEM_LOST is
// sent whether or not the ribbon was held; the finishes but 1555's act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheLightWithin : MissionScript
    {
        public TheLightWithin() : base(XI.Quests.MissionLog.SoA, "THE_LIGHT_WITHIN") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_5_1_The_Light_Within";

        private static readonly int[] RewardItems =
        {
            Item.AdoulinRing,
            Item.WoltarisRing,
            Item.WeatherspoonRing,
            Item.JannistonRing,
            Item.RenayeRing,
            Item.GorneyRing,
            Item.HavertonRing,
            Item.KarieyhRing,
            Item.VocaneRing,
            Item.ThurandautRing,
            Item.ShneddickRing,
            Item.OrvailRing,
        };

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward());

            b.State(current: true)
                .OnZoneIn(Zone.CeizakBattlegrounds, q =>
                {
                    if (q.Mission.Var("Status") == 1 &&
                        q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.Event(30);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.CeizakBattlegrounds, 30, q =>
                {
                    if (q.Option == 2)
                    {
                        q.Player.UpdateEvent(10, 0, 100, 100, unchecked((int)(uint.MaxValue - 68382)), 80, 629273, 0);
                    }
                    else if (q.Option == 9)
                    {
                        q.Player.UpdateEvent(0, 300, 200, 100, 65955, 80, 629609, 0);
                    }
                })
                .OnEventFinish(Zone.CeizakBattlegrounds, 30, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.DelKeyItem(KeyItem.PristineHairRibbon);
                    q.Text.Special(Text.CeizakBattlegrounds.KEYITEM_LOST, KeyItem.PristineHairRibbon);
                    q.Player.GiveKeyItem(KeyItem.ArcielasSkirt);

                    q.Player.SetPos(5.54, 0.42, -6.55, 162, Zone.Leafallia);
                })
                .OnZoneIn(Zone.Leafallia, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        return QuestReply.Event(13);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.Leafallia, 13, q =>
                {
                    if (q.Option == 0)
                    {
                        q.Player.UpdateEvent(281, 3899944, 1, 0, 6815078, 4654893, 4095, 393328);
                    }
                })
                .OnEventFinish(Zone.Leafallia, 13, q =>
                {
                    q.Mission.SetVar("Status", 3);
                    q.Player.SetPos(427.93, 0.555, 178.2, 192, Zone.CeizakBattlegrounds);
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    int missionStatus = q.Mission.Var("Status");

                    if (missionStatus == 3 ||
                        missionStatus == 4)
                    {
                        int repeatParam = missionStatus - 2;

                        return QuestReply.ProgressEvent(1555, 257, 23, 2964, 0, repeatParam, 7719, 4095, 0);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.EasternAdoulin, 1555, q =>
                {
                    if (q.Option >= 1 && q.Option <= 12)
                    {
                        q.Player.UpdateEvent(q.Option, 0, 2, 4000, 1, 0, 0, 4);
                    }
                    else if (q.Option == 13)
                    {
                        q.Player.UpdateEvent(14, 6, 0, 0, 1, 0, 4480, 12190);
                    }
                    else if (q.Option == 19)
                    {
                        q.Player.UpdateEvent(19, 23, 2964, 2, 2, 200, 2537, 8449);
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1555, q =>
                {
                    if (q.Option >= 1 && q.Option <= 12)
                    {
                        if (q.Player.GiveItemList(RewardItems[q.Option - 1], Item.CouncilorsGarb, Item.CouncilorsCuffs))
                        {
                            q.Mission.SetVar("Status", 0);
                        }
                    }
                    else if (q.Option == 19)
                    {
                        q.Mission.SetVar("Status", 4);
                    }
                });
        }
    }
}
