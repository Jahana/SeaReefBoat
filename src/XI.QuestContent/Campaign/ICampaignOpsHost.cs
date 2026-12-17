// Quest rework C5 CO5 (campaign-ops-core): the host seam the Campaign Ops engine runs over. It is self-contained (the
// engine takes only this, so the fake checks drive every branch with one fake host, and CO6 wires a live host when the
// ops NPC dialogue lands with the Q8 capture). XI.Zone's live host will read the char's CampaignLog, Campaign state and
// char_campaign_ops, store the credits in char vars, and push the 0x056 pages (see SetCurrentOp below). QuestContent
// does not depend on XI.Zone, so everything the engine needs is behind this interface.
namespace XI.QuestContent.Campaign
{
    public interface ICampaignOpsHost
    {
        // the ops tunables (CampaignSettings.OpsParams live; a test record in the fake)
        CampaignOpsParams Params { get; }

        // the char's Campaign allegiance as a nation (the caller only reaches the ops NPC when enlisted); Q11 (a) ties
        // ops to this nation
        CampaignNation Nation { get; }
        // the char's main level, for the under-level-10 no-EXP rule (design 5.2 "Level")
        int CharLevel { get; }
        // GetSystemTime(), Earth seconds, for the lazy credit accrual
        long NowUnix { get; }
        // whether the char holds Rhapsody in Mauve (key item 2889): the 10-minute credit period
        bool HasRhapsody { get; }

        // the credit store (design 5.1): the count held+banked and the epoch the next credit is due. The live host keeps
        // these in char vars; the engine resolves them lazily and writes them back through SetCredits.
        int StoredCredits { get; }
        long StoredCreditEpoch { get; }
        void SetCredits(int credits, long epoch);

        // who controls a region now, for the unlock predicates (design 5.2); the live host maps the 0x071 owner (army+1)
        // down to a CampaignController
        CampaignController ControllerOf(int region);

        // the nation's server-wide all-time clears of an op (Q12 (a)) and this char's own clears, by the op's stable key;
        // AddCharClear records one clear at a report. The live host keys char_campaign_ops by the op's mission-log id, so
        // an op with an undecoded id has no rows and reads 0 (no op is playable until its id is decoded).
        int ServerWideClears(string opKey);
        int CharClears(string opKey);
        void AddCharClear(string opKey);

        // mission log 8 (design 5.4): the current op (d[7] of the ToAU offer page) and a completion flag. The setters
        // write the char's CampaignLog and push the 0x056 page (port 0x80 for the current op; the op's completion half,
        // 0x30 or 0x38, at every report, a repeat clear's too): at once, so a report made as its cs 310 starts sends them
        // right after the event's 0x034 as retail; inside an event's finish (accept, abandon) they wait for its release
        // through SendPartialMissionLog, a completion there both halves (no caller: the report is made at the start).
        int CurrentOp { get; }
        void SetCurrentOp(int opId);
        bool OpCompleted(int opId);
        void SetOpCompleted(int opId);

        // an op's EXP pay (the Quartermaster hand-in, an instanced op's report): as player:addExp, but its line a 0x029
        // (messageBasic), as retail sends every captured campaign pay's (10 of 10, limit points: msg 371)
        void PayExp(int exp);
    }
}
