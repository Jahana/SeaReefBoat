// Quest rework C5 CO2 (campaign-world): the world server's campaign tunables. New behaviour from first principles
// (C5 design D4; there is no Lua or C++ to port), modelled on DailyTallySettings and XI.Zone.CampaignSettings.
//
// The settings principle (C5 campaign-ops design section 0, user ruling 2026-11-22): every knob is a server setting
// whose default is retail's value where a RetailTap capture shows it ([R]), the shape the captures imply ([W]), or a
// reconstruction with no direct evidence ([A]). Lanes do not edit settings/, so the defaults live here under the names
// of their keys; From(Settings) overrides a default only when the key is present (Settings.Load reads main.<KEY>).
//
// This is the world-side record (XI.World). It is distinct from XI.Zone.CampaignSettings, which holds only the map
// side's 0x071 half-13 delay. Only the keys CO2 uses are defined here; later increments add their own.

using XI.Common;

namespace XI.World
{
    public sealed class CampaignWorldSettings
    {
        // --- the weekly tally (R8 fixes the day and the bulk change; the exact time is [W], ruled Monday 00:00 JST) ---

        // main.CAMPAIGN_TALLY_WEEKDAY: the JST weekday the tally runs on (0 Sunday .. 6 Saturday). [W] R8: both tallies
        // fell on a Monday (00:00 JST); 1 is Monday.
        public int TallyWeekday = 1;
        // main.CAMPAIGN_TALLY_HOUR: the JST hour the tally runs at (0-23). [W] R8: 00:00-00:05 JST Monday.
        public int TallyHour = 0;

        // --- the battle scheduler (R4) ---

        // main.CAMPAIGN_BATTLES_PER_DAY_MIN / _MAX: how many battles a frontline region starts in a day. [R] R4:
        // 14-25 starts per frontline region over 10 days, about 1.4-2.5 a day.
        public double BattlesPerDayMin = 1.4;
        public double BattlesPerDayMax = 2.5;
        // main.CAMPAIGN_RARE_BATTLE_FACTOR: the multiplier on the battle-start rate for r23 (Baileys) and r24 (Keep),
        // the two Castle Zvahl approach regions. [R] R4 says battles are set there only "rarely" (no retail rate was
        // captured); [A] the 0.25 value. (r25 never gets a battle at all -- CampaignRegions.CanBattle, not this knob.)
        public double RareBattleFactor = 0.25;
        // main.CAMPAIGN_BATTLE_MINUTES_MEDIAN / _MIN / _MAX: a battle's length. [R] R4: 1.5-115 min, median 28 (the
        // capture is zone-in sampled, so the lengths are fuzzy). CO2 draws a length uniformly over [min, max]; the
        // median is the fallback when no rng is given. The distribution's true shape is unknown ([A]).
        public double BattleMinutesMedian = 28;
        public double BattleMinutesMin = 1.5;
        public double BattleMinutesMax = 115;

        // main.CAMPAIGN_PHANTOM_BATTLES: when a battle region has no players, it runs as state only (the flag is set,
        // fortifications fall, the outcome is drawn when it ends). [A] ruled: in CO2 every battle is phantom; the live
        // battle is CO3. Default true.
        public bool PhantomBattles = true;

        // main.CAMPAIGN_LIVE_BATTLE_TIMEOUT_MS: the liveness net for a live battle (CO3). When a map claims a battle
        // Live (M2W_BattleResolved(Live)) the world yields its phantom timer to that map's real fight; if the map then
        // crashes or empties without ever reporting an outcome, this is how long the world waits before force-ending
        // the battle as a beastman win (a stalled fight favours the holding beastmen) so the flag cannot hang. [A]:
        // no capture -- it is a safety net, set well past the captured ~11 min and the 115-min scheduler max. 2 h.
        public long LiveBattleTimeoutMs = 7_200_000;

        // --- caps (R7, R9) ---

        // main.CAMPAIGN_HEROISM_CAP: heroism's ceiling. [R] R7: 0-200.
        public int HeroismCap = 200;
        // main.CAMPAIGN_INFLUENCE_CAP: an influence byte's ceiling. [R] R9 / the map side's CampaignHandler cap: 0-250.
        public int InfluenceCap = 250;

        // --- battle outcome amounts (Q5, all [A]: the captures show only the direction, R5-R7) ---

