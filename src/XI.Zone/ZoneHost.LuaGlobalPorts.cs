using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;
using XI.Script;

namespace XI.Zone
{
    // The seam for Lua globals whose bodies are C# (quest rework C5 K1; the C4 pattern of xi.roe.onRecordTrigger made
    // general): each XI.QuestContent.LuaGlobalPorts port names the Lua functions of one framework file. After the
    // global scripts ran (InitScripts, before the modules), a port whose functions the Lua defines runs on Lua, as it
    // always did (a record on Lua, the file from its commit); one whose functions the Lua defines none of gets a C#
    // function at each name, so every NPC and mob script that calls xi.campaign.sigilOnTrigger reaches C# unchanged. A
    // file that defines some of them only is a half port: nothing is installed and LuaGlobalPortProblems says so (the
    // golden startup gate fails on it). Each call reports its function's label, and the body its arms, to the coverage
    // gate (HandlerCalled, under the port's CoverageKey). A port's file may stay for what it keeps (campaign.lua's
    // enums); when the file watcher runs it again (it makes its table anew), the port's functions go back
    // (ReinstallLuaGlobalPorts).
    public sealed partial class ZoneHost
    {
        private readonly Dictionary<string, bool> luaGlobalPortOnLua_ =
            new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly List<string> luaGlobalPortProblems_ = new List<string>();

        // test only: more ports, installed with the shipped ones at the next InitScripts
        public List<LuaGlobalPort> TestLuaGlobalPorts { get; } = new List<LuaGlobalPort>();

        // every port of this host: XI.QuestContent's, then the test ones
        public IEnumerable<LuaGlobalPort> LuaGlobalPortList =>
            QuestContent.LuaGlobalPorts.All.Concat(TestLuaGlobalPorts);

        // the port whose coverage key is the key, or whose flows' keys (<CoverageKey>.<topic>) it is; null for none
        public LuaGlobalPort LuaGlobalPortOf(string key) =>
            LuaGlobalPortList.FirstOrDefault(p => p.CoverageKey == key || p.OwnsFlowKey(key));

        // whether the Lua runs the port (its file defines its functions); false once its C# functions are installed
        public bool LuaGlobalPortOnLua(string coverageKey) =>
            luaGlobalPortOnLua_.TryGetValue(coverageKey, out bool lua) && lua;

        // the half ports of the last install, one line each
        public IReadOnlyList<string> LuaGlobalPortProblems => luaGlobalPortProblems_;

        private void InstallLuaGlobalPorts()
        {
            luaGlobalPortOnLua_.Clear();
            luaGlobalPortProblems_.Clear();
            var ports = LuaGlobalPortList.ToList();
            luaGlobalPortProblems_.AddRange(LuaGlobalPort.SetProblems(ports));
            foreach (string line in luaGlobalPortProblems_) log_($"lua globals: {line}");
            foreach (var port in ports) InstallLuaGlobalPort(port);
        }

        // the file watcher ran a scripts/globals file again (its require name, scripts/globals/campaign): the ports of
        // that file are decided and installed again
        private void ReinstallLuaGlobalPorts(string requireName)
        {
            foreach (var port in LuaGlobalPortList.Where(p => p.LuaFile == requireName + ".lua"))
            {
                luaGlobalPortProblems_.RemoveAll(line =>
                    line.StartsWith(port.CoverageKey + ":", StringComparison.Ordinal));
                InstallLuaGlobalPort(port);
            }
        }

        private void InstallLuaGlobalPort(LuaGlobalPort port)
        {
            var defined = port.Functions.Where(f => LuaGlobalIsFunction(f.Path)).Select(f => f.Path).ToList();
            if (defined.Count == port.Functions.Count)
            {
                luaGlobalPortOnLua_[port.CoverageKey] = true;
                log_($"lua globals: {port.CoverageKey} runs on Lua " +
                     $"({port.LuaFile} defines its {defined.Count} functions)");
                return;
            }
            if (defined.Count > 0)
            {
                luaGlobalPortOnLua_[port.CoverageKey] = true;
                string line = $"{port.CoverageKey}: half ported: the Lua defines {string.Join(", ", defined)} " +
                              "and not " + string.Join(", ", port.Functions.Select(f => f.Path).Except(defined));
                luaGlobalPortProblems_.Add(line);
                log_($"lua globals: {line}; nothing installed");
                return;
            }
            luaGlobalPortOnLua_[port.CoverageKey] = false;
            foreach (var f in port.Functions) SetLuaGlobal(f.Path, LuaGlobalFunctionOf(port, f));
        }

