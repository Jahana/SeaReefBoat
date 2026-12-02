// scripts/globals/assault/npc_handler.lua's mission giver functions on C# (quest rework C5 O1), line for line:
// xi.assault.onMissionGiverTrigger, onMissionGiverUpdate and onMissionGiverEventFinish stay Lua globals whose bodies
// these are (AssaultOrdersPort, on the K1 seam, installs them while the Lua defines none), so Whitegate's Yahsra,
// Isdebaaq, Famad, Lageegee and Bhoy Yhupplo call them unchanged. The data (xi.assault.shops, missionToArea, areaData)
// stays Lua (ruling D5) and is read through IAssaultTables at the call, as the Lua indexed it. Each arm reports its
// coverage label (AssaultLabels) through reached.
using System;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults
{
    public static class AssaultOrders
    {
        // xi.extravaganza.campaign.SPRING_FALL and BOTH (scripts/globals/extravaganza.lua)
        public const int CampaignSpringFall = 2, CampaignBoth = 3;

        // xi.assault.onMissionGiverTrigger(player, npc, eventOffset, assaultArea)
        public static void OnMissionGiverTrigger(IQuestContext q, int eventOffset, int assaultArea,
            Action<string> reached)
        {
            var player = q.Player;
            int rank = player.MercenaryRank;
            int hasimperialIDtag = player.HasKeyItem(KeyItem.ImperialArmyIdTag) ? 1 : 0;
            int assaultPoints = player.AssaultPoint(assaultArea);
            int active = player.ExtravaganzaCampaignActive();
            int cipher = 0;

            if (active == CampaignSpringFall || active == CampaignBoth)
            {
                cipher = 1;
            }

            // If the player is eligible for Assaults, show them the menu. Otherwise, show them the "not eligible"
            // message.
            if (rank > 0)
            {
                reached(AssaultLabels.GiverMenu);
                player.StartEvent(eventOffset, rank, hasimperialIDtag, assaultPoints, player.CurrentAssault, cipher);
            }
            else
            {
                reached(AssaultLabels.GiverIneligible);
                player.StartEvent(eventOffset + 6);
            }
        }

        // xi.assault.onMissionGiverUpdate(player, csid, option, npc, eventOffset, assaultArea)
        public static void OnMissionGiverUpdate(IQuestContext q, IAssaultTables t, int eventOffset, int assaultArea,
            Action<string> reached)
        {
            int option = q.Option;
            int selectiontype = option & 0xF;

            if (q.Csid == eventOffset && selectiontype == 2)
            {
                int item = (int)((uint)option >> 14);
                var choice = t.ShopChoice(assaultArea, item);
                if (choice is not { } c)
                {
                    reached(AssaultLabels.UpdateNoChoice);
                    return;
                }

                var player = q.Player;
                int assaultPoints = player.AssaultPoint(assaultArea);
                int canEquip = player.CanEquipItem(c.ItemId, false) ? 2 : 0;

                reached(AssaultLabels.UpdateShop);
                player.UpdateEvent(0, 0, assaultPoints, 0, canEquip);
                return;
            }

            reached(AssaultLabels.UpdateIgnored);
        }

        // xi.assault.onMissionGiverEventFinish(player, csid, option, npc, eventOffset, assaultArea)
        public static void OnMissionGiverEventFinish(IQuestContext q, IAssaultTables t, int eventOffset,
            int assaultArea, Action<string> reached)
        {
            if (q.Csid == eventOffset)
            {
                int option = q.Option;
                int selectiontype = option & 0xF;
                var player = q.Player;

                // Player selected assault mission
                if (selectiontype == 1)
                {
                    int missionId = (int)((uint)option >> 4);

                    if (t.MissionToArea(missionId) == assaultArea &&
                        player.HasKeyItem(KeyItem.ImperialArmyIdTag) &&
                        player.GiveKeyItem(t.AreaOrders(assaultArea)))
                    {
                        reached(AssaultLabels.FinishOrders);
                        player.AddAssault(missionId);
                        player.DelKeyItem(KeyItem.ImperialArmyIdTag);
                        player.AddKeyItem(t.AreaMap(assaultArea));
                        return;
                    }

                    reached(AssaultLabels.FinishOrdersRefused);
                    return;
                }

                // Player selected to purchase an item
                if (selectiontype == 2)
                {
                    int item = (int)((uint)option >> 14);
                    var choice = t.ShopChoice(assaultArea, item);
                    if (choice is { } c &&
                        player.AssaultPoint(assaultArea) >= c.Price &&
                        player.GiveItem(c.ItemId))
                    {
                        reached(AssaultLabels.FinishBuy);
                        player.DelAssaultPoint(assaultArea, c.Price);
                        return;
                    }

                    reached(AssaultLabels.FinishBuyRefused);
                    return;
                }
            }

            reached(AssaultLabels.FinishIgnored);
        }
    }
}
