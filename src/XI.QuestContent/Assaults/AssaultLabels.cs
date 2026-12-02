// The coverage labels of the assault port (quest rework C5 O1, coverage key assault): one per arm of each C# global
// and of the tag helpers, fn:<the Lua function>:<arm>. Every flow assault.<topic> counts under the one key. The arms a
// trace cannot reach (the extravaganza cipher, the four-tag cap and its one-time bonus) have no label: offline checks
// pin them (tests/XI.Verify.Quests/C5O1.cs)
using System.Collections.Generic;

namespace XI.QuestContent.Assaults
{
    public static class AssaultLabels
    {
        public const string GiverMenu = "fn:onMissionGiverTrigger:menu";
        public const string GiverIneligible = "fn:onMissionGiverTrigger:ineligible";
        public const string UpdateShop = "fn:onMissionGiverUpdate:shop";
        public const string UpdateNoChoice = "fn:onMissionGiverUpdate:noChoice";
        public const string UpdateIgnored = "fn:onMissionGiverUpdate:ignored";
        public const string FinishOrders = "fn:onMissionGiverEventFinish:orders";
        public const string FinishOrdersRefused = "fn:onMissionGiverEventFinish:ordersRefused";
        public const string FinishBuy = "fn:onMissionGiverEventFinish:buy";
        public const string FinishBuyRefused = "fn:onMissionGiverEventFinish:buyRefused";
        public const string FinishIgnored = "fn:onMissionGiverEventFinish:ignored";
        public const string RytaalLocked = "fn:onRytaalTrigger:locked";
        public const string RytaalComplete = "fn:handleAssaultFinish:complete";
        public const string RytaalNyzulFail = "fn:handleAssaultFinish:nyzulFail";
        public const string RytaalFailed = "fn:handleAssaultFinish:failed";
        public const string RytaalTags = "fn:onRytaalTrigger:tags";
        public const string TagsInit = "fn:initializeTagStock:init";
        public const string TagsRefill = "fn:replenishFromTimer:refill";
        public const string TagsStop = "fn:replenishFromTimer:stop";
        public const string RytaalFinishIgnored = "fn:onRytaalEventFinish:ignored";
        public const string RytaalTag = "fn:onRytaalEventFinish:tag";
        public const string RytaalTagNone = "fn:onRytaalEventFinish:tagNone";
        public const string RytaalTagBusy = "fn:onRytaalEventFinish:tagBusy";
        public const string RytaalEnd = "fn:onRytaalEventFinish:end";
        public const string RytaalFinishRefused = "fn:onRytaalEventFinish:refused";

        // the labels the coverage gate demands, each reached by a trace or waived (the Nyzul failure by Sorrowful
        // Sage's Nyzul orders with NYZUL_ENABLED on, assault.rytaal#nyzul_fail)
        public static IReadOnlyList<string> CoverageLabels() => new[]
        {
            GiverMenu, GiverIneligible, UpdateShop, UpdateNoChoice, UpdateIgnored, FinishOrders, FinishOrdersRefused,
            FinishBuy, FinishBuyRefused, FinishIgnored, RytaalLocked, RytaalComplete, RytaalFailed, RytaalTags,
            TagsInit, TagsRefill, TagsStop, RytaalFinishIgnored, RytaalTag, RytaalTagNone, RytaalTagBusy, RytaalEnd,
            RytaalFinishRefused, RytaalNyzulFail,
        };
    }
}
