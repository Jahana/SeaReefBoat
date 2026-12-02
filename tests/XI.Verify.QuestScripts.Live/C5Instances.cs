using System;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

// quest rework C5 P1 (the instance platform): a C# instance script in the engine's cache. The two ports (Shades of
// Vengeance, Behind the Sluices) are bound in every world, their Lua files gone: the cache slot of each LegacyPath
// holds the proxy, a table of C functions, one for each hook the class overrides. Beside them a Lua instance and a
// test-only C# twin of it (Ilrusi Atoll's Extermination, instance 5502,
// scripts/zones/Ilrusi_Atoll/instances/extermination.lua): the Lua file's table, then the twin's proxy in its place
// once a register pass binds it, and the Lua file again when CSHARP_QUESTS_OFF names it. A twin marked an assault, its
// file under scripts/assaults absent, proves the Filename pin: the proxy sits at xi.assaults.<zone>.<name> and
// GetCachedInstanceScript finds it there, not the zones file the engine would fall back to. The refusals: a mutable
// field (the Lua file stays in charge), an instance_list row of another name (no Lua file: the no-fallback line and
// QuestLoadFailures). A hook that throws is logged and raises its error, as a Lua hook's would (review N3). Then the
// later passes (review S2, N2): a module override of a twin's hook (C5Modules: an assault twin's, a zones twin's) has
// the C# hook as its super once per call on the first placement, on each run's and after a later pass's new proxy;
// and a pass that lets a bound twin go puts the Lua file's table back. Quest rework C5 I2 ported Extermination and
// took its file out: the twin's worlds (C5World) register only the test scripts and list the Lua file frozen in
// Fixtures/C5Extermination.lua under its old name (ScriptEngine.FileFixtures), so the engine loads it as before.
internal static partial class Program
{
    private const int C5Extermination = 5502;
    private const string C5ExterminationKey = "instance.ilrusi_atoll.extermination";
    private const string C5ExterminationFile = "scripts/zones/Ilrusi_Atoll/instances/extermination.lua";
    private const string C5ExterminationFixture = "tests/XI.Verify.QuestScripts.Live/Fixtures/C5Extermination.lua";

    // a world of the twin (quest rework C5 I2): the test scripts only (not the C# Extermination, whose key the twin
    // shares), the Lua file there as the frozen fixture
    private static void C5World(params string[] csharpQuestsOff)
    {
        worldFileFixtures_ = new System.Collections.Generic.Dictionary<string, string>
        {
            ["./" + C5ExterminationFile] = C5ExterminationFixture,
        };
        try
        {
            NewWorld(null, true, csharpQuestsOff);
        }
        finally
        {
            worldFileFixtures_ = new System.Collections.Generic.Dictionary<string, string>();
        }
    }

    // the twin of Extermination: registryRequirements true, entryRequirements false, onInstanceProgressUpdate throws
    private sealed class C5Twin : InstanceScript
    {
        public C5Twin(bool assault = false, string name = "extermination")
            : base(C5Extermination, "Ilrusi_Atoll", name, assault) { }

        public override bool RegistryRequirements(IInstanceContext q) => true;
        public override bool EntryRequirements(IInstanceContext q) => false;

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress) =>
            throw new InvalidOperationException($"c5 twin progress {progress}");

