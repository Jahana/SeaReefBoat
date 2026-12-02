using System;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using XI.Script;
using XI.Zone;

// quest rework P7: an OnZoneOut handler's label (waivers) and the bridge's names for every handler kind, in the self-test
// (no database). The twins of probe.zone_out and probe.mob_death are gone: both probes replay against the ports
// (ElderlyPursuits.cs, KnockingOnForbiddenDoors.cs)
internal static partial class Program
{
    private static void SelfTestPlatformP7()
    {
        Console.WriteLine("quest rework P7 hooks");
        SelfTestP7ZoneOutLabel();
        SelfTestP7BattlefieldLabels();
        SelfTestB2WornWaiver();
    }

    // quest rework C3 B2 (the Q4 review's M1): a requiredItems:worn waiver fails where an entry NPC's trade is a C#
    // battlefield's (WornWaiverFailures), and holds where every one is a Lua battlefield's
    private static void SelfTestB2WornWaiver()
    {
        var worn = new Waiver("b.flow", 3, BattlefieldScript.LabelWorn, "r");
        var other = new Waiver("b.flow", 4, "group:1:allDeath", "r");
        ZoneHost.BattlefieldEntryOwner? Lua(int id) => new ZoneHost.BattlefieldEntryOwner(id, false);
        ZoneHost.BattlefieldEntryOwner? Cs(int id) => new ZoneHost.BattlefieldEntryOwner(id, true);
        string Run(Waiver[] waivers, params (string, ZoneHost.BattlefieldEntryOwner?)[] owners) =>
            string.Join("|", WornWaiverFailures(waivers, owners));
        Check("  c3 B2: a worn waiver where the entry NPC's trade is a Lua battlefield's (527: Qu'Bia's Awful " +
              "Autopsy until B5): holds", "", Run(new[] { worn, other }, ("BC_Entrance", Lua(527))));
        Check("  c3 B2: a worn waiver where the entry NPC's trade is a C# battlefield's (Balga's Beyond Infinity): " +
              "fails, the other waiver not named",
              "b.flow:3: waiver requiredItems:worn of a reachable arm: BC_Entrance's trade is the C# battlefield " +
              "116's (the C# framework's onEntryTrade checks this content's worn item there): take it with a flow",
              Run(new[] { worn, other }, ("BC_Entrance", Cs(116))));
        Check("  c3 B2: two entry NPCs, one of them a C# battlefield's: fails, naming that one",
              "b.flow:3: waiver requiredItems:worn of a reachable arm: _b's trade is the C# battlefield 7's (the C# " +
              "framework's onEntryTrade checks this content's worn item there): take it with a flow",
              Run(new[] { worn }, ("_a", Lua(6)), ("_b", Cs(7))));
        Check("  c3 B2: a C# battlefield's entry trade, an earlier content with the same orb and a worn message " +
              "(the C# loop returns at its worn check): holds", "",
              string.Join("|", WornWaiverFailures(new[] { worn }, new (string, ZoneHost.BattlefieldEntryOwner?)[]
                  { ("BC_Entrance", Cs(116)) }, 120)));
        Check("  c3 B2: an entry NPC no content's register took: holds", "",
              Run(new[] { worn }, ("BC_Entrance", null)));
        Check("  c3 B2: a C# battlefield's entry trade and no worn waiver: nothing", "",
              Run(new[] { other }, ("BC_Entrance", Cs(116))));
        Check("  c3 B2: no C# battlefield with the key (owners null): nothing", "",
              string.Join("|", WornWaiverFailures(new[] { worn }, null)));

        // the B2 review's nit 3: a requiredItems entry that is not a number gives no items (null), which never
        // matches, so two contents of such shapes do not shadow each other; flat lists compare as before
        using var l = new LuaState();
        l.DoString("b2_a = { requiredItems = { { 1, 2 }, wornMessage = 7 } }\n" +
                   "b2_b = { requiredItems = { { 3 }, wornMessage = 7 } }\n" +
                   "b2_c = { requiredItems = { 5, 6, wornMessage = 7 } }\n" +
                   "b2_d = { requiredItems = { 5, 6, wornMessage = 8 } }", "=b2");
        (int Id, string Items, bool Worn) Row(string global, int id)
        {
            l.GetGlobal(global);
            try
            {
                return ZoneHost.RequiredItemsWorn(l, l.Top, id);
            }
            finally
            {
                l.Pop(1);
            }
        }
        var order = new[] { Row("b2_a", 1), Row("b2_b", 2), Row("b2_c", 3), Row("b2_d", 4) };
        Check("  c3 B2: requiredItems rows: a nested entry gives no items, a flat list its ids",
              "1:(null):True 2:(null):True 3:5,6:True 4:5,6:True",
              string.Join(" ", order.Select(o => $"{o.Id}:{o.Items ?? "(null)"}:{o.Worn}")));
        Check("  c3 B2: two contents of nested shapes: no shadow; the second of two flat ones with the same items: " +
              "the first", "null 3",
              $"{ZoneHost.WornShadowIn(order, 2)?.ToString() ?? "null"} " +
              $"{ZoneHost.WornShadowIn(order, 4)?.ToString() ?? "null"}");
    }

