// XI.Quests -- Lua global functions whose bodies are C# (quest rework C5 K1). A framework file of scripts/globals that
// NPC and mob scripts call by name (xi.campaign.sigilOnTrigger) keeps its Lua name: the port lists the names, and the
// bridge (ZoneHost.LuaGlobalPorts.cs) puts a C# function at each one the Lua no longer defines. The C4 pattern for
// xi.roe.onRecordTrigger, made general: one port per framework file, any number of functions, one coverage key.
using System;
using System.Collections.Generic;
using System.Linq;

namespace XI.Quests.Authoring
{
    // the arguments a Lua global takes, as its callers pass them: the context's player, npc, csid and option come from
    // these positions; any further argument is read by position (ILuaGlobalCall.Number)
    public enum LuaGlobalShape
    {
        // (player, ...)
        Player,
        // (player, npc, ...): an onTrigger's
        PlayerNpc,
        // (player, csid, option, npc, ...): an onEventUpdate's or onEventFinish's
        PlayerCsidOptionNpc,
        // (player, npc, trade, ...): an onTrade's (the context's Trade is the trade there)
        PlayerNpcTrade,
    }

    // one call of a ported Lua global
    public interface ILuaGlobalCall
    {
        // the handler's context over the call's arguments (Player, Npc, Csid, Option, Text, Settings, Zone). It has no
        // quest or mission: Q.Quest and Q.Mission throw
        IQuestContext Q { get; }
        // the call's argument at a position (1 is the first) as a number, null when it is nil or not a number
        double? Number(int position);
        // the number of arguments the call passed
        int ArgCount { get; }
        // the coverage gate's label of an arm the body took (one of the port's Labels)
        void Reached(string label);
        // a facet of the host beyond the context, by its interface (quest rework C5 O1: IAssaultTables, the assault
        // tables over the live Lua); a host that has none of that type throws. Valid only during the call: it holds
        // the call's Lua state and its stack slot 1 (the player), so do not keep it, or anything it returns that reads
        // the Lua, past the body
        T Facet<T>() where T : class;
    }

    // a Lua global function and its C# body. The body's result is what the Lua function returns: null for nothing,
    // else an int, a double or a bool (one value)
    public sealed class LuaGlobalFunction
    {
        public LuaGlobalFunction(string path, LuaGlobalShape shape, Func<ILuaGlobalCall, object> body)
        {
            Path = path ?? throw new ArgumentNullException(nameof(path));
            Shape = shape;
            Body = body ?? throw new ArgumentNullException(nameof(body));
        }

        // the dotted Lua name, xi.campaign.sigilOnTrigger
        public string Path { get; }
        public LuaGlobalShape Shape { get; }
        public Func<ILuaGlobalCall, object> Body { get; }
        // the coverage label every call reports: the last part of the name (sigilOnTrigger)
        public string Label => Path.Substring(Path.LastIndexOf('.') + 1);
    }

    // the C# port of one framework file's Lua globals. The file may stay for what is not ported (campaign.lua's enums):
    // the bridge looks at the globals, not the file. While the Lua defines every listed global the Lua runs (a record
    // on Lua); when it defines none the C# functions are put there; a file that defines some of them only is a half
    // port and refused at the start (ZoneHost.LuaGlobalPortProblems)
    public abstract class LuaGlobalPort
    {
        // the coverage key its flows count under (campaign): a flow keyed <CoverageKey>.<topic> is the port's
        public abstract string CoverageKey { get; }
        // the file the Lua functions were in, from the csharp folder (scripts/globals/campaign.lua): a record on Lua
        // takes it from the commit
        public abstract string LuaFile { get; }
        public abstract IReadOnlyList<LuaGlobalFunction> Functions { get; }
        // the arms the bodies report (ILuaGlobalCall.Reached), beside each function's own label
        public abstract IReadOnlyList<string> ArmLabels { get; }

        // every label of the coverage gate: each function's, then the arms', in declaration order
        public IReadOnlyList<string> CoverageLabels()
        {
            var labels = new List<string>();
            foreach (var f in Functions) labels.Add(f.Label);
            labels.AddRange(ArmLabels);
            return labels;
        }

        // the problems of a set of ports, one line each (none: empty): a coverage key two ports share, one that is
        // another's dotted prefix (assault and assault.x: their flows' keys would split between them), a function path
        // two ports name. The bridge lists them with the half ports (the golden startup gate fails on them)
        public static IEnumerable<string> SetProblems(IReadOnlyList<LuaGlobalPort> ports)
        {
            for (int i = 0; i < ports.Count; i++)
                for (int j = 0; j < ports.Count; j++)
                {
                    string a = ports[i].CoverageKey, b = ports[j].CoverageKey;
                    if (i < j && a == b) yield return $"ports: two ports have the coverage key {a}";
                    else if (i != j && b.StartsWith(a + ".", StringComparison.Ordinal))
                        yield return $"ports: {a} is a prefix of {b} (their flows' keys would split)";
                }
            foreach (var g in ports.SelectMany(p => p.Functions.Select(f => (p.CoverageKey, f.Path)))
                                   .GroupBy(x => x.Path, StringComparer.Ordinal).Where(g => g.Count() > 1))
                yield return $"ports: {g.Key} is named by {string.Join(" and ", g.Select(x => x.CoverageKey))}";
        }

        // whether the key clashes with the port's: the key itself or one of its flows' (<CoverageKey>.<topic>). A
        // container's key (a quest's, a mission's, a battlefield's, an instance's) must not, or its flows would count
        // under the port
        public bool ClashesWith(string key) => key == CoverageKey || OwnsFlowKey(key);

        // whether a flow key is this port's: <CoverageKey>.<topic>
        public bool OwnsFlowKey(string key) =>
            key != null && key.StartsWith(CoverageKey + ".", StringComparison.Ordinal);
    }
}
