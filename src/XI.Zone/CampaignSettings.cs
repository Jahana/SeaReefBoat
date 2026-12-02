// The Crystal War campaign's tunables (quest rework C5, the settings principle of the campaign-ops design section 0,
// user ruling 2026-11-22): every one is a server setting whose default is retail's value, [R] where a RetailTap capture
// shows it, else [W]. Lanes do not edit settings/, so the defaults live here under the names of their keys. An operator
// changes one by adding the key to a settings file that Settings.Load reads: settings/main.lua (the local file, read
// after settings/default/*.lua unless XI_SETTINGS_DEFAULTS_ONLY=1), inside its xi.settings.main block (`<NAME> = 500,`)
// or as a line `xi.settings.main.<NAME> = 500`; a key read from any file counts, whether settings/default has it or
// not. The XI_MAIN_<NAME> environment variable overrides only a key some file already sets
// (Settings.ApplyEnvironment), so it does nothing until the key is in settings/default/main.lua or settings/main.lua.

using XI.Common;

namespace XI.Zone
{
    public sealed class CampaignSettings
    {
        // main.CAMPAIGN_0071_HALF13_DELAY_MS: how long after a 0x05A REQCONQUEST the campaign map's second half
        // (regions 13-25) follows the first. [R] R1: 0-3 s in the captures of 2026-11-12..22, 1 s in 226 of 356
        // pairs (the capture clock counts whole seconds). 0 sends it at once, after the colonization packet.
        public int Half13DelayMs = 1000;

        // main.CAMPAIGN_LIVE_BATTLES: whether a map runs a battle live (real mobs, waves, forts) when the world flags
        // one on a Past zone this process serves that has players in it (quest rework C5 CO3). Off = every battle stays
        // phantom (CO2 behaviour: the world simulates the outcome). [A]: retail ran live battles, so the default is on.
        public bool LiveBattles = true;

        // The Allied Campaign (quest rework C5 CO4) tunables: the battle-end evaluation pay, the medal seal / evaluation
        // cadence, and realignment. Defaults are retail / [W] (CO4-design section 1); the 0.5 notes ratio is [R]-locked
        // (122 = floor(245 * 0.5) in the 2026-11-23 capture), carried as a per-mille int.
        public int TagNotesPermille = 500;
        public int TagExpCapBase = 600;
        public int TagExpCapPerRank = 100;
        public int TagScoreDivisor = 10;
        public int TagEnhancingWeight = 10;
        public int EvalHours = 120;
        public int EvalHoursRhapsody = 1;
        public int MedalValidDays = 30;
        public int PromotionPoints = 10000;
        public int RealignNotes = 300;
        public int DemotionWotgFloor = 0;

        // Campaign Ops (quest rework C5 CO5) tunables (campaign-ops-design section 0). Credits accrue lazily: one per
        // CreditPeriodSec (24 Earth hours), or per CreditPeriodRhapsodySec (10 min) while the char holds Rhapsody in
        // Mauve. The player holds one and the ops NPC banks CreditBank (7) [R]. An op unlocks after UnlockClears (16)
        // clears of its gate op, and under MinExpLevel (10) an op pays no EXP. Defaults are retail / [W].
        public int OpsCreditPeriodSec = 86400;
        public int OpsCreditPeriodRhapsodySec = 600;
        public int OpsCreditBank = 7;
        public int OpsUnlockClears = 16;
        public int OpsMinExpLevel = 10;

