using System;
using System.IO;
using System.Linq;
using XI.Zone;

// quest rework C3 B2 (the Q4 review's M4): the C# battlefields run a module's override of the Lua battlefield classes
// through one seam only, Battlefield.onBattlefieldEnter (PR1, IBattlefieldEngine.ModuleOverride). A module that
// overrides any other method of Battlefield, BattlefieldQuest or BattlefieldMission would reach the Lua contents and
// be skipped by every C# one, so the loader logs it as an error (ZoneHost.ReportUnseamedBattlefieldOverrides; a golden
// flow that loads such a module fails on it). The test modules B2Modules/overrides.lua (the seamed method, a
// Battlefield method, a BattlefieldQuest one, a BattlefieldMission one and an xi.battlefield function) and
// B2Modules/disabled.lua (a module whose condition is false, overriding Battlefield.onEntryTrade) through the host's
// loader: one error line for each of the three unseamed class methods, none for the others
internal static partial class Program
{
    private const string B2Modules = "../tests/XI.Verify.QuestScripts.Live/B2Modules";

    private static void RunC3B2Overrides()
    {
        Console.WriteLine("quest rework C3 B2: a module override of a battlefield method the C# battlefields skip");
        worldModuleLines_ = Array.Empty<string>();
        NewWorld();
        int errorMark = errorLog.Count;
        zone.ModuleInitLines = new[] { B2Modules + "/overrides.lua", B2Modules + "/disabled.lua" };
        zone.LoadLuaModules();
        var loader = zone.LuaModules;
        string Line(string target, string module = "c3_b2_battlefield_overrides") =>
            $"modules: overrides.lua: module {module} overrides {target}, which the C# battlefields skip: only " +
            "Battlefield.onBattlefieldEnter runs through their seam (IBattlefieldEngine.ModuleOverride)";
        var expected = new[]
        {
            Line("Battlefield.checkRequirements"), Line("BattlefieldMission.onEventFinishWin"),
            Line("BattlefieldQuest.onBattlefieldEnter"),
        };
        var ours = errorLog.Skip(errorMark).Where(l => l.StartsWith("modules: ", StringComparison.Ordinal)).ToList();
        Check("c3 B2: the loader's errors: one per enabled override of a battlefield class method other than " +
              "Battlefield.onBattlefieldEnter (the xi.battlefield function and the disabled module's none)",
              string.Join(" / ", expected.OrderBy(l => l, StringComparer.Ordinal)),
              string.Join(" / ", ours.OrderBy(l => l, StringComparer.Ordinal)));
        Check("c3 B2: the same lines in the loader's Errors (what a golden flow's module line fails on)", "3",
              loader.Errors.Count(l => expected.Contains(l)).ToString());
        Check("c3 B2: the overrides are in effect (both modules registered, the first enabled with its five, the " +
              "second not)", "c3_b2_battlefield_overrides:True:5 c3_b2_battlefield_disabled:False:0",
              string.Join(" ", loader.Modules.Where(m => m.Name.StartsWith("c3_b2_", StringComparison.Ordinal))
                  .Select(m => $"{m.Name}:{m.Enabled}:{m.EnabledCount}")));
        Check("c3 B2: the predicate (the seamed method, the three classes, another table)",
              "False True True True False False",
              string.Join(" ", new[]
              {
                  "Battlefield.onBattlefieldEnter", "Battlefield.onEntryTrade", "BattlefieldQuest.onBattlefieldEnter",
                  "BattlefieldMission.checkRequirements", "xi.battlefield.onBattlefieldEnter",
                  "Battlefields.onBattlefieldEnter",
              }.Select(ZoneHost.UnseamedBattlefieldOverride)));
        // a second load in the same world (the golden harness loads a flow's modules after the world's): only its own
        // overrides are reported, not the first load's again
        int secondMark = errorLog.Count;
        zone.ModuleInitLines = new[] { B2Modules + "/disabled.lua" };
        zone.LoadLuaModules();
        Check("c3 B2: a second load of the disabled module alone: no line (the first load's overrides not again)", "",
              string.Join(" / ", errorLog.Skip(secondMark)
                  .Where(l => l.StartsWith("modules: ", StringComparison.Ordinal))));
        // the lines these checks made the loader log on purpose are dropped; the closing checks read the rest
        foreach (var l in expected)
        {
            log.RemoveAll(x => x == l);
            errorLog.RemoveAll(x => x == l);
        }
        worldModuleLines_ = CommittedModuleLines;
        NewWorld();
        RunC3B2CommittedModules();
    }

    // the B2 review's finding 2: the error above fails a golden flow only when the flow loads the module, so every
    // committed module file (modules/**/*.lua) goes through the host's loader here, in a scratch world: no override
    // any of them declares, enabled or not (the loader keeps a disabled module's and a disabled case's overrides too),
    // names a battlefield class method other than the seamed one. testimony_single_use.lua's
    // Battlefield.onBattlefieldEnter is the one that names the seamed method (the Finale F0 design's section 4 relies
    // on it). Every file whose text calls addOverride must have declared one, so a module that fails to load here is
    // not passed unseen
    private static void RunC3B2CommittedModules()
    {
        string dir = Path.Combine(Path.GetDirectoryName(dataDir_), "modules");
        var files = Directory.EnumerateFiles(dir, "*.lua", SearchOption.AllDirectories)
            .Select(p => Path.GetRelativePath(dir, p).Replace('\\', '/'))
            .Where(p => p != "module_utils.lua")
            .OrderBy(p => p, StringComparer.Ordinal).ToList();
        worldModuleLines_ = Array.Empty<string>();
        NewWorld();
        int logMark = log.Count, errorMark = errorLog.Count;
        zone.ModuleInitLines = files.ToArray();
        zone.LoadLuaModules();
        var loader = zone.LuaModules;
        var declared = loader.Overrides.ToList();
        Console.WriteLine($"  {files.Count} module files, {loader.Modules.Count} modules, {declared.Count} overrides " +
                          "declared");
        Check("c3 B2: every committed module: no override of a battlefield class method the C# battlefields skip", "",
              string.Join(" | ", declared.Where(o => ZoneHost.UnseamedBattlefieldOverride(o.Name))
                  .Select(o => $"{o.Filename}: {o.Name}")));
        Check("c3 B2:   ... and no loader line for one", "",
              string.Join(" | ", errorLog.Skip(errorMark).Where(l => l.Contains("which the C# battlefields skip"))));
        Check("c3 B2:   the seamed method's one override: testimony_single_use.lua's", "testimony_single_use.lua",
              string.Join(" ", declared.Where(o => o.Name == ZoneHost.SeamedBattlefieldOverride)
                  .Select(o => o.Filename)));
        var registered = loader.Modules.Where(m => m.Declared > 0)
            .Select(m => m.Path.Replace('\\', '/')).ToHashSet(StringComparer.Ordinal);
        Check("c3 B2:   every file that calls addOverride declared an override (none failed to load unseen)", "",
              string.Join(" | ", files.Where(f => File.ReadAllText(Path.Combine(dir, f)).Contains("addOverride") &&
                                                  !registered.Contains("./modules/" + f))));
        // the scratch load's own lines dropped (its modules are not this suite's); the closing checks read the rest
        log.RemoveRange(logMark, log.Count - logMark);
        errorLog.RemoveRange(errorMark, errorLog.Count - errorMark);
        worldModuleLines_ = CommittedModuleLines;
        NewWorld();
    }
}
