// XI.Verify.Quests -- quest rework C5 CO4 (campaign-allied): the Allied Campaign the player sees, built on K1's Allied
// Sigil port (XI.QuestContent.Campaign.AlliedSigil's arbiter/eval functions, CampaignAlliedParams, CampaignEvaluation,
// CampaignMedalRules). New C# behaviour from first principles, so there is no Lua text to diff; instead every formula,
// knob and arm is checked over fakes: the pure engine directly (each boundary of each branch on its own, the one
// captured sample 245 EXP -> 122 notes, the floor that reads -1187 not -1186), and each ported global over a fake call
// whose Facet gives it test tunables -- every arm, and the values no golden trace shows (the eval cadence with and
// without Rhapsody, the promote/hold/demote thresholds, the WotG demotion floor).
using System;
using System.Collections.Generic;
using System.Linq;
using XI.QuestContent.Campaign;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    sealed class CO4Fake : QuestContextFake { }

    // a test tunables facet; a call with one returns it from Facet<IAlliedCampaignParams>, else Facet throws and the
    // port falls back to CampaignAlliedParams.Defaults (the K1 seam with no campaign host)
    sealed class CO4ParamsFacet : IAlliedCampaignParams
    {
        public CampaignAlliedParams Params { get; set; }
    }

    sealed class CO4Call : ILuaGlobalCall
    {
        private readonly CampaignAlliedParams? params_;
        public CO4Call(CO4Fake q, CampaignAlliedParams? p = null) { Fake = q; params_ = p; }
        public CO4Fake Fake { get; }
        public IQuestContext Q => Fake;
        public double? Number(int position) => null;
        public int ArgCount => 4;
        public List<string> Labels { get; } = new List<string>();
        public void Reached(string label) => Labels.Add(label);
        public T Facet<T>() where T : class =>
            params_ is CampaignAlliedParams p && typeof(T) == typeof(IAlliedCampaignParams)
                ? (T)(object)new CO4ParamsFacet { Params = p }
                : throw new InvalidOperationException("CO4Call: no host facet");
    }

    static CO4Fake CO4Char(ushort zone, int allegiance = 1, params int[] keyItems)
    {
        var f = new CO4Fake { Zone = zone, Allegiance = allegiance };
        foreach (int k in keyItems) f.KeyItems[k] = true;
        return f;
    }

    // a function's run over a fake (optionally with test tunables): the recorded calls, then the labels it reported
    static string CO4Run(Func<ILuaGlobalCall, object> fn, CO4Fake f, int csid = 0, int option = 0,
                         CampaignAlliedParams? p = null)
    {
        f.Csid = csid;
        f.Option = option;
        var c = new CO4Call(f, p);
        try
        {
            object r = fn(c);
            return string.Join(" ", f.Calls) + (r == null ? "" : $" -> {r}") + " | " + string.Join(",", c.Labels);
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}: {e.Message}";
        }
    }

    static readonly CampaignAlliedParams CO4P = CampaignAlliedParams.Defaults;

    internal static void RunC5CO4()
    {
        Console.WriteLine("\n== c5 co4: the Allied Campaign on C# ==");
        CO4Registration();
        CO4Params();
        CO4EvaluationEngine();
        CO4MedalRules();
        CO4Arbiter();
        CO4Eval();
    }

    static void CO4Registration()
    {
        // the four CO4 functions follow the sigil's four (indices 4-7), so SelfTestK1's port.Functions[1]/[2] stay the
        // sigil's
        Check("c5 co4: the CO4 functions, by Lua name",
              "xi.campaign.arbiterOnTrigger,xi.campaign.arbiterOnEventFinish,xi.campaign.evalOnTrigger," +
              "xi.campaign.evalOnEventFinish",
              string.Join(",", new AlliedSigil().Functions.Skip(4).Take(4).Select(f => f.Path)));
        Check("c5 co4: their shapes", "PlayerNpc,PlayerCsidOptionNpc,PlayerNpc,PlayerCsidOptionNpc",
              string.Join(",", new AlliedSigil().Functions.Skip(4).Take(4).Select(f => f.Shape)));
        Check("c5 co4: arbiterNpcInfo (Meriphataud [S], cs 457, nation 1)", "97:457:1",
              string.Join(",", AlliedSigil.ArbiterNpcInfo.OrderBy(z => z.Key)
                                   .Select(z => $"{z.Key}:{z.Value.BaseEvent}:{z.Value.Nation}")));
        Check("c5 co4: evalOfficialInfo (San d'Oria [S], menu 315, result 314, nation 1)", "80:315:314:1",
              string.Join(",", AlliedSigil.EvalOfficialInfo.OrderBy(z => z.Key)
                                   .Select(z => $"{z.Key}:{z.Value.MenuCsid}:{z.Value.ResultCsid}:{z.Value.Nation}")));
        string root = QuestsLuaRoot();
        Check("c5 co4: the repo root found", "True", (root != null).ToString());
        if (root == null) return;
        Check("c5 co4: xi.effect.ALLIED_TAGS", K1Enum(root, "effect.codegen.lua", "ALLIED_TAGS").ToString(),
              AlliedSigil.EffectAlliedTags.ToString());
        Check("c5 co4: the medals span 20 ranks (Bronze Ribbon .. Medal of Altana)", "20",
              CampaignMedalRules.MaxRank.ToString());
        Check("c5 co4: ki.RHAPSODY_IN_MAUVE", K1Enum(root, "key_item.codegen.lua", "RHAPSODY_IN_MAUVE").ToString(),
              AlliedSigil.RhapsodyInMauve.ToString());
    }

    static void CO4Params()
    {
        // every tunable's default is retail's / the wiki's value (CO4-design section 1)
        var p = CampaignAlliedParams.Defaults;
        Check("c5 co4: the tunable defaults are retail / wiki values",
              "notes/1000=500,expCapBase=600,expCapPerRank=100,scoreDiv=10,enhWeight=10,evalH=120,evalHRhap=1," +
              "validDays=30,promote=10000,realign=300,demoteFloor=0",
              $"notes/1000={p.TagNotesPermille},expCapBase={p.TagExpCapBase},expCapPerRank={p.TagExpCapPerRank}," +
              $"scoreDiv={p.TagScoreDivisor},enhWeight={p.TagEnhancingWeight},evalH={p.EvalHours}," +
              $"evalHRhap={p.EvalHoursRhapsody},validDays={p.MedalValidDays},promote={p.PromotionPoints}," +
              $"realign={p.RealignNotes},demoteFloor={p.DemotionWotgFloor}");
    }

    static void CO4EvaluationEngine()
    {
        var p = CO4P;
        CampaignEvaluation.Inputs In(long dmg, long heal, int casts, int rank, bool festa = false, int bonus = 0) =>
            new CampaignEvaluation.Inputs(dmg, heal, casts, rank, festa, bonus);

        Check("c5 co4: score = damage + healing + enhancingWeight * casts", "1000,1500,1530",
              $"{CampaignEvaluation.Score(In(1000, 0, 0, 0), p)}," +
              $"{CampaignEvaluation.Score(In(1000, 500, 0, 0), p)}," +
              $"{CampaignEvaluation.Score(In(1000, 500, 3, 0), p)}");
        Check("c5 co4: expCap = base + perRank * medalRank (ranks 0, 5, 20)", "600,1100,2600",
              $"{CampaignEvaluation.ExpCap(0, p)},{CampaignEvaluation.ExpCap(5, p)},{CampaignEvaluation.ExpCap(20, p)}");
        Check("c5 co4: exp = floor(score / 10), capped at the rank's expCap",
              "245,600,0",
              $"{CampaignEvaluation.Exp(In(2459, 0, 0, 0), p)}," +    // floor(2459/10)=245, under cap 600
              $"{CampaignEvaluation.Exp(In(100000, 0, 0, 0), p)}," +  // far over cap -> 600
              $"{CampaignEvaluation.Exp(In(-5, 0, 0, 0), p)}");       // negative score clamps to 0
        Check("c5 co4: a divisor <= 0 is treated as 1 (no divide-by-zero on a misconfig)", "600",
              CampaignEvaluation.Exp(In(600, 0, 0, 5),
                                     p with { TagScoreDivisor = 0 }).ToString());  // score 600 /1, cap 1100
        Check("c5 co4: notes = floor(exp * 0.5); the captured sample 245 EXP -> 122 notes", "122",
              CampaignEvaluation.Notes(245, false, 0, p).ToString());
        Check("c5 co4: notes: 0 exp -> 0; Festa doubles; a bonus% adds; a negative bonus clamps to 0",
              "0,245,123,122",
              $"{CampaignEvaluation.Notes(0, true, 100, p)}," +        // exp 0 -> 0
              $"{CampaignEvaluation.Notes(245, true, 0, p)}," +       // festa: floor(245*0.5*2)=245
              $"{CampaignEvaluation.Notes(245, false, 10, p)}," +     // +10%: floor(245*500*1010/1e6)=123
              $"{CampaignEvaluation.Notes(245, false, -50, p)}");     // negative bonus -> same as 0 -> 122
        var pay = CampaignEvaluation.Evaluate(In(2459, 0, 0, 0), p);
        Check("c5 co4: Evaluate pairs the exp and its notes (the captured 245 / 122)", "245/122",
              $"{pay.Exp}/{pay.Notes}");
    }

    static void CO4MedalRules()
    {
        var p = CO4P;
        const long day = 86400;
        Check("c5 co4: sealExpiry = now + validDays * 86400 (30 days)", (1_800_000_000L + 30 * day).ToString(),
              CampaignMedalRules.SealExpiry(1_800_000_000L, 30).ToString());
        // DaysLeft floors toward minus infinity, so the capture reads -1187 and not -1186 one second past the boundary
        Check("c5 co4: daysLeft: 0 at the seal, +1 a day out, -1 a second early, floors to -1187 not -1186",
              "0,1,-1,-1,-2,-1187",
              $"{CampaignMedalRules.DaysLeft(1000, 1000)}," +
              $"{CampaignMedalRules.DaysLeft(1000 + day, 1000)}," +
              $"{CampaignMedalRules.DaysLeft(1000 - 1, 1000)}," +
              $"{CampaignMedalRules.DaysLeft(1000 - day, 1000)}," +
              $"{CampaignMedalRules.DaysLeft(1000 - day - 1, 1000)}," +
              $"{CampaignMedalRules.DaysLeft(0, 1186 * day + 1)}");   // diff = -(1186*day+1) -> floor -1187
        Check("c5 co4: medalValid is now < sealEpoch (valid before, invalid at and after)", "True,False,False",
              $"{CampaignMedalRules.MedalValid(1000, 999)},{CampaignMedalRules.MedalValid(1000, 1000)}," +
              $"{CampaignMedalRules.MedalValid(1000, 1001)}");
        Check("c5 co4: evalDue is now >= evalEpoch; evalEpoch 0 (never evaluated) is due",
              "True,True,False,True",
              $"{CampaignMedalRules.EvalDue(1000, 1000)},{CampaignMedalRules.EvalDue(1000, 1001)}," +
              $"{CampaignMedalRules.EvalDue(1000, 999)},{CampaignMedalRules.EvalDue(0, 0)}");
        Check("c5 co4: nextEvalEpoch: now + 120 h, or + 1 h with Rhapsody in Mauve",
              $"{1000 + 120 * 3600},{1000 + 1 * 3600}",
              $"{CampaignMedalRules.NextEvalEpoch(1000, false, p)}," +
              $"{CampaignMedalRules.NextEvalEpoch(1000, true, p)}");
        // Evaluate: promote at points >= promotionPoints*(rank+1), demote at points < promotionPoints*rank (rank > 0 and
        // above the floor), else hold. threshold(rank r) = 10000 * r
        string Ev(int points, int rank, CampaignAlliedParams pp) =>
            CampaignMedalRules.Evaluate(points, rank, pp).ToString();
        Check("c5 co4: evaluate, rank 1: < 10000 Demote, 10000..19999 Hold, >= 20000 Promote",
              "Demote,Hold,Hold,Promote",
              $"{Ev(9999, 1, p)},{Ev(10000, 1, p)},{Ev(19999, 1, p)},{Ev(20000, 1, p)}");
        Check("c5 co4: evaluate, rank 0 never demotes (holds with no points); rank 20 (max) never promotes",
              "Hold,Promote,Hold",
              $"{Ev(0, 0, p)},{Ev(10000, 0, p)},{Ev(1_000_000, 20, p)}");
        Check("c5 co4: the WotG demotion floor holds a rank at or below it instead of demoting",
              "Hold,Demote",
              $"{Ev(0, 3, p with { DemotionWotgFloor = 3 })},{Ev(0, 4, p with { DemotionWotgFloor = 3 })}");
        Check("c5 co4: promotedMedal = 924 + rank, demotedMedal = 924 + rank - 1",
              $"{QC.KeyItem.BronzeRibbonOfService + 1},{QC.KeyItem.BronzeRibbonOfService}",
              $"{CampaignMedalRules.PromotedMedal(1)},{CampaignMedalRules.DemotedMedal(1)}");
        Check("c5 co4: pointsAfterPromotion subtracts one rank's worth, never below 0",
              "5000,0",
              $"{CampaignMedalRules.PointsAfterPromotion(25000, 1, p)}," +   // 25000 - 10000*2 = 5000
              $"{CampaignMedalRules.PointsAfterPromotion(20000, 2, p)}");    // 20000 - 10000*3 = -10000 -> 0
    }

    static void CO4Arbiter()
    {
        ushort m = QC.Zone.MeriphataudMountainsS;
        const int bronze = QC.KeyItem.BronzeRibbonOfService;
        var noTags = CO4Char(m, 1);
        noTags.CurrencyHeld[AlliedSigil.AlliedNotes] = 1234;
        Check("c5 co4: arbiterOnTrigger: cs 457, allegiance, num1 (rank | 0x10 when tagged), notes, 0,0,0,0,0",
              "Player.StartEvent(457,1,0,1234,0,0,0,0,0) | getMedalRank,trigger:arbiter",
              CO4Run(AlliedSigil.ArbiterOnTrigger, noTags));
        var tagged = CO4Char(m, 2, bronze);
        tagged.StatusEffects.Add(AlliedSigil.EffectAlliedTags);
        Check("c5 co4: ... a rank-1 char with Allied Tags on: num1 = 1 | 0x10 = 17",
              "Player.StartEvent(457,2,17,0,0,0,0,0,0) | getMedalRank,trigger:arbiter",
              CO4Run(AlliedSigil.ArbiterOnTrigger, tagged));
        // the finish arms
        Check("c5 co4: arbiterFinish, option 3: grants Allied Tags (effect 267) and the 0x036 message 7110",
              "Player.AddStatusEffect(267,0,0,0) Text.Special(#7110) | finish:arbiter:tags",
              CO4Run(AlliedSigil.ArbiterOnEventFinish, CO4Char(m, 1), 457, AlliedSigil.ArbiterOptionTags));
        var taggedAgain = CO4Char(m, 1, bronze);
        taggedAgain.StatusEffects.Add(AlliedSigil.EffectAlliedTags);
        Check("c5 co4: ... selecting tags again while already tagged re-grants (the capture allows it)",
              "Player.AddStatusEffect(267,0,0,0) Text.Special(#7110) | finish:arbiter:tags",
              CO4Run(AlliedSigil.ArbiterOnEventFinish, taggedAgain, 457, AlliedSigil.ArbiterOptionTags));
        Check("c5 co4: ... option 111 (union registration) is a recognised no-op carry",
              " | finish:arbiter:union",
              CO4Run(AlliedSigil.ArbiterOnEventFinish, CO4Char(m, 1), 457, AlliedSigil.ArbiterOptionUnion));
        Check("c5 co4: ... another option: nothing (finish:arbiter:other)", " | finish:arbiter:other",
              CO4Run(AlliedSigil.ArbiterOnEventFinish, CO4Char(m, 1), 457, 5));
        Check("c5 co4: ... cancel: nothing (the option part alone)", " | finish:none",
              CO4Run(AlliedSigil.ArbiterOnEventFinish, CO4Char(m, 1), 457, AlliedSigil.EventCancelledOption));
        Check("c5 co4: ... a different csid: nothing (the csid part alone)", " | finish:none",
              CO4Run(AlliedSigil.ArbiterOnEventFinish, CO4Char(m, 1), 999, AlliedSigil.ArbiterOptionTags));
    }

    static void CO4Eval()
    {
        ushort s = QC.Zone.SouthernSanDoriaS;
        const int bronze = QC.KeyItem.BronzeRibbonOfService, brass = QC.KeyItem.BrassRibbonOfService;
        const int rhapsody = AlliedSigil.RhapsodyInMauve;
        const long now = 1_800_000_000L;

        CO4Fake EvalChar(int rank, int points, int sealEpoch, int evalEpoch, bool rhap = false)
        {
            var f = CO4Char(s, 1, Enumerable.Range(bronze, rank).ToArray());
            f.Now = (int)now;
            f.CharVars[AlliedSigil.PointsVar] = points;
            f.CharVars[AlliedSigil.SealEpochVar] = sealEpoch;
            f.CharVars[AlliedSigil.EvalEpochVar] = evalEpoch;
            if (rhap) f.KeyItems[rhapsody] = true;
            return f;
        }

        // the menu (315): allegiance, rank, the 30-day validity the renewal offers, 1,0,0,0,1
        Check("c5 co4: evalOnTrigger: cs 315, allegiance, rank, validDays (30), 1,0,0,0,1",
              "Player.StartEvent(315,1,1,30,1,0,0,0,1) | trigger:eval,getMedalRank",
              CO4Run(AlliedSigil.EvalOnTrigger, EvalChar(1, 0, 0, 0)));
        // the menu's option 1 opens the result preview (314): the days left on the seal (here 1 day out)
        Check("c5 co4: evalFinish, menu option 1 -> result preview 314 with the seal's days left (+1)",
              "Player.StartEvent(314,1,1,1,1,0,0,0,1) | finish:eval:preview,getMedalRank",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 0, (int)(now + 86400), 0), 315, 1));
        Check("c5 co4: ... an expired seal shows a negative days-left in the preview",
              "Player.StartEvent(314,1,1,-1187,1,0,0,0,1) | finish:eval:preview,getMedalRank",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 0, (int)(now - (1186 * 86400 + 1)), 0), 315, 1));
        Check("c5 co4: ... the menu with another option: nothing (finish:eval:menu_other)", " | finish:eval:menu_other",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 0, 0, 0), 315, 0));
        Check("c5 co4: ... cancel at the menu: nothing", " | finish:none",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 0, 0, 0), 315, AlliedSigil.EventCancelledOption));
        Check("c5 co4: ... the result with another option or csid: nothing (finish:eval:result_other)",
              " | finish:eval:result_other; | finish:eval:result_other",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 0, 0, 0), 314, 0) + ";" +
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 0, 0, 0), 777, 1));

        // the result confirmed (314 option 1): gated on the cadence, then promote / hold / demote, then re-seal
        Check("c5 co4: result confirmed but the cadence not elapsed: nothing (finish:eval:too_soon)",
              " | finish:eval:too_soon",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 0, 0, (int)(now + 1)), 314, 1));
        // promote: rank 1 with 20000 points -> a new medal (925), points reduced by the rank's worth, both epochs reset
        Check("c5 co4: result, promote: adds the next medal, resets points, re-seals 30 d and sets the 120 h cadence",
              $"Player.AddKeyItem({brass}) Player.SetCharVar([campaign]points,0,0) " +
              $"Player.SetCharVar([campaign]sealEpoch,{now + 30 * 86400},0) " +
              $"Player.SetCharVar([campaign]evalEpoch,{now + 120 * 3600},0) | getMedalRank,finish:eval:promote",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 20000, 0, 0), 314, 1));
        // hold: rank 1 with 10000 points -> no medal change, re-seal only
        Check("c5 co4: result, hold: no medal change, re-seals and sets the cadence",
              $"Player.SetCharVar([campaign]sealEpoch,{now + 30 * 86400},0) " +
              $"Player.SetCharVar([campaign]evalEpoch,{now + 120 * 3600},0) | getMedalRank,finish:eval:hold",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 10000, 0, 0), 314, 1));
        // demote: rank 2 with 0 points -> removes the top medal (925), re-seal
        Check("c5 co4: result, demote: removes the top medal, re-seals and sets the cadence",
              $"Player.DelKeyItem({brass}) Player.SetCharVar([campaign]sealEpoch,{now + 30 * 86400},0) " +
              $"Player.SetCharVar([campaign]evalEpoch,{now + 120 * 3600},0) | getMedalRank,finish:eval:demote",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(2, 0, 0, 0), 314, 1));
        // Rhapsody in Mauve shortens the re-set cadence to 1 h
        Check("c5 co4: ... with Rhapsody in Mauve the cadence re-sets to 1 h",
              $"Player.SetCharVar([campaign]evalEpoch,{now + 1 * 3600},0)",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 10000, 0, 0, rhap: true), 314, 1)
                  .Split(' ').First(x => x.Contains("evalEpoch")));

        // the host facet delivers test tunables: a lower promotion threshold promotes where the default would hold
        var lowBar = CO4P with { PromotionPoints = 5000 };
        Check("c5 co4: the tunables come from the host facet: a 5000-point threshold promotes at 10000 (rank 1)",
              "getMedalRank,finish:eval:promote",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 10000, 0, 0), 314, 1, p: lowBar)
                  .Split('|').Last().Trim());
        // with no facet the port falls back to the defaults (10000 holds at rank 1), proving the Params() catch
        Check("c5 co4: with no host facet the port uses the retail defaults (10000 holds at rank 1)",
              "getMedalRank,finish:eval:hold",
              CO4Run(AlliedSigil.EvalOnEventFinish, EvalChar(1, 10000, 0, 0), 314, 1)
                  .Split('|').Last().Trim());
    }
}