        public static CampaignSettings From(Settings s)
        {
            var d = new CampaignSettings();
            if (s == null) return d;
            d.Half13DelayMs = s.GetInt("main.CAMPAIGN_0071_HALF13_DELAY_MS", d.Half13DelayMs);
            d.LiveBattles = s.GetBool("main.CAMPAIGN_LIVE_BATTLES", d.LiveBattles);
            d.TagNotesPermille = s.GetInt("main.CAMPAIGN_TAG_NOTES_PERMILLE", d.TagNotesPermille);
            d.TagExpCapBase = s.GetInt("main.CAMPAIGN_TAG_EXP_CAP_BASE", d.TagExpCapBase);
            d.TagExpCapPerRank = s.GetInt("main.CAMPAIGN_TAG_EXP_CAP_PER_RANK", d.TagExpCapPerRank);
            d.TagScoreDivisor = s.GetInt("main.CAMPAIGN_TAG_SCORE_DIVISOR", d.TagScoreDivisor);
            d.TagEnhancingWeight = s.GetInt("main.CAMPAIGN_TAG_ENHANCING_WEIGHT", d.TagEnhancingWeight);
            d.EvalHours = s.GetInt("main.CAMPAIGN_EVAL_HOURS", d.EvalHours);
            d.EvalHoursRhapsody = s.GetInt("main.CAMPAIGN_EVAL_HOURS_RHAPSODY", d.EvalHoursRhapsody);
            d.MedalValidDays = s.GetInt("main.CAMPAIGN_MEDAL_VALID_DAYS", d.MedalValidDays);
            d.PromotionPoints = s.GetInt("main.CAMPAIGN_PROMOTION_POINTS", d.PromotionPoints);
            d.RealignNotes = s.GetInt("main.CAMPAIGN_REALIGN_NOTES", d.RealignNotes);
            d.DemotionWotgFloor = s.GetInt("main.CAMPAIGN_DEMOTION_WOTG_FLOOR", d.DemotionWotgFloor);
            d.OpsCreditPeriodSec = s.GetInt("main.CAMPAIGN_OPS_CREDIT_PERIOD", d.OpsCreditPeriodSec);
            d.OpsCreditPeriodRhapsodySec = s.GetInt("main.CAMPAIGN_OPS_CREDIT_PERIOD_RHAPSODY", d.OpsCreditPeriodRhapsodySec);
            d.OpsCreditBank = s.GetInt("main.CAMPAIGN_OPS_CREDIT_BANK", d.OpsCreditBank);
            d.OpsUnlockClears = s.GetInt("main.CAMPAIGN_OPS_UNLOCK_CLEARS", d.OpsUnlockClears);
            d.OpsMinExpLevel = s.GetInt("main.CAMPAIGN_OPS_MIN_EXP_LEVEL", d.OpsMinExpLevel);
            return d;
        }

        // the Allied Campaign tunables as the QuestContent engine's plain record (CampaignEvaluation / CampaignMedalRules
        // / CampaignAllegianceRules take this; the port bodies read it through the zone's settings)
        public XI.QuestContent.Campaign.CampaignAlliedParams AlliedParams() =>
            new XI.QuestContent.Campaign.CampaignAlliedParams(
                TagNotesPermille: TagNotesPermille,
                TagExpCapBase: TagExpCapBase,
                TagExpCapPerRank: TagExpCapPerRank,
                TagScoreDivisor: TagScoreDivisor,
                TagEnhancingWeight: TagEnhancingWeight,
                EvalHours: EvalHours,
                EvalHoursRhapsody: EvalHoursRhapsody,
                MedalValidDays: MedalValidDays,
                PromotionPoints: PromotionPoints,
                RealignNotes: RealignNotes,
                DemotionWotgFloor: DemotionWotgFloor);

        // the Campaign Ops tunables as the QuestContent engine's plain record (CampaignOpCredits / CampaignOpUnlock /
        // CampaignOpTable take this; the live ops host reads it through the zone's settings).
        public XI.QuestContent.Campaign.CampaignOpsParams OpsParams() =>
            new XI.QuestContent.Campaign.CampaignOpsParams(
                CreditPeriodSec: OpsCreditPeriodSec,
                CreditPeriodRhapsodySec: OpsCreditPeriodRhapsodySec,
                CreditBank: OpsCreditBank,
                UnlockClears: OpsUnlockClears,
                MinExpLevel: OpsMinExpLevel);
    }
}
