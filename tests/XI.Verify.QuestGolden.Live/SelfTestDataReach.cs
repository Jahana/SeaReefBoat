using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using XI.Quests.Authoring;

// mutant-speed-3 (MutantsDataReach.cs): the data reach. The constructor asks split from the others, the deferred
// verdicts of a battlefield's switches, a deferred switch reaching only the flows that used its battlefield, and the
// premise pinned on the source (the deferred members' readers)
internal static partial class Program
{
    // a battlefield whose constructor asks the selftest's switches 901-906 (as the schema's switches ask)
    private static bool DrSwitch(int n) =>
        Equals(AppContext.GetData(MutantSchema.SwitchKey), n.ToString(System.Globalization.CultureInfo.InvariantCulture));

    private sealed class DrBattlefield : BattlefieldScript
    {
        public DrBattlefield() : base("DR_TEST") { }

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = 1,
            BattlefieldId = 2,
            MaxPlayers = DrSwitch(901) ? 7 : 6,
            TimeLimit = DrSwitch(906) ? throw new InvalidOperationException("906") : 60,
            EntryNpcs = new[] { "Entrance" },
            Loot =
            {
                new BattlefieldLootGroup { { 1, DrSwitch(902) ? 50 : 100 } },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[] { new[] { new BattlefieldMobId(DrSwitch(904) ? "Y" : "X") } },
                    Superlink = DrSwitch(905),
                    AllDeath = DrSwitch(903) ? null : (q, mob) => { },
                },
            },
        };
    }

    private sealed class DrOther : BattlefieldScript
    {
        public DrOther() : base("DR_OTHER") { }

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = 1, BattlefieldId = 3, MaxPlayers = 6, TimeLimit = 60, EntryNpcs = new[] { "Entrance" },
            Loot = { new BattlefieldLootGroup { { 1, DrSwitch(907) ? 50 : 100 } } },
        };
    }

    // fix round (review 1): a battlefield whose switches leave a null where the proxy's build walks: 908 a path's
    // Points (nothing but the build reads them), 910 an area's mob row (the mob keys walk it); 911 a loot weight
    private sealed class DrNulls : BattlefieldScript
    {
        public DrNulls() : base("DR_NULLS") { }

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = 1,
            BattlefieldId = 4,
            MaxPlayers = 6,
            TimeLimit = 60,
            EntryNpcs = new[] { "Entrance" },
            Loot = { new BattlefieldLootGroup { { 1, DrSwitch(911) ? 50 : 100 } } },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[] { DrSwitch(910) ? null : new[] { new BattlefieldMobId("Z") } },
                    AllDeath = (q, mob) => { },
                },
            },
            Paths =
            {
                new BattlefieldPath { Mob = new BattlefieldMobId("Z"), Points = DrSwitch(908) ? null : new[] { 1.0, 2.0, 3.0 } },
            },
        };
    }

    private static void SelfTestDataReach()
    {
        var was = AppContext.GetData(MutantSchema.SwitchKey);
        var sw = new MutantSwitch();
        AppContext.SetData(MutantSchema.SwitchKey, sw);
        try
        {
            var data = DataReach.Classify(new[] { typeof(DrBattlefield), typeof(DrOther) },
                                          new[] { 901, 902, 903, 904, 905, 906, 907, 999 }, sw);
            string V(int n) => !data.Asked.TryGetValue(n, out var why) ? "not asked"
                : why == null ? "deferred"
                : why.Contains("more than") ? "whole: data" : why.Contains("coverage") ? "whole: labels"
                : why.Contains("mob keys") ? "whole: mob keys" : why.Contains("throws") ? "whole: throws" : why;
            Check("  data reach: a battlefield's constructor switches: one changing a field outside the deferred ones " +
                  "(maxPlayers), a group's allDeath (the coverage labels), a mob key, a throw are whole; a loot row's " +
                  "weight and a group's superlink deferred, each with its battlefield; a switch no constructor asks " +
                  "is not asked",
                  "whole: data|deferred|whole: labels|whole: mob keys|deferred|whole: throws|deferred|not asked|" +
                  "battlefield.dr_test battlefield.dr_test battlefield.dr_other",
                  string.Join("|", new[] { 901, 902, 903, 904, 905, 906, 907, 999 }.Select(V)) + "|" +
                  string.Join(" ", new[] { 902, 905, 907 }.Select(n => data.Deferred[n].Key)));
            Check("  data reach: the builds leave the switch at none", "0", sw.Now);

            // fix round (review 1): a null where the proxy's build walks is whole (908: only the build reads a path's
            // Points), a null row the comparison's own walk meets is whole too, not a stop (910); a weight deferred
            var nulls = DataReach.Classify(new[] { typeof(DrNulls) }, new[] { 908, 910, 911 }, sw);
            string N(int n) => !nulls.Asked.TryGetValue(n, out var why) ? "not asked" : why == null ? "deferred"
                : why.StartsWith("a null in its deferred data", StringComparison.Ordinal) ? "whole: null " +
                  why.Substring(why.IndexOf(": ", StringComparison.Ordinal) + 2)
                : "whole";
            Check("  data reach: a switch leaving a path's Points null (the proxy's build would throw) is whole, a null " +
                  "mob row is whole with no stop, a loot weight deferred; the switch back at none",
                  "whole: null Paths[0].Points|whole|deferred|0",
                  string.Join("|", new[] { 908, 910, 911 }.Select(N)) + "|" + sw.Now);

            // the registration probe: a deferred switch under which the world's register pass differs (its battlefield
            // refused: another binds it, or Lua) or the build throws is whole; the others stay deferred
            var probe = DataReach.Classify(new[] { typeof(DrBattlefield), typeof(DrOther) }, new[] { 902, 905, 907 }, sw);
            var worlds = new List<int>();
            int made = probe.ProbeRegistration(n =>
            {
                worlds.Add(n);
                if (n == 907) throw new InvalidOperationException("907");
                return DataReach.RegistrationText(
                    n == 905 ? new[] { "battlefield.dr_other" } : new[] { "battlefield.dr_test", "battlefield.dr_other" },
                    n == 905 ? new[] { "battlefield.dr_test" } : Array.Empty<string>());
            });
            string P(int n) => probe.Asked[n] == null ? "deferred"
                : probe.Asked[n].Contains("no longer bound: battlefield.dr_test; newly refused: battlefield.dr_test")
                    ? "whole: refused" : probe.Asked[n].Contains("threw (InvalidOperationException)") ? "whole: threw"
                : probe.Asked[n];
            Check("  data reach: the registration probe: the unmutated world, then one a deferred switch; a switch " +
                  "whose battlefield is refused under it, or whose world throws, is whole; the others stay deferred; " +
                  "the loop ends on one more unmutated world, so no mutated probe world is left live (R3 carry)",
                  "0 902 905 907 0|2|deferred|whole: refused|whole: threw|902",
                  string.Join(" ", worlds) + "|" + made + "|" + string.Join("|", new[] { 902, 905, 907 }.Select(P)) +
                  "|" + string.Join(" ", probe.Deferred.Keys.OrderBy(x => x)));

            // the asks a flow's record splits: a candidate asked in its battlefield's constructor goes to Ctor with
            // the type, the same switch asked elsewhere to Asked; a switch no candidate always to Asked
            var asks = new FlowAsks();
            sw.Block = asks.Asked;
            sw.Ctor = asks.Ctor;
            sw.DataCandidates = new HashSet<int> { 902, 907 };
            _ = new DrBattlefield();
            _ = new DrOther();
            bool outside = DrSwitch(907);
            sw.Block = null;
            sw.Ctor = null;
            sw.DataCandidates = null;
            Check("  data reach: a flow's asks: the candidates its battlefields' constructors asked (902 by " +
                  "DrBattlefield, 907 by DrOther, 907 also outside: an ordinary ask too), the rest ordinary",
                  "901 903 904 905 906 907|902@DrBattlefield 907@DrOther|False",
                  string.Join(" ", asks.Asked.OrderBy(x => x)) + "|" +
                  string.Join(" ", asks.Ctor.OrderBy(c => c.Key).Select(c => $"{c.Key}@{c.Value.Name}")) + "|" +
                  outside);
        }
        finally
        {
            sw.Now = "0";
            AppContext.SetData(MutantSchema.SwitchKey, was);
        }

        // the plan: a deferred switch reaches a flow that asked it in its battlefield's constructor only when the
        // flow used the battlefield (a closure, or its coverage part names the key); an ordinary ask always; a
        // constructor ask of a switch no deferred one's, or by another type, always
        CoverageDelta Part(string flow, string key = null)
        {
            var c = new Coverage();
            c.Ran.Add(flow);
            if (key != null) c.Add(key, "hook:CheckRequirements", flow);
            return CoverageDelta.Take(c);
        }
        FlowAsks A(int[] asked, (int, Type)[] ctor, params string[] used)
        {
            var a = FlowAsks.Of(asked);
            foreach (var (n, t) in ctor) a.Ctor[n] = t;
            a.Used.UnionWith(used);
            return a;
        }
        var fr = new FlowReach();
        fr.Deferred[5] = (typeof(DrBattlefield), "battlefield.dr_test");
        var T = typeof(DrBattlefield);
        fr.Record("a", A(new int[0], new[] { (5, T), (6, T) }), Part("a"));
        fr.Record("b", A(new int[0], new[] { (5, T), (6, T) }, "battlefield.dr_test"), Part("b"));
        fr.Record("c", A(new int[0], new[] { (5, T), (6, T) }), Part("c", "battlefield.dr_test"));
        fr.Record("d", A(new[] { 5 }, new[] { (6, T) }), Part("d"));
        fr.Record("e", A(new int[0], new[] { (5, typeof(DrOther)) }), Part("e"));
        fr.Record("f", A(new int[0], new (int, Type)[0], "battlefield.dr_other"), Part("f"));
        fr.RecordSelection("s", new[] { "a", "b", "c", "d", "e", "f" }, null, Array.Empty<int>());
        foreach (var x in new[] { "a", "b", "c", "d", "e", "f" }) fr.Clean(x, "F");
        string Plan(int n)
        {
            string why = fr.Plan("s", n, "F", out var skipped, out _, out bool stop);
            return stop ? "STOP" : why != null ? "whole" : "skip " + string.Join(" ", skipped);
        }
        Check("  data reach: deferred switch 5 reaches b (a closure of its battlefield ran), c (its coverage part " +
              "names the key), d (an ordinary ask) and e (another type's constructor); 6, no deferred switch, every " +
              "flow whose constructor asked it",
              "skip a f|skip e f", Plan(5) + "|" + Plan(6));
        Check("  data reach: a record with the same asks but another battlefield used, or a constructor ask moved " +
              "to an ordinary one, differs from the flow's first",
              "differs|differs|same",
              (fr.Record("a", A(new int[0], new[] { (5, T), (6, T) }, "battlefield.dr_test"), Part("a")) != null
                  ? "differs" : "same") + "|" +
              (fr.Record("a", A(new[] { 5 }, new[] { (6, T) }), Part("a")) != null ? "differs" : "same") + "|" +
              (fr.Record("a", A(new int[0], new[] { (6, T), (5, T) }), Part("a")) != null ? "differs" : "same"));

        SelfTestDataReachPremise();
    }

    // the deferred members a battlefield's data or its proxy expose, and the methods reviewed to read them (design.md
    // section 1): registration (validate, labels, the proxy), and the framework's methods that run inside the
    // battlefield's own closures. A new reader, or an entry check's default naming one, fails here: review it, then
    // add it (or move the field out of DataReach.DeferredFields)
    internal static readonly string[] DeferredMembers =
    {
        "Loot", "Groups", "ArmouryCrates", "Paths", "EssentialMobs", "HasArmouryCrates", "ArmouryCrate",
        "ResolvedPaths", "AddGroups", "AddEssentialMobs", "LootTableArg",
    };

    internal static readonly string[] DeferredReadersReviewed =
    {
        // XI.Quests/Authoring/BattlefieldFramework.cs: the battlefield's own closures (onBattlefieldInitialize:
        // addGroups and the paths; handleAllMonstersDefeated: the crates; handleOpenArmouryCrate and
        // handleLootRolls: the loot), and AddEssentialMobs, a pure function of the data the proxy's build calls
        "BattlefieldFramework.OnBattlefieldInitialize", "BattlefieldFramework.Paths",
        "BattlefieldFramework.AddEssentialMobs", "BattlefieldFramework.HandleAllMonstersDefeated",
        "BattlefieldFramework.HandleOpenArmouryCrate", "BattlefieldFramework.HandleLootRolls",
        // XI.Zone/ZoneHost.BattlefieldScripts.cs: registration (the validator's mob keys, the proxy's build), the
        // proxy's handleLootRolls closure (its loot table argument), and the engine's loot selection, which only
        // the framework's HandleLootRolls calls
        "ZoneHost.BattlefieldMobRefs", "ZoneHost.BuildBattlefieldProxy", "ZoneHost.BattlefieldProxyMethods",
        "LiveBattlefieldEngine.SelectFromLootGroups",
    };

    // fix round (review 2): the readers outside the two framework files, each pinned the same way (a new one fails
    // until reviewed). XI.QuestContent: a member access of a deferred member's name (a content reaching another
    // battlefield's data through q.Engine.Content / ZoneContents would be one); each reviewed one reads the
    // battlefield's own data while it is built, or runs in its own closures
    internal static readonly string[] QuestContentDeferredReaders =
    {
        // the data's build in the constructors (a base type's: its asks attribute to the base, so they are whole)
        "ArkAngelsBattlefield..ctor", "ShatteringStarsBattlefield..ctor",
        "QuestTrials.Trial", "QuestTrials.TrialSize",
        // a group callback of the battlefield itself (its own crate), and its own data in its own event handler
        "TreasureAndTribulations.HandleCrateDefeated", "CelestialNexus.GroupMobId",
        // quest rework C3 B8: its own groups' ids (Data.Groups of its own instance), from its own setupBattlefield
        "SheepInAntlionsClothing.GroupMobId",
    };

    // XI.Zone and XI.Quests: the proxy's fields read or written by name ("groups", "loot", "paths", "armouryCrates"):
    // the proxy's build, and the live content's members, which the framework's readers above reach (the C# scan pins
    // those); the mob data's "loot" and the coverage label "loot" are other things of that name.
    // ZoneHost.SetContentGroups (quest rework C3 B7) writes "groups" on a C# battlefield's own content from that
    // content's own onBattlefieldInitialize (IBattlefieldContent.SetGroups, which refuses another content's table), so
    // the groups it writes are used by that battlefield's flows alone. BattlefieldScriptValidator.FrameworkFields names
    // the four only to refuse a content's proxy field of that name (it reads and writes no proxy)
    internal static readonly string[] ProxyFieldReaders =
    {
        "ZoneHost.BuildBattlefieldProxy", "LiveBattlefieldView.AddGroups", "LiveBattlefieldContent.Loot",
        "LiveBattlefieldContent.HasArmouryCrates", "LiveBattlefieldContent.ArmouryCrate",
        "LiveBattlefieldContent.ResolvedPaths", "MobsFile.Load", "BattlefieldScript.LabelLoot",
        "ZoneHost.SetContentGroups", "BattlefieldScriptValidator.FrameworkFields",
    };

    // scripts/**/*.lua and modules/**/*.lua: a read of a content's groups, loot, paths or armouryCrates
    // (file:function:receiver.field), every file scanned. (Until C3 B5 (02de7b834) emptied scripts/battlefields, a
    // Lua content's own file there reading its own content was exempt; that folder is gone, so nothing is.) Reviewed
    // (design.md section 1):
    internal static readonly string[] LuaDeferredReaders =
    {
        // the assault framework's own contents (xi.assault), not battlefields
        // (container.lua's InstanceAssault:new (obj.loot), InstanceAssault:onLockboxOpen (self.loot) and
        // xi.assault.onInstanceSetup (content.loot) read them until C5 X1 took the class and the hook-side free
        // functions out; that hook logic is now C# AssaultFramework. loot.lua's onLockboxTrigger stays Lua.)
        "scripts/globals/assault/loot.lua:xi.assault.onLockboxTrigger:content.loot",
        // (battlefield.lua's class methods read them until C3 Finale F2 took the class out: Battlefield:new,
        // addEssentialMobs, onBattlefieldInitialize, handleAllMonstersDefeated, handleOpenArmouryCrate)
        // other tables named loot (the beastmen treasure's, the garrison's)
        "scripts/globals/beastmentreasure.lua:addLoot:].loot",
        "scripts/globals/beastmentreasure.lua:xi.beastmenTreasure.handleQmOnEventFinish:].loot",
        "scripts/globals/garrison.lua:xi.garrison.handleLootRolls:garrison.loot",
        // Ark Angel mobs read their battlefield's groups (xi.battlefield.contents[battlefieldId]): the mob exists only
        // once the battlefield's own setup closure (onBattlefieldInitialize: addGroups) ran in the same flow, so a flow
        // reaching this read used the battlefield
        "scripts/zones/LaLoff_Amphitheater/mobs/Ark_Angel_GK.lua:spawnArkAngelPet:content.groups",
        "scripts/zones/LaLoff_Amphitheater/mobs/Ark_Angel_MR.lua:spawnArkAngelPet:content.groups",
    };

    private static string MemberOf(SyntaxNode node)
    {
        var m = node.Ancestors().FirstOrDefault(a => a is BaseMethodDeclarationSyntax or PropertyDeclarationSyntax or
                                                         IndexerDeclarationSyntax or FieldDeclarationSyntax);
        var t = node.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
        string name = m switch
        {
            MethodDeclarationSyntax md => md.Identifier.Text,
            PropertyDeclarationSyntax pd => pd.Identifier.Text,
            ConstructorDeclarationSyntax => ".ctor",
            FieldDeclarationSyntax fd => fd.Declaration.Variables.First().Identifier.Text,
            _ => "?",
        };
        return $"{t?.Identifier.Text}.{name}";
    }

    private static IEnumerable<string> SourceFiles(string dir) =>
        Directory.EnumerateFiles(Path.Combine(Root, dir), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Replace('\\', '/').Contains("/obj/") && !f.Replace('\\', '/').Contains("/bin/"))
            .OrderBy(f => f, StringComparer.Ordinal);

    private static void SelfTestDataReachPremise()
    {
        var members = DeferredMembers.ToHashSet(StringComparer.Ordinal);
        var readers = new SortedSet<string>(StringComparer.Ordinal);
        var entry = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var rel in new[] { "src/XI.Quests/Authoring/BattlefieldFramework.cs",
                                    "src/XI.Zone/ZoneHost.BattlefieldScripts.cs" })
        {
            var root = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(Root, rel))).GetRoot();
            foreach (var id in root.DescendantNodes().OfType<SimpleNameSyntax>()
                         .Where(i => members.Contains(i.Identifier.Text)))
            {
                var m = id.Ancestors().FirstOrDefault(a => a is BaseMethodDeclarationSyntax or
                                                               PropertyDeclarationSyntax or
                                                               IndexerDeclarationSyntax);
                var t = id.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
                string name = m switch
                {
                    MethodDeclarationSyntax md => md.Identifier.Text,
                    PropertyDeclarationSyntax pd => pd.Identifier.Text,
                    ConstructorDeclarationSyntax => ".ctor",
                    _ => "?",
                };
                string where = $"{t?.Identifier.Text}.{name}";
                readers.Add(where);
                if (name is "CheckRequirements" or "EntryRequirement" or "CheckSkipCutscene") entry.Add(where);
            }
        }
        Check("  data reach: the premise: the deferred members (loot, groups, crates, paths, essential mobs) are read " +
              "only by the reviewed methods (registration and the battlefield's own closures), and no entry check's " +
              "default names one",
              string.Join(" ", DeferredReadersReviewed.OrderBy(x => x, StringComparer.Ordinal)) + "|",
              string.Join(" ", readers) + "|" + string.Join(" ", entry));

        // fix round (review 2): XI.QuestContent's member accesses of a deferred member's name
        var qc = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var file in SourceFiles("src/XI.QuestContent"))
        {
            var root = CSharpSyntaxTree.ParseText(File.ReadAllText(file)).GetRoot();
            foreach (var id in root.DescendantNodes().OfType<SimpleNameSyntax>()
                         .Where(i => members.Contains(i.Identifier.Text) &&
                                     (i.Parent is MemberAccessExpressionSyntax ma && ma.Name == i ||
                                      i.Parent is MemberBindingExpressionSyntax)))
                qc.Add(MemberOf(id));
        }
        Check("  data reach: the premise in XI.QuestContent: a deferred member is read only by the reviewed members " +
              "(a battlefield's own data, while built or in its own closures; never another battlefield's)",
              string.Join(" ", QuestContentDeferredReaders.OrderBy(x => x, StringComparer.Ordinal)),
              string.Join(" ", qc));

        // the proxy's fields by name in XI.Zone and XI.Quests
        var fieldNames = new HashSet<string>(StringComparer.Ordinal) { "groups", "loot", "paths", "armouryCrates" };
        var byName = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var file in SourceFiles("src/XI.Zone").Concat(SourceFiles("src/XI.Quests")))
        {
            var root = CSharpSyntaxTree.ParseText(File.ReadAllText(file)).GetRoot();
            foreach (var lit in root.DescendantNodes().OfType<LiteralExpressionSyntax>()
                         .Where(x => x.IsKind(SyntaxKind.StringLiteralExpression) &&
                                     fieldNames.Contains(x.Token.ValueText)))
                byName.Add(MemberOf(lit));
        }
        Check("  data reach: the premise: the proxy's groups, loot, paths and armouryCrates fields are named only by " +
              "the reviewed members of XI.Zone and XI.Quests",
              string.Join(" ", ProxyFieldReaders.OrderBy(x => x, StringComparer.Ordinal)),
              string.Join(" ", byName));

        // the Lua readers of a content's deferred fields
        var fn1 = new System.Text.RegularExpressions.Regex(@"^\s*(?:local\s+)?function\s+([\w.:]+)");
        var fn2 = new System.Text.RegularExpressions.Regex(@"^\s*(?:local\s+)?([\w.:]+)\s*=\s*function\b");
        var reads = new[]
        {
            new System.Text.RegularExpressions.Regex(
                @"(\w+|\]|\))\s*\.\s*(groups|loot|paths|armouryCrates)\b(?!\s*=(?!=))"),
            new System.Text.RegularExpressions.Regex(
                @"(\w+|\]|\))\s*\[\s*['""](groups|loot|paths|armouryCrates)['""]\s*\](?!\s*=(?!=))"),
        };
        var lua = new SortedSet<string>(StringComparer.Ordinal);
        // scripts/ and modules/ (the era and custom modules patch Lua too); every file, none exempt
        var luaFiles = new[] { "scripts", "modules" }
            .Where(d => Directory.Exists(Path.Combine(Root, d)))
            .SelectMany(d => Directory.EnumerateFiles(Path.Combine(Root, d), "*.lua", SearchOption.AllDirectories))
            .ToList();
        int modulesScanned = luaFiles.Count(f => Path.GetRelativePath(Root, f).Replace('\\', '/')
                                                     .StartsWith("modules/", StringComparison.Ordinal));
        foreach (var file in luaFiles)
        {
            string rel = Path.GetRelativePath(Root, file).Replace('\\', '/');
            string text = File.ReadAllText(file);
            string fn = "(main)";
            foreach (var raw in text.Split('\n'))
            {
                int cut = raw.IndexOf("--", StringComparison.Ordinal);
                string line = cut >= 0 ? raw.Substring(0, cut) : raw;
                var m = fn1.Match(line);
                if (!m.Success) m = fn2.Match(line);
                if (m.Success) fn = m.Groups[1].Value;
                foreach (var rx in reads)
                    foreach (System.Text.RegularExpressions.Match r in rx.Matches(line))
                    {
                        string recv = r.Groups[1].Value, field = r.Groups[2].Value;
                        if (recv == "xi" && field == "loot") continue;
                        lua.Add($"{rel}:{fn}:{recv}.{field}");
                    }
            }
        }
        Check("  data reach: the premise in Lua: the scan reads modules/ as well as scripts/", "True",
              $"{modulesScanned >= 100}");
        Check("  data reach: the premise in Lua: a content's groups, loot, paths and armouryCrates are read only by " +
              "the reviewed functions",
              string.Join(" ", LuaDeferredReaders.OrderBy(x => x, StringComparer.Ordinal)), string.Join(" ", lua));
    }
}