        // reached (its label) and nothing else: the module overrides' super (C5Modules)
        public override void OnEventFinish(IInstanceContext q, int csid, int option) { }
    }

    private sealed class C5MutableTwin : InstanceScript
    {
        public C5MutableTwin() : base(C5Extermination, "Ilrusi_Atoll", "extermination") { }
        private int runs_;
        public override void OnInstanceComplete(IInstanceContext q) => runs_++;
    }

    // the cached script of the instance id: "nil", or "csharp <its sorted fields>" for a proxy (every field a C#
    // function, which the engine pushes wrapped: source =xi_wrap), else "lua <the source of its functions>"
    private static string C5Cached(int id) => Lua($@"
        local s = GetCachedInstanceScript({id})
        if type(s) ~= 'table' then report('nil') return end
        local names, sources = {{}}, {{}}
        for k, v in pairs(s) do
            names[#names + 1] = tostring(k)
            local src = type(v) == 'function' and debug.getinfo(v, 'S').source or type(v)
            sources[src] = true
        end
        table.sort(names)
        local list = {{}}
        for src in pairs(sources) do list[#list + 1] = src end
        table.sort(list)
        if #list == 1 and list[1] == '=xi_wrap' then report('csharp ' .. table.concat(names, ','))
        else report('lua ' .. table.concat(list, ',')) end");

    private static void RunC5Instances()
    {
        Console.WriteLine("quest rework C5 P1: C# instance scripts in the engine's cache");
        zone.TestQuestScripts.Clear();
        NewWorld();
        zone.InitializeInstances();
        int mark0;
        const string nine = "afterInstanceRegister,entryRequirements,onInstanceComplete,onInstanceCreated," +
                            "onInstanceCreatedCallback,onInstanceFailure,onInstanceProgressUpdate," +
                            "onInstanceTimeUpdate,registryRequirements";
        Check("c5 p1: the two ports bound, their Lua files gone: each cached script is the proxy of the nine hooks",
            $"csharp {nine} / csharp {nine} / True True",
            $"{C5Cached(5600)} / {C5Cached(25900)} / " +
            $"{zone.InstanceScriptBound("instance.periqia.shades_of_vengeance")} " +
            $"{zone.InstanceScriptBound("instance.rala_waterways_u.behind_the_sluices")}");
        Check("c5 p1: ... at the LegacyPath's slot (xi.zones.<zone>.instances.<name>)", "true true",
            Lua("report(tostring(rawequal(GetCachedInstanceScript(5600), xi.zones.Periqia.instances." +
                "shades_of_vengeance)) .. ' ' .. tostring(rawequal(GetCachedInstanceScript(25900), " +
                "xi.zones.Rala_Waterways_U.instances.behind_the_sluices)))"));
        mark0 = log.Count;
        Check("c5 p1: a hook called from Lua runs the C# (both onInstanceProgressUpdates below 10: no reply, no line)",
            "0 0|", Lua("report(select('#', GetCachedInstanceScript(5600).onInstanceProgressUpdate(nil, 9)) .. " +
                        "' ' .. select('#', GetCachedInstanceScript(25900).onInstanceProgressUpdate(nil, 9)))") +
                    "|" +
                    string.Join(" | ", log.Skip(mark0).Where(l => l.StartsWith("quests: "))));
        C5World();
        zone.InitializeInstances();
        Check("c5 p1: the Lua instance beside them is its file's table", $"lua @./{C5ExterminationFile}",
            C5Cached(C5Extermination));

        // the twin bound by a later pass: the proxy replaces the Lua table
        int mark = log.Count;
        var labels = new System.Collections.Generic.List<string>();
        zone.HandlerCalled = (k, l) => { if (k == C5ExterminationKey) labels.Add(l); };
        zone.TestQuestScripts.Add(new C5Twin());
        Lua("InteractionGlobal.reload(true)");
        Check("c5 p1: a C# twin bound by a later pass: its proxy is the cached script, the Lua table gone from the " +
              "slot",
            "csharp entryRequirements,onEventFinish,onInstanceProgressUpdate,registryRequirements True",
            $"{C5Cached(C5Extermination)} {zone.InstanceScriptBound(C5ExterminationKey)}");
        Check("c5 p1: ... its hooks answer from C#, each reaching its label",
            "true false|instance:registryRequirements,instance:entryRequirements",
            Lua($"local s = GetCachedInstanceScript({C5Extermination}) " +
                "report(tostring(s.registryRequirements(player)) .. ' ' .. tostring(s.entryRequirements(player)))") +
            "|" + string.Join(",", labels));
        Check("c5 p1: ... a hook that throws is logged and raises its error, as a Lua hook's would (review N3)",
            $"false|quests: {C5ExterminationKey} onInstanceProgressUpdate: c5 twin progress 7|" +
            $"quests: {C5ExterminationKey} onInstanceProgressUpdate: c5 twin progress 7",
            Lua($"local ok, e = pcall(GetCachedInstanceScript({C5Extermination}).onInstanceProgressUpdate, nil, 7) " +
                "report(tostring(ok) .. '|' .. tostring(e))") + "|" +
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains("c5 twin progress"))));
        zone.HandlerCalled = null;

        // CSHARP_QUESTS_OFF with the Lua file there: the file in charge
        C5World(C5ExterminationKey);
        zone.TestQuestScripts.Add(new C5Twin());
        Lua("InteractionGlobal.reload(true)");
        zone.InitializeInstances();
        Check("c5 p1: CSHARP_QUESTS_OFF with the Lua file there: the file's table, the twin not bound",
            $"lua @./{C5ExterminationFile} False",
            $"{C5Cached(C5Extermination)} {zone.InstanceScriptBound(C5ExterminationKey)}");

        // CSHARP_QUESTS_OFF with the Lua file gone: logged, kept in C#
        mark = log.Count;
        NewWorld("instance.periqia.shades_of_vengeance");
        zone.InitializeInstances();
        Check("c5 p1: CSHARP_QUESTS_OFF with the Lua file gone: logged, the port stays in C#",
            $"quests: instance.periqia.shades_of_vengeance in CSHARP_QUESTS_OFF has no Lua file; it stays in C# | " +
            $"csharp {nine}",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains("CSHARP_QUESTS_OFF has no Lua file")).Distinct()) +
            " | " + C5Cached(5600));

        // the assaults pin: a twin of scripts/assaults, its file absent
        C5World();
        zone.TestQuestScripts.Add(new C5Twin(assault: true));
        Lua("InteractionGlobal.reload(true)");
        zone.InitializeInstances();
        Check("c5 p1: an assault's Filename pinned to scripts/assaults with no file there: the proxy at " +
              "xi.assaults.<zone>.<name> is the cached script, the zones file never loaded",
            "csharp entryRequirements,onEventFinish,onInstanceProgressUpdate,registryRequirements true true",
            C5Cached(C5Extermination) + " " +
            Lua($"report(tostring(rawequal(GetCachedInstanceScript({C5Extermination}), " +
                "xi.assaults.Ilrusi_Atoll.extermination)) .. ' ' .. " +
                // xi.zones itself may be nil: since C5 I2's deletions (on I1's) no zones-path Lua instance file is
                // left, and this world (C5World) places no discovered port's proxy there
                "tostring(xi.zones == nil or xi.zones.Ilrusi_Atoll == nil or " +
                "xi.zones.Ilrusi_Atoll.instances == nil or " +
                "xi.zones.Ilrusi_Atoll.instances.extermination == nil))"));

        // the refusals
        C5World();
        mark = log.Count;
        zone.TestQuestScripts.Add(new C5MutableTwin());
        Lua("InteractionGlobal.reload(true)");
        zone.InitializeInstances();
        Check("c5 p1: a mutable field refused with the Lua file there: logged, the file in charge",
            $"quests: {C5ExterminationKey} not registered: mutable field C5MutableTwin.runs_: a run's state goes in " +
            $"its local vars | lua @./{C5ExterminationFile}",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains("mutable field")).Distinct()) + " | " +
            C5Cached(C5Extermination));
        C5World();
        mark = log.Count;
        zone.TestQuestScripts.Add(new C5Twin(name: "no_such_run"));
        Lua("InteractionGlobal.reload(true)");
        Check("c5 p1: an instance_list row of another name, no Lua file: the no-fallback line, QuestLoadFailures",
            "quests: C# instance instance.ilrusi_atoll.no_such_run failed to load and has no Lua fallback: " +
            $"instance_list row {C5Extermination} is Ilrusi_Atoll/extermination, not Ilrusi_Atoll/no_such_run | " +
            "instance.ilrusi_atoll.no_such_run",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains("no Lua fallback")).Distinct()) + " | " +
            string.Join(",", zone.QuestLoadFailures));
        RunC5InstanceRepasses();
        zone.TestQuestScripts.Clear();
        NewWorld();
    }

    private const string C5Modules = "../tests/XI.Verify.QuestScripts.Live/C5Modules";

    // review S2 and N2: a module override of a C# instance script's hook, through the bridge's placements (the first,
    // a run's, a later pass's new proxy), and a later pass that lets a bound script go (C# back to Lua)
    private static void RunC5InstanceRepasses()
    {
        var labels = new System.Collections.Generic.List<string>();
        // one call of the cached script's onEventFinish: pcall's result, the override's count, and the twin's label
        string Call()
        {
            labels.Clear();
            return Lua($"c5p1Wraps = 0 local ok, e = pcall(GetCachedInstanceScript({C5Extermination}).onEventFinish, " +
                       "nil, 1, 0, nil) report(tostring(ok) .. ' ' .. tostring(c5p1Wraps) .. ' ' .. tostring(e))") +
                   " " + labels.Count(l => l == "instance:onEventFinish");
        }
        string Field(string file) => Lua($"local f = GetCachedInstanceScript({C5Extermination}).onEventFinish " +
            $"report(tostring(debug.getinfo(f, 'S').source:find('{file}', 1, true) ~= nil))");
        foreach (var (assault, file) in new[] { (true, "assault_super.lua"), (false, "zones_super.lua") })
        {
            string kind = assault ? "an assault twin" : "a zones twin";
            worldModuleLines_ = new[] { C5Modules + "/" + file };
            C5World();
            zone.HandlerCalled = (k, l) => { if (k == C5ExterminationKey) labels.Add(l); };
            zone.TestQuestScripts.Add(new C5Twin(assault));
            Lua("InteractionGlobal.reload(true)");
            zone.InitializeInstances();
            string first = Call();
            zone.CacheInstanceForRunForTest(C5Extermination);
            string second = Call();
            zone.CacheInstanceForRunForTest(C5Extermination);
            string third = Call();
            Lua("InteractionGlobal.reload(true)");
            string repass = Call();
            Check($"c5 p1: a module override of {kind}'s hook: super reaches the C# hook once per call on the first " +
                  "placement, on two runs' and after a later pass's new proxy (the override still the field)",
                "true 1 nil 1 / true 1 nil 1 / true 1 nil 1 / true 1 nil 1 true",
                $"{first} / {second} / {third} / {repass} {Field(file)}");
            zone.HandlerCalled = null;
        }
        worldModuleLines_ = CommittedModuleLines;

        // C# back to Lua in one world: the twin bound, then let go by a later pass
        C5World();
        zone.TestQuestScripts.Add(new C5Twin());
        Lua("InteractionGlobal.reload(true)");
        zone.InitializeInstances();
        string bound = $"{C5Cached(C5Extermination)} {zone.InstanceScriptBound(C5ExterminationKey)}";
        zone.TestQuestScripts.Clear();
        Lua("InteractionGlobal.reload(true)");
        Check("c5 p1: a later pass that lets a bound twin go puts the Lua file's table back (review N2)",
            "csharp entryRequirements,onEventFinish,onInstanceProgressUpdate,registryRequirements True | " +
            $"lua @./{C5ExterminationFile} False",
            $"{bound} | {C5Cached(C5Extermination)} {zone.InstanceScriptBound(C5ExterminationKey)}");
    }
}
