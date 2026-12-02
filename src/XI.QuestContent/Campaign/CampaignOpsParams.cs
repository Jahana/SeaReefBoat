// Quest rework C5 CO5 (campaign-ops-core): the tunables of Campaign Ops as a plain record, so the pure engine
// (CampaignOpCredits / CampaignOpUnlock) and the port bodies take one value and the fake checks build it directly.
// XI.Zone's CampaignSettings fills it from the server settings (CampaignSettings.OpsParams); QuestContent does not
// depend on XI.Zone. Every field's default is retail's / the wiki's value (C5-campaign-ops-design section 0, 5.1):
// the one [R] number is the bank cap 7 (0x113 op_credits = 7 and Rasdinice cs 307 num0 = 7 in the 2026-11-23 capture).
namespace XI.QuestContent.Campaign
{
    public readonly record struct CampaignOpsParams(
        int CreditPeriodSec,          // 86400: one credit earned per 24 Earth hours (Q10 (b), ruled)          [W]/ruled
        int CreditPeriodRhapsodySec,  // 600:   " every 10 Earth minutes with Rhapsody in Mauve (ki 2889)       [W]/ruled
        int CreditBank,               // 7:     the ops NPC banks this many beyond the one the player holds      [R]
        int UnlockClears,             // 16:    "x16" -- clears of the previous tier that unlock the next        [W]
        int MinExpLevel)              // 10:    a char under this level is paid notes but no EXP                 [W]
    {
        // the retail / [W] defaults, asserted by the fake checks and used where no Settings object is in hand (the value
        // a port body reads when the host provides no ICampaignOpsParams facet).
        public static CampaignOpsParams Defaults => new CampaignOpsParams(
            CreditPeriodSec: 86400,
            CreditPeriodRhapsodySec: 600,
            CreditBank: 7,
            UnlockClears: 16,
            MinExpLevel: 10);
    }

    // the host facet (ILuaGlobalCall.Facet, quest rework C5 O1/CO4 pattern) that gives the Campaign Ops port its
    // tunables: XI.Zone fills it from CampaignSettings, the fake from a test record. A port body that cannot reach a
    // host with one falls back to CampaignOpsParams.Defaults.
    public interface ICampaignOpsParams
    {
        CampaignOpsParams Params { get; }
    }
}
