// Quest rework C5 CO4 (campaign-allied): the tunables of the Allied Campaign as a plain record, so the pure engine
// (CampaignEvaluation / CampaignMedalRules / CampaignAllegianceRules) and the port bodies take one value and the fake
// checks build it directly. XI.Zone's CampaignSettings fills it from the server settings (CampaignSettings.AlliedParams);
// QuestContent does not depend on XI.Zone. Every field's default is retail's / the wiki's value (CO4-design section 1):
// the one [R]-locked number is the 0.5 notes ratio (122 = floor(245 * 0.5) in the 2026-11-23 capture), stored per-mille
// so a settings int carries it.
namespace XI.QuestContent.Campaign
{
    public readonly record struct CampaignAlliedParams(
        int TagNotesPermille,     // 500: notes = floor(exp * permille/1000 * festa * (1000+bonus)/1000)  [R]
        int TagExpCapBase,        // 600: exp cap = base + perRank * medalRank                             [W]/[A]
        int TagExpCapPerRank,     // 100                                                                   [W]/[A]
        int TagScoreDivisor,      // 10:  exp = min(floor(score / divisor), cap)                           [A]
        int TagEnhancingWeight,   // 10:  score = damage + healing + weight * enhancingCasts               [A]
        int EvalHours,            // 120: Earth hours between medal evaluations                            [W]
        int EvalHoursRhapsody,    // 1:   " with Rhapsody in Mauve (key item 2889)                         [W]
        int MedalValidDays,       // 30:  medal seal validity, Earth days                                  [R]
        int PromotionPoints,      // 10000: cumulative points per rank to promote                          [A]
        int RealignNotes,         // 300: notes to realign to a nation joined before                       [W]
        int DemotionWotgFloor)    // 0:   lowest rank a demotion may reach (0 = no floor; carry: WotG)     [A]
    {
        // the retail / [W] defaults, used where no Settings object is in hand (the fake checks assert these). Also the
        // value a port body reads when the host provides no IAlliedCampaignParams facet (the K1 seam with no campaign host)
        public static CampaignAlliedParams Defaults => new CampaignAlliedParams(
            TagNotesPermille: 500,
            TagExpCapBase: 600,
            TagExpCapPerRank: 100,
            TagScoreDivisor: 10,
            TagEnhancingWeight: 10,
            EvalHours: 120,
            EvalHoursRhapsody: 1,
            MedalValidDays: 30,
            PromotionPoints: 10000,
            RealignNotes: 300,
            DemotionWotgFloor: 0);
    }

    // the host facet (ILuaGlobalCall.Facet, quest rework C5 O1's pattern) that gives the Allied Campaign port its
    // tunables: XI.Zone fills it from CampaignSettings (the C# defaults + any settings override), the fake from a test
    // record. A port body that cannot reach a host with one falls back to CampaignAlliedParams.Defaults.
    public interface IAlliedCampaignParams
    {
        CampaignAlliedParams Params { get; }
    }
}