        // main.CAMPAIGN_BATTLE_WIN_HEROISM: heroism an allied win adds. [A] Q5.
        public int BattleWinHeroism = 1;
        // main.CAMPAIGN_BATTLE_WIN_INFLUENCE: influence an allied win adds to the region's nation. [A] Q5.
        public int BattleWinInfluence = 10;
        // main.CAMPAIGN_BATTLE_LOSS_FORTIFICATIONS_PCT: the percent of fortifications a loss costs. [A] Q5.
        public int BattleLossFortificationsPct = 20;
        // main.CAMPAIGN_BATTLE_LOSS_INFLUENCE: influence a loss adds to the beastmen. [A] Q5.
        public int BattleLossInfluence = 10;

        // --- the tie and the drift ([A]) ---

        // main.CAMPAIGN_TIE_KEEPS_OWNER: at the tally, a region with no single highest influence keeps its owner
        // (Q3 (a), the ruled option); false sends a tie to the beastmen (Q3 (b)). [A]: no capture has shown a tie.
        public bool TieKeepsOwner = true;

        // main.CAMPAIGN_ARMY_DRIFT_STEP: how far an army's standing (reconnaissance / morale / prosperity) drifts a
        // day. [A] R11: the captures show the values drift, but not the rule. 0 is a no-op placeholder; CO2 does not
        // drift. A later increment gives it a real rule.
        public int ArmyDriftStep = 0;

        // main.CAMPAIGN_TALLY_MESSAGE: whether chars in the Past zones are told "Campaign results tallied." at the
        // tally. [A] design line 171 ("who gets the message"); R14 captured no campaign message. Retail intent is to
        // show it, so the default is true, but the map side resolves the text by name and no-ops when it is absent
        // (it is, today), so this cannot misfire; a later increment pins the text and the packet.
        public bool TallyMessage = true;

        public static CampaignWorldSettings From(Settings s)
        {
            var d = new CampaignWorldSettings();
            if (s == null) return d;
            d.TallyWeekday = s.GetInt("main.CAMPAIGN_TALLY_WEEKDAY", d.TallyWeekday);
            d.TallyHour = s.GetInt("main.CAMPAIGN_TALLY_HOUR", d.TallyHour);
            d.BattlesPerDayMin = s.GetDouble("main.CAMPAIGN_BATTLES_PER_DAY_MIN", d.BattlesPerDayMin);
            d.BattlesPerDayMax = s.GetDouble("main.CAMPAIGN_BATTLES_PER_DAY_MAX", d.BattlesPerDayMax);
            d.RareBattleFactor = s.GetDouble("main.CAMPAIGN_RARE_BATTLE_FACTOR", d.RareBattleFactor);
            d.BattleMinutesMedian = s.GetDouble("main.CAMPAIGN_BATTLE_MINUTES_MEDIAN", d.BattleMinutesMedian);
            d.BattleMinutesMin = s.GetDouble("main.CAMPAIGN_BATTLE_MINUTES_MIN", d.BattleMinutesMin);
            d.BattleMinutesMax = s.GetDouble("main.CAMPAIGN_BATTLE_MINUTES_MAX", d.BattleMinutesMax);
            d.PhantomBattles = s.GetBool("main.CAMPAIGN_PHANTOM_BATTLES", d.PhantomBattles);
            d.LiveBattleTimeoutMs = s.GetInt("main.CAMPAIGN_LIVE_BATTLE_TIMEOUT_MS", (int)d.LiveBattleTimeoutMs);
            d.HeroismCap = s.GetInt("main.CAMPAIGN_HEROISM_CAP", d.HeroismCap);
            d.InfluenceCap = s.GetInt("main.CAMPAIGN_INFLUENCE_CAP", d.InfluenceCap);
            d.BattleWinHeroism = s.GetInt("main.CAMPAIGN_BATTLE_WIN_HEROISM", d.BattleWinHeroism);
            d.BattleWinInfluence = s.GetInt("main.CAMPAIGN_BATTLE_WIN_INFLUENCE", d.BattleWinInfluence);
            d.BattleLossFortificationsPct = s.GetInt("main.CAMPAIGN_BATTLE_LOSS_FORTIFICATIONS_PCT", d.BattleLossFortificationsPct);
            d.BattleLossInfluence = s.GetInt("main.CAMPAIGN_BATTLE_LOSS_INFLUENCE", d.BattleLossInfluence);
            d.TieKeepsOwner = s.GetBool("main.CAMPAIGN_TIE_KEEPS_OWNER", d.TieKeepsOwner);
            d.ArmyDriftStep = s.GetInt("main.CAMPAIGN_ARMY_DRIFT_STEP", d.ArmyDriftStep);
            d.TallyMessage = s.GetBool("main.CAMPAIGN_TALLY_MESSAGE", d.TallyMessage);
            return d;
        }
    }
}