        // whether the dotted path is a function (a missing table on the way is nil)
        private bool LuaGlobalIsFunction(string path)
        {
            int top = lua_.Top;
            try
            {
                lua_.GetPath(path);
                return lua_.IsFunction(-1);
            }
            finally
            {
                lua_.SetTop(top);
            }
        }

        // the dotted path set to the function, each missing table on the way made
        private void SetLuaGlobal(string path, LuaFunction fn)
        {
            var parts = path.Split('.');
            int top = lua_.Top;
            try
            {
                lua_.GetGlobal(parts[0]);
                if (!lua_.IsTable(-1))
                {
                    lua_.Pop(1);
                    lua_.NewTable();
                    lua_.PushValue(-1);
                    lua_.SetGlobal(parts[0]);
                }
                for (int i = 1; i < parts.Length - 1; i++)
                {
                    lua_.GetField(-1, parts[i]);
                    if (!lua_.IsTable(-1))
                    {
                        lua_.Pop(1);
                        lua_.NewTable();
                        lua_.PushValue(-1);
                        lua_.SetField(-3, parts[i]);
                    }
                    lua_.Remove(-2);
                }
                lua_.PushFunction(fn);
                lua_.SetField(-2, parts[^1]);
            }
            finally
            {
                lua_.SetTop(top);
            }
        }

        // the Lua function of a C# body: the call's context, the function's label, the body, its one result
        private LuaFunction LuaGlobalFunctionOf(LuaGlobalPort port, LuaGlobalFunction f) => l =>
        {
            int args = l.Top;
            var call = new LiveLuaGlobalCall(this, l, port, f, args);
            call.Reached(f.Label);
            object result = f.Body(call);
            l.SetTop(args);
            switch (result)
            {
                case null:
                    return 0;
                case bool b:
                    l.Push(b);
                    return 1;
                case int i:
                    l.Push((double)i);
                    return 1;
                case double d:
                    l.Push(d);
                    return 1;
                default:
                    throw new InvalidOperationException($"{f.Path}: a C# body returned a {result.GetType().Name}");
            }
        };

        // one call of a ported global: its context over the arguments, as the shape places them
        private sealed class LiveLuaGlobalCall : ILuaGlobalCall
        {
            private readonly ZoneHost host_;
            private readonly LuaState l_;
            private readonly LuaGlobalPort port_;

            internal LiveLuaGlobalCall(ZoneHost host, LuaState l, LuaGlobalPort port, LuaGlobalFunction f, int args)
            {
                host_ = host;
                l_ = l;
                port_ = port;
                ArgCount = args;
                int npc = f.Shape switch
                {
                    LuaGlobalShape.PlayerNpc => 2,
                    LuaGlobalShape.PlayerCsidOptionNpc => 4,
                    LuaGlobalShape.PlayerNpcTrade => 2,
                    _ => 0,
                };
                bool evented = f.Shape == LuaGlobalShape.PlayerCsidOptionNpc;
                // an onTrade's trade (the third argument); with none passed the context's Trade throws, as in any
                // handler without one
                bool traded = f.Shape == LuaGlobalShape.PlayerNpcTrade && args >= 3 && !l.IsNil(3);
                Q = new LiveQuestContext(l, host.log_, null, f.Path, player: args >= 1 ? 1 : 0,
                                         npc: npc != 0 && args >= npc ? npc : 0, trade: traded ? 3 : 0,
                                         csid: evented ? IntArg(l, 2) : 0, option: evented ? IntArg(l, 3) : 0);
            }

            public IQuestContext Q { get; }
            public int ArgCount { get; }

            public double? Number(int position) =>
                position >= 1 && position <= ArgCount && l_.IsNumber(position) ? l_.ToNumber(position) : null;

            public void Reached(string label) => host_.HandlerCalled?.Invoke(port_.CoverageKey, label);

            public T Facet<T>() where T : class =>
                host_.LuaGlobalFacet(typeof(T), l_) as T ??
                throw new InvalidOperationException($"no host facet {typeof(T).Name} for a Lua global's body");

            // an event's csid or option: the number as the engine passed it (a uint32), 0 when not a number
            private static int IntArg(LuaState l, int position) =>
                l.IsNumber(position) ? unchecked((int)l.ToIntegral(position)) : 0;
        }
    }
}
