using System;
using System.Collections.Generic;
using System.Linq;

// Quest rework C5 K1: the harness for the C# Lua global ports (XI.QuestContent.LuaGlobalPorts; the Allied Sigil, key
// campaign), its pure parts, in the self-test (no database): a port flow's keys, the Lua text test, the overlay's
// legacy file, the coverage, and the allegiance statement. The live side runs in the campaign.* flows
internal static partial class Program
{
    private static void SelfTestK1()
    {
        Console.WriteLine("quest rework C5 K1: the harness for C# Lua global ports");
        SelfTestK1Keys();
        SelfTestK1Set();
        SelfTestK1Overlay();
        SelfTestK1Coverage();
        SelfTestK1Allegiance();
    }

    private const string K1Head = "char zone=BastokMarketsS pos=0,0,0 job=WAR lvl=99\n";

    private static void SelfTestK1Keys()
    {
        Check("k1 keys: a campaign flow's key", "campaign.sigil_bastok",
              Flow.Parse(K1Head + "login\n", "c.flow", "campaign.sigil_bastok#items", null).Key);
        Check("k1 keys: its port", "campaign", GlobalPortOf("campaign.sigil_bastok")?.CoverageKey);
        Check("k1 keys: the port of its coverage key", "campaign", GlobalPortOf("campaign")?.CoverageKey);
        Check("k1 keys: no port for a quest, a roe flow or a key that only starts alike", "//",
              $"{GlobalPortOf("bastok.the_doorman")?.CoverageKey}/{GlobalPortOf("roe.rewards")?.CoverageKey}/" +
              $"{GlobalPortOf("campaigner.x")?.CoverageKey}");
        Check("k1 keys: the coverage key of a campaign flow", "campaign", CoverageKey("campaign.medal_rank"));
        Check("k1 keys: of a roe flow and a quest still", "roe/bastok.the_doorman",
              $"{CoverageKey("roe.rewards")}/{CoverageKey("bastok.the_doorman")}");
        Check("k1 keys: the Lua constant is the port's first function", "xi.campaign.getMedalRank",
              LuaIdConstant("campaign.sigil_bastok"));
        var port = GlobalPortOf("campaign");
        string all = string.Concat(port.Functions.Select(f => f.Path + " = function(player)\nend\n"));
        Check("k1 keys: a text that assigns every function is the port's Lua", true, LuaDefinesPort(all, port));
        Check("k1 keys: one function missing is not", false,
              LuaDefinesPort(all.Replace(port.Functions[2].Path + " =", "local x ="), port));
        Check("k1 keys: a call is no assignment", false,
              LuaDefinesPort(string.Concat(port.Functions.Select(f => "    " + f.Path + "(player, npc)\n")), port));
        Check("k1 keys: the enums alone are not", false,
              LuaDefinesPort("xi.campaign = {}\nxi.campaign.control =\n{\n    SANDORIA = 2,\n}\n", port));
        // the K1 review's N2: the function statement form too
        string stated = string.Concat(port.Functions.Select(f => "function " + f.Path + "(player, npc)\nend\n"));
        Check("k1 keys: a text that states every function (function x.y(...)) is the port's Lua", true,
              LuaDefinesPort(stated, port));
        Check("k1 keys: ... one missing is not", false,
              LuaDefinesPort(stated.Replace("function " + port.Functions[1].Path + "(", "local function x("), port));
        Check("k1 keys: a call after 'function' in a line is no statement", false,
              LuaDefinesPort(string.Concat(port.Functions.Select(f => "    local g = function() " + f.Path +
                                                                       "(player) end\n")), port));
        // every function's label first (the sigil's four, then CO4's Arbiter and Official four), then the arms',
        // beginning with the first (trigger:no_medal)
        Check("k1 keys: the labels, each function's then the arms'", "getMedalRank,sigilOnTrigger," +
              "sigilOnEventUpdate,sigilOnEventFinish,arbiterOnTrigger,arbiterOnEventFinish,evalOnTrigger," +
              "evalOnEventFinish,trigger:no_medal",
              string.Join(",", port.CoverageLabels().Take(9)));
    }

    // the K1 review's N1: the ports' keys unique and prefix-free, a function path one port's, and no container key a
    // port's
    private sealed class K1KeyPort : XI.Quests.Authoring.LuaGlobalPort
    {
        private readonly string key_;
        private readonly XI.Quests.Authoring.LuaGlobalFunction[] fns_;

