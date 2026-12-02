// scripts/globals/assault/npc_handler.lua's Rytaal functions on C# (quest rework C5 O1), line for line:
// xi.assault.onRytaalTrigger and onRytaalEventFinish stay Lua globals whose bodies these are (AssaultOrdersPort, on the
// K1 seam, installs them while the Lua defines none), so Whitegate's Rytaal calls them unchanged; handleAssaultFinish
// and the tag stock helpers are the Lua file's locals. xi.assault.assaultOrders and xi.assault.hasOrders stay Lua
// (ruling D5; hasOrders is container.lua's) and are read through IAssaultTables. Each arm reports its coverage label
// (AssaultLabels) through reached.
using System;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults
{
    public static class Rytaal
    {
        // xi.assault.mission.NYZUL_ISLE_INVESTIGATION and xi.assault.mercenaryRank.SECOND_LIEUTENANT
        // (scripts/enum/assault.lua)
        public const int NyzulIsleInvestigation = 51, SecondLieutenant = 9;
        // the Lua's ID.text: Aht Urhgan Whitegate's, whichever zone the caller is in
        private static readonly ZoneText AssaultComplete = Text.AhtUrhganWhitegate.ASSAULT_COMPLETE;
        private static readonly ZoneText NyzulFail = Text.AhtUrhganWhitegate.NYZUL_FAIL;
        private static readonly ZoneText AssaultFailed = Text.AhtUrhganWhitegate.ASSAULT_FAILED;
        private static readonly ZoneText CannotIssueTag = Text.AhtUrhganWhitegate.CANNOT_ISSUE_TAG;

        private static void HandleAssaultFinish(IQuestContext q, IAssaultTables t, int currentAssault,
            Action<string> reached)
        {
            var player = q.Player;
            // Assault complete is set to 1 on assault or nyzul win
            if (player.CharVar("AssaultComplete") == 1)
            {
                reached(AssaultLabels.RytaalComplete);
                q.Text.MessageTextFromPlayer(AssaultComplete);
                player.CompleteAssault(currentAssault);
            }
            else if (currentAssault == NyzulIsleInvestigation)
            {
                reached(AssaultLabels.RytaalNyzulFail);
                q.Text.MessageTextFromPlayer(NyzulFail);
                player.DelAssault(currentAssault);
            }
            else
            {
                reached(AssaultLabels.RytaalFailed);
                q.Text.MessageTextFromPlayer(AssaultFailed);
                player.DelAssault(currentAssault);
            }

            for (int mapId = KeyItem.MapOfLeujaoamSanctum; mapId <= KeyItem.MapOfNyzulIsle; mapId++)
            {
                if (player.HasKeyItem(mapId))
                {
                    player.DelKeyItem(mapId);
                }
            }

            player.SetCharVar("AssaultComplete", 0);
            player.SetCharVar("AssaultFailed", 0);
            player.SetCharVar("assaultEntered", 0);
            player.SetCharVar("Assault_Armband", 0);

            foreach (int orders in t.AssaultOrders)
            {
                if (player.HasKeyItem(orders))
                {
                    player.DelKeyItem(orders);
                }
            }
        }

        // Max of 4 assault tags upon completion of all assaults and Second Lieutenant rank
        public static int GetMaxTagStock(IQuestPlayerView player)
        {
            if (player.MercenaryRank < SecondLieutenant)
            {
                return 3;
            }

            for (int missionID = 1; missionID <= NyzulIsleInvestigation; missionID++)
            {
                if (!player.HasCompletedAssault(missionID))
                {
                    return 3;
                }
            }

            return 4;
        }

        private static int InitializeTagStock(IQuestPlayer player, int maxTagStock, Action<string> reached)
        {
            int tagStock = player.Currency("id_tags");
            // Time when the player last drew a tag from a full stock; 0 if no timer is running
            int tagDrawTime = player.CharVar("tagDrawTime");

            if (tagStock == 0 && tagDrawTime == 0 && player.CharVar("tagStockInitialized") == 0)
            {
                reached(AssaultLabels.TagsInit);
                player.SetCurrency("id_tags", maxTagStock);
                player.SetCharVar("tagStockInitialized", 1);
                return maxTagStock;
            }

            return tagStock;
        }

        private static int ApplyMaxStockBonus(IQuestPlayer player, int maxTagStock, int tagStock)
        {
            // Player obtains a one time extra assault tag when first completing all assault missions
            if (maxTagStock == 4 && player.CharVar("assaultMaxStockGranted") == 0)
            {
                tagStock = Math.Min(maxTagStock, tagStock + 1);
                player.SetCurrency("id_tags", tagStock);
                player.SetCharVar("assaultMaxStockGranted", 1);
            }

            return tagStock;
        }

        private static (int TagStock, int AllTagsTimeCS) ReplenishFromTimer(IQuestPlayer player, int tagStock,
            int maxTagStock, int idTagPeriod, Action<string> reached)
        {
            int tagDrawTime = player.CharVar("tagDrawTime");

            // Award one tag per elapsed restock period since the last full tag draw
            if (tagDrawTime > 0 && tagStock < maxTagStock)
            {
                long periodsElapsed = (long)Math.Floor((double)((long)player.SystemTime - tagDrawTime) / idTagPeriod);
                if (periodsElapsed > 0)
                {
                    reached(AssaultLabels.TagsRefill);
                    int periodsToApply = (int)Math.Min(periodsElapsed, maxTagStock - tagStock);
                    tagStock = tagStock + periodsToApply;

                    // Stop the timer when stock reaches the cap
                    if (tagStock >= maxTagStock)
                    {
                        tagDrawTime = 0;
                    }
                    else
                    {
                        tagDrawTime = tagDrawTime + periodsToApply * idTagPeriod;
                    }

                    player.SetCurrency("id_tags", tagStock);
                    player.SetCharVar("tagDrawTime", tagDrawTime);
                }
            }
            else if (tagDrawTime > 0 && tagStock == maxTagStock)
            {
                reached(AssaultLabels.TagsStop);
                tagDrawTime = 0;
                player.SetCharVar("tagDrawTime", 0);
            }

            // Timestamp passed to event to display the restock timer
            int allTagsTimeCS = tagDrawTime > 0 ? tagDrawTime - Time.VanadielEpoch : 0;

            return (tagStock, allTagsTimeCS);
        }

        private static (int TagStock, int AllTagsTimeCS) CalculateTags(IQuestPlayer player, Action<string> reached)
        {
            // Restock is 1 tag per day, or 1 tag per 10 minutes with Rhapsody in Azure equipped
            int idTagPeriod = player.HasKeyItem(KeyItem.RhapsodyInAzure) ? 600 : 86400;
            int maxTagStock = GetMaxTagStock(player);
            int tagStock = InitializeTagStock(player, maxTagStock, reached);
            tagStock = ApplyMaxStockBonus(player, maxTagStock, tagStock);

            return ReplenishFromTimer(player, tagStock, maxTagStock, idTagPeriod, reached);
        }

        // xi.assault.onRytaalTrigger(player, npc)
        public static void OnRytaalTrigger(IQuestContext q, IAssaultTables t, Action<string> reached)
        {
            var player = q.Player;
            int currentAssault = player.CurrentAssault;

            // Player isn't high enough level or hasn't progressed far enough in TOAU to access Assaults
            if (player.MainLevel < 50 || player.CurrentMission(MissionLog.Toau) <= Mission.Toau.ImmortalSentries)
            {
                reached(AssaultLabels.RytaalLocked);
                player.StartEvent(270);

                return;
            }

            // Player has returned from an assault, handle completion
            if (currentAssault != 0 &&
                (player.CharVar("assaultEntered") != 0 ||
                 player.CharVar("AssaultComplete") == 1 ||
                 player.CharVar("AssaultFailed") == 1))
            {
                HandleAssaultFinish(q, t, currentAssault, reached);

                return;
            }

            // Player has not started an assault, give them a tag
            var (tagStock, allTagsTimeCS) = CalculateTags(player, reached);
            int tagsAvail = tagStock > 0 ? 1 : 0;
            int haveimperialIDtag = player.HasKeyItem(KeyItem.ImperialArmyIdTag) ? 1 : 0;
            reached(AssaultLabels.RytaalTags);
            player.StartEvent(268, 2, tagStock, currentAssault, haveimperialIDtag, allTagsTimeCS, tagsAvail);
        }

        // xi.assault.onRytaalEventFinish(player, csid, option, npc)
        public static void OnRytaalEventFinish(IQuestContext q, IAssaultTables t, Action<string> reached)
        {
            // Early return if not assault tag related event
            if (q.Csid != 268)
            {
                reached(AssaultLabels.RytaalFinishIgnored);
                return;
            }

            var player = q.Player;
            int option = q.Option;
            // Player selected to obtain a new tag
            if (option == 1 && !player.HasKeyItem(KeyItem.ImperialArmyIdTag))
            {
                int tagStock = player.Currency("id_tags");
                if (tagStock == 0)
                {
                    reached(AssaultLabels.RytaalTagNone);
                    return;
                }

                if (player.CurrentAssault != 0)
                {
                    reached(AssaultLabels.RytaalTagBusy);
                    q.Text.Special(CannotIssueTag, KeyItem.ImperialArmyIdTag);

                    return;
                }

                reached(AssaultLabels.RytaalTag);
                player.GiveKeyItem(KeyItem.ImperialArmyIdTag);
                player.SetCharVar("tagStockInitialized", 1);

                // Start the replenishment timer only when taking from a full stock
                if (tagStock == GetMaxTagStock(player))
                {
                    player.SetCharVar("tagDrawTime", player.SystemTime);
                }

                player.SetCurrency("id_tags", tagStock - 1);
            }
            // Player selected selected to end an assault
            else if (option == 2 && t.HasOrders() && !player.HasKeyItem(KeyItem.ImperialArmyIdTag))
            {
                reached(AssaultLabels.RytaalEnd);
                int currentAssault = player.CurrentAssault;
                foreach (int orders in t.AssaultOrders)
                {
                    if (player.HasKeyItem(orders))
                    {
                        player.DelKeyItem(orders);
                    }
                }

                player.GiveKeyItem(KeyItem.ImperialArmyIdTag);
                player.DelAssault(currentAssault);
            }
            else
            {
                reached(AssaultLabels.RytaalFinishRefused);
            }
        }
    }
}
