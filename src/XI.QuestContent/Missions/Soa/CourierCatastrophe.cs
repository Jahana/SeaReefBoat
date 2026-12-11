// Courier Catastrophe (Seekers of Adoulin Mission 4-1-2, Log ID 12, Mission ID 73), a line-for-line port of
// scripts/missions/soa/4_1_2_Courier_Catastrophe.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256,
// Kipligg !pos -32 0 22 256, Port Storage !pos 85.578 30.5 180.639 256. Its one section (current): Western Adoulin's
// Kipligg plays a progressEvent 162 (256); Levil plays 161 (an event); the Port Storage, on a trade that matches the
// set the mission's Option var names (npcUtil.tradeMatches: the item and count, nothing else), plays a progressEvent
// 167 (8, 0, 5, 0), and on a trigger sends TASKED_WITH_PROCURING (0, the set's item, its count); 167's finish
// completes the mission (Done and Delivered next) and, when the completion answers true, takes the trade.
// Kept as the Lua has it: an Option var outside 1 to 5 (Melvien de Malecroix always writes one of them) makes the
// trade's list empty (tradeMatches answers as it does for an empty list) and makes the trigger raise (missionItems[n]
// is nil: "attempt to index a nil value"); 167's finish acts on any option.
using System;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class CourierCatastrophe : MissionScript
    {
        public CourierCatastrophe() : base(XI.Quests.MissionLog.SoA, "COURIER_CATASTROPHE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_1_2_Courier_Catastrophe";

        // the Lua's missionItems: the item and the count of each set, Option 1 to 5
        static readonly (int Item, int Qty)[] MissionItems =
        {
            (Item.EftSkin, 5),
            (Item.LockOfManticoreHair, 4),
            (Item.BuffaloHorn, 1),
            (Item.SquareOfManticoreLeather, 1),
            (Item.SquareOfBuffaloLeather, 1),
        };

        static bool InTable(int option) => option >= 1 && option <= MissionItems.Length;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.DoneAndDelivered,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Kipligg).OnTrigger(QuestReply.ProgressEvent(162, 256))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(161))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.PortStorage)
                    .OnTrade(q =>
                    {
                        int requiredItems = q.Mission.Var("Option");

                        // { missionItems[n] } is an empty list when the set is nil
                        bool matches = InTable(requiredItems)
                            ? q.Trade.Matches(MissionItems[requiredItems - 1])
                            : q.Trade.Matches();

                        if (matches)
                        {
                            return QuestReply.ProgressEvent(167, 8, 0, 5, 0).FinishingAtStart();
                        }

                        return null;
                    })
                    .OnTrigger(q =>
                    {
                        int requiredItems = q.Mission.Var("Option");

                        if (!InTable(requiredItems))
                        {
                            throw new InvalidOperationException(
                                $"attempt to index a nil value (missionItems[{requiredItems}])");
                        }

                        return QuestReply.MessageSpecial(Text.WesternAdoulin.TASKED_WITH_PROCURING, 0,
                            MissionItems[requiredItems - 1].Item, MissionItems[requiredItems - 1].Qty);
                    })
                .OnEventFinish(Zone.WesternAdoulin, 167, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Trade.Complete();
                    }
                });
        }
    }
}