        public K1KeyPort(string key, params string[] paths)
        {
            key_ = key;
            fns_ = paths.Select(p => new XI.Quests.Authoring.LuaGlobalFunction(p,
                XI.Quests.Authoring.LuaGlobalShape.Player, c => null)).ToArray();
        }

        public override string CoverageKey => key_;
        public override string LuaFile => "scripts/globals/x.lua";
        public override IReadOnlyList<XI.Quests.Authoring.LuaGlobalFunction> Functions => fns_;
        public override IReadOnlyList<string> ArmLabels { get; } = Array.Empty<string>();
    }

    private static void SelfTestK1Set()
    {
        string Problems(params XI.Quests.Authoring.LuaGlobalPort[] ports) =>
            string.Join(" | ", XI.Quests.Authoring.LuaGlobalPort.SetProblems(ports));
        Check("k1 set: two keys, no shared path: no problem", "",
              Problems(new K1KeyPort("assault", "xi.a.f"), new K1KeyPort("campaign", "xi.c.f")));
        Check("k1 set: a key two ports share", "ports: two ports have the coverage key assault",
              Problems(new K1KeyPort("assault", "xi.a.f"), new K1KeyPort("assault", "xi.a.g")));
        Check("k1 set: a key another's dotted prefix (either order)",
              "ports: assault is a prefix of assault.x (their flows' keys would split)",
              Problems(new K1KeyPort("assault.x", "xi.b.f"), new K1KeyPort("assault", "xi.a.f")));
        Check("k1 set: a prefix with no dot is no clash", "",
              Problems(new K1KeyPort("assault", "xi.a.f"), new K1KeyPort("assaults", "xi.b.f")));
        Check("k1 set: a path two ports name", "ports: xi.a.f is named by assault and campaign",
              Problems(new K1KeyPort("assault", "xi.a.f"), new K1KeyPort("campaign", "xi.a.f")));
        Check("k1 set: the shipped ports have none", "", Problems(XI.QuestContent.LuaGlobalPorts.All.ToArray()));
        Check("k1 set: a container key the port's, one of its flows', and one that only starts alike",
              "campaign: the campaign port's | campaign.x: the campaign port's",
              string.Join(" | ", PortKeyClashes(new[] { "campaign", "campaign.x", "campaigner.x", "bastok.x" })));
        Check("k1 set: no C# container's key clashes", "",
              string.Join(" | ", PortKeyClashes(CSharpContainerKeys().Append(XI.Quests.ContainerKeys.RoeCoverage))));
    }

    // a campaign record takes campaign.lua (its LuaFile) from the commit, and the changed files naming its first
    // function; a quest's record does not take it
    private static void SelfTestK1Overlay()
    {
        var changed = new List<(string Rel, string OldText, string NowText)>
        {
            ("scripts/globals/campaign.lua", "xi.campaign.getMedalRank = function(player)\nend\n",
             "xi.campaign = {}\n"),
            ("scripts/globals/extravaganza.lua", "xi.extravaganza = {}\n", "xi.extravaganza = {}\n\n"),
            ("scripts/zones/Southern_San_dOria_[S]/npcs/Fiaudie.lua", "xi.campaign.getMedalRank(player)\n",
             "xi.campaign.getMedalRank(player) \n"),
        };
        var port = GlobalPortOf("campaign");
        var campaign = new[] { (Key: "campaign.sigil_bastok", Legacy: port.LuaFile,
                                Constant: LuaIdConstant("campaign.sigil_bastok")) };
        Check("k1 overlay: a campaign record takes campaign.lua and the file naming its function",
              "scripts/globals/campaign.lua,scripts/zones/Southern_San_dOria_[S]/npcs/Fiaudie.lua",
              string.Join(",", OverlayPlan(changed, campaign).Taken));
        var quest = new[] { (Key: "bastok.the_doorman", Legacy: (string)null,
                             Constant: "xi.quest.id.bastok.THE_DOORMAN") };
        Check("k1 overlay: a quest record takes none of them", "", string.Join(",", OverlayPlan(changed, quest).Taken));
    }