    // a waiver may name a battlefield's group callback, exit NPC or essential group (group:<n>:<Callback>, exit:<Npc>,
    // essentialMobs:<n>), the three label kinds of BattlefieldScript.CoverageLabels the grammar takes; a malformed
    // one is refused
    private static void SelfTestP7BattlefieldLabels()
    {
        const string cs = "char zone=BastokMarkets pos=0,0,0\n" + "login\n";
        try
        {
            var f = Flow.Parse("uncovered: group:1:allDeath -- a\nuncovered: exit:Transcendental_Radiance -- b\n" +
                               "uncovered: essentialMobs:2 -- c\nuncovered: requiredItems:worn -- d\n" + cs, "w.flow",
                               "w", null);
            Check("  uncovered: group:<n>:<Callback>, exit:<Npc>, essentialMobs:<n>, requiredItems:worn (C3 Q4): " +
                  "battlefield labels",
                  "group:1:allDeath|exit:Transcendental_Radiance|essentialMobs:2|requiredItems:worn",
                  string.Join("|", f.Waivers.Select(w => w.Label)));
        }
        catch (FormatException e)
        {
            Fail("  uncovered: the battlefield labels", e.Message);
        }
        P5Refused("uncovered: group:0:allDeath (the groups count from 1) is no label",
                  "uncovered: group:0:allDeath -- x\n" + cs,
                  "t.flow:1: a handler label is <n>/<entity>/<trigger>: group:0:allDeath");
        P5Refused("uncovered: exit: with no NPC is no label", "uncovered: exit: -- x\n" + cs,
                  "t.flow:1: a handler label is <n>/<entity>/<trigger>: exit:");
        try
        {
            var f = Flow.Parse("uncovered: callback:deadBugbearReaction -- a\n" + cs, "w.flow", "w", null);
            Check("  uncovered: callback:<name> (C3 C3c): a battlefield's deferred callback",
                  "callback:deadBugbearReaction", string.Join("|", f.Waivers.Select(w => w.Label)));
        }
        catch (FormatException e)
        {
            Fail("  uncovered: a battlefield's callback label", e.Message);
        }
        P5Refused("uncovered: callback: with no name is no label", "uncovered: callback: -- x\n" + cs,
                  "t.flow:1: a handler label is <n>/<entity>/<trigger>: callback:");
        P5Refused("uncovered: requiredItems:wear (the content's own onBattlefieldEnter reaches it) is no label",
                  "uncovered: requiredItems:wear -- x\n" + cs,
                  "t.flow:1: a handler label is <n>/<entity>/<trigger>: requiredItems:wear");
    }

    // a waiver may name an onZoneOut handler (its label n/-/onZoneOut); the bridge labels it so, and names every handler kind
    // (a kind with no lookup key is refused, not put under a key the lookup never reads)
    private static void SelfTestP7ZoneOutLabel()
    {
        try
        {
            var f = Flow.Parse("uncovered: 2/-/onZoneOut -- never left at Prog 2\nuncovered: 2/-/onZoneOut@CarpentersLanding -- likewise\n" +
                               "char zone=BastokMarkets pos=0,0,0\nlogin\n", "w.flow", "w", null);
            Check("  uncovered: <n>/-/onZoneOut[@<Zone>]: a handler label", "2/-/onZoneOut|2/-/onZoneOut@CarpentersLanding",
                  string.Join("|", f.Waivers.Select(w => w.Label)));
        }
        catch (FormatException e)
        {
            Fail("  uncovered: <n>/-/onZoneOut", e.Message);
        }
        P5Refused("uncovered: an onZoneOut with an id is no label", "uncovered: 2/-/onZoneOut:1 -- x\nchar zone=BastokMarkets pos=0,0,0\nlogin\n",
                  "t.flow:1: a handler label is <n>/<entity>/<trigger>: 2/-/onZoneOut:1");
        try
        {
            var labels = ZoneHost.HandlerLabels(new P7EveryKindQuest().Compile());
            Check("  the bridge's label of each handler kind (one quest holding one of each; onZoneOut and afterZoneIn id-less)",
                  "1/Npc/onTrigger,1/Npc/onTrade,1/Mob/onMobDeath,1/-/onEventFinish:5,1/-/onEventUpdate:5,1/-/onZoneIn,1/-/onTriggerAreaEnter:3,1/-/afterZoneIn,1/-/onZoneOut,1/-/onTriggerAreaLeave:3",
                  string.Join(",", labels));
            Check("  ... every QuestHandlerKind among them", Enum.GetValues<QuestHandlerKind>().Length.ToString(), labels.Count.ToString());
        }
        catch (ArgumentOutOfRangeException e)
        {
            // ZoneHost.KindName refuses a kind it has no lookup key for
            Fail("  the bridge's label of each handler kind", e.Message);
        }
    }

    // one handler of each kind, in QuestHandlerKind's order
    private sealed class P7EveryKindQuest : QuestScript
    {
        public P7EveryKindQuest() : base(QuestLog.Jeuno, "P7_EVERY_KIND") { }

        protected override void Build(QuestScriptBuilder b)
        {
            b.State(QuestStatus.Accepted)
                .Npc(2, "Npc").OnTrigger(q => null).OnTrade(q => null)
                .Npc(2, "Mob").OnMobDeath(q => { })
                .OnEventFinish(2, 5, q => { })
                .OnEventUpdate(2, 5, q => { })
                .OnZoneIn(2, q => null)
                .OnTriggerAreaEnter(2, 3, q => { })
                .OnAfterZoneIn(2, q => null)
                .OnZoneOut(2, q => { })
                .OnTriggerAreaLeave(2, 3, q => { });
        }
    }
}