    private static void SelfTestK1Coverage()
    {
        // every registered port's own coverage labels must parse through the flow parser as uncovered: waivers. The
        // parser's port-label grammar (Flow.PortLabel) is syntactic and hand-maintained, so this guard ties it to the
        // real ports: if a port declares an arm whose prefix the grammar does not accept, the selftest (a merge gate)
        // FAILs here instead of the break reaching main ungated. quest rework C5 CO6 F3 shipped qm:order:full when the
        // grammar did not know the campaign-ops ops:/qm: arm prefixes and -- with no gate validating that flow -- the
        // parse break reached main and wedged every golden replay. Runs for all four ports (campaign, campaign-ops,
        // instanced, assault); each port's coverage key names a flow it owns, so the parse reads it as that port's
        // flow. A throw from any port surfaces as a per-port FAIL rather than aborting the whole selftest.
        foreach (var p in XI.QuestContent.LuaGlobalPorts.All)
        {
            string got;
            try
            {
                got = string.Join(",", Flow.Parse(K1Head +
                    string.Concat(p.CoverageLabels().Select(l => $"uncovered: {l} -- x\n")) + "login\n",
                    "w.flow", p.CoverageKey, null).Waivers.Select(w => w.Label));
            }
            catch (Exception e) { got = (e is FormatException ? "parse error: " : e.GetType().Name + ": ") + e.Message; }
            Check($"k1 coverage: every label of the {p.CoverageKey} port parses as a waiver",
                  string.Join(",", p.CoverageLabels()), got);
        }
        foreach (var bad in new[] { "update:", "finish:Item", "trade:item", "SigilOnTrigger", "sigil_on_trigger" })
        {
            string got;
            try
            {
                Flow.Parse(K1Head + $"uncovered: {bad} -- x\nlogin\n", "w.flow", "campaign.labels", null);
                got = "parsed";
            }
            catch (FormatException)
            {
                got = "refused";
            }
            Check($"k1 coverage: '{bad}' is no label", "refused", got);
        }
        // the K1 review's N5: a port's label forms in a quest's flow are refused at the parse -- including the
        // campaign-ops ops:/qm: arm prefixes (CO6), so the grammar that now accepts them in a port flow still gates
        // them to port flows only
        foreach (var portOnly in new[] { "onTrigger", "sigilOnTrigger", "finish:other", "update:canEquip:2",
                                         "ops:trigger:offer", "qm:order:full" })
        {
            string got;
            try
            {
                Flow.Parse(K1Head + $"uncovered: {portOnly} -- x\nlogin\n", "q.flow", "bastok.the_doorman", null);
                got = "parsed";
            }
            catch (FormatException)
            {
                got = "refused";
            }
            Check($"k1 coverage: '{portOnly}' in a quest's flow is refused", "refused", got);
        }
        var all = new List<Flow>
        {
            Flow.Parse(K1Head + "login\n", "a.flow", "campaign.sigil_bastok", null),
            Flow.Parse(K1Head + "uncovered: finish:other -- no menu option sends it\nlogin\n", "b.flow",
                       "campaign.medal_rank", null),
        };
        var cov = new Coverage();
        cov.Ran.Add("campaign.sigil_bastok");
        cov.Ran.Add("campaign.medal_rank");
        cov.Declared["campaign"] = new List<string> { "sigilOnTrigger", "finish:other" };
        cov.Add("campaign", "sigilOnTrigger", "campaign.sigil_bastok");
        Check("k1 coverage: every campaign flow counts for the one key",
              "PASS coverage campaign: 1 of 2 handlers reached, 1 waived",
              string.Join(" | ", CoverageResults(cov, all)));
        cov.Ran.Remove("campaign.medal_rank");
        Check("k1 coverage: not every flow ran: no verdict", "", string.Join(" | ", CoverageResults(cov, all)));
        Check("k1 coverage: the gate's keys hold campaign", true, CoverageGateKeys().Contains("campaign"));
    }

    private static void SelfTestK1Allegiance()
    {
        var setup = Flow.Parse(K1Head + "allegiance 2\nlogin\n", "a.flow", "campaign.sigil_bastok", null);
        Check("k1 allegiance: a setup line", "allegiance 2",
              setup.Setup.Where(st => st.Verb == "allegiance").Select(st => $"{st.Verb} {st.Value}").SingleOrDefault());
        var step = Flow.Parse(K1Head + "login\nallegiance 0\n", "a.flow", "campaign.sigil_bastok", null).Steps.Last();
        Check("k1 allegiance: a step after the login", "allegiance 0", $"{step.Verb} {step.Value}");
        foreach (var bad in new[] { "allegiance 4", "allegiance -1", "allegiance x", "allegiance", "allegiance 1 2" })
        {
            string got;
            try
            {
                Flow.Parse(K1Head + bad + "\nlogin\n", "a.flow", "campaign.sigil_bastok", null);
                got = "parsed";
            }
            catch (FormatException)
            {
                got = "refused";
            }
            Check($"k1 allegiance: '{bad}' is refused", "refused", got);
        }
    }
}
