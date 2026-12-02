using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

// quest rework C3 PR1: modules/era/lua/globals/testimony_single_use.lua overrides Battlefield.onBattlefieldEnter (the
// framework's method, through module_utils.lua's applyOverride). A Lua content reaches the override through its
// metatable; a C# content's proxy runs the C# hook, and the C# framework's OnBattlefieldEnter runs the Lua override
// chain with the C# framework as its last super (IBattlefieldEngine.ModuleOverride). The same entry on the Balga's
// Dais fixture (C2Battlefields.cs, V_FORMATION: Shattering Stars (MNK)'s fields on a constant no Lua file and no C#
// battlefield names, its Lua file listed from Fixtures/), the Lua file and a test-only C# copy of its fields, with the
// module loaded and without it, over a fake player and battlefield that log each call: the C# content makes the Lua
// content's calls in both worlds, and under the module the Monk's Testimony is fully worn (2 uses the module's, the
// third the framework's: 1 left shown, 0 left). Until quest rework C3 B0 the Lua content was
// Balgas_Dais/shattering_stars_mnk.lua, which part 2 deletes
internal static partial class Program
{
    private const string TestimonyModule = "era/lua/globals/testimony_single_use.lua";

    // the Balga's Dais fixture's :new fields as its Lua file gives them (Shattering Stars (MNK)'s on index 18)
    private sealed class MnkTestimonyBattlefield : BattlefieldScript
    {
        public MnkTestimonyBattlefield() : base(BalgaFixtureConst) { }

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = QC.Zone.BalgasDais, BattlefieldId = BalgaFixtureId, MaxPlayers = 1,
            LevelCapSetting = "MAX_LEVEL", AllowSubjob = false, CleanupDebuffs = true, TimeLimit = 10 * 60,
            Index = 18, EntryNpcs = new[] { "BC_Entrance" }, ExitNpcs = new[] { "Burning_Circle" },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { QC.Item.MonksTestimony },
                WearMessage = QC.Text.BalgasDais.TESTIMONY_WEARS,
                WornMessage = QC.Text.BalgasDais.TESTIMONY_IS_TORN,
            },
        };
    }

    // contents[114]:onBattlefieldEnter(player, battlefield) over fakes: the player (id 9001, holding the testimony at
    // wear 0) and the battlefield (initiator 9001) log each method called with its arguments
    private static string TestimonyEntry() => Lua($@"
        local said = {{}}
        local wear = 0
        local function args(...)
            local t = {{}}
            for i = 1, select('#', ...) do t[#t + 1] = tostring((select(i, ...))) end
            return table.concat(t, ',')
        end
        local answers = {{
            getID = function() return 9001 end,
            hasItem = function() return true end,
            getWornUses = function() return wear end,
            incrementItemWear = function() wear = wear + 1 return wear end,
            getInitiator = function() return 9001, 'Initiator' end,
        }}
        local function fake(kind)
            return setmetatable({{}}, {{ __index = function(t, name)
                return function(self, ...)
                    said[#said + 1] = kind .. ':' .. name .. '(' .. args(...) .. ')'
                    local answer = answers[name]
                    if answer then return answer() end
                end
            end }})
        end
        local c = xi.battlefield.contents[{BalgaFixtureId}]
        c:onBattlefieldEnter(fake('player'), fake('battlefield'))
        report(tostring(c.filename) .. '|' .. wear .. '|' .. table.concat(said, ' '))");

    // under the module: the innermost override's super (the Lua framework's own method) wrapped to count its calls in
    // pr1LuaFramework (a C# content's seam keeps the wrapper as the super of any other content)
    private const string CountLuaFramework = @"
        local f = Battlefield.onBattlefieldEnter
        local inner = nil
        while type(f) == 'function' do
            local env = getfenv(f)
            local s = type(env) == 'table' and rawget(env, 'super') or nil
            if type(s) ~= 'function' then break end
            inner = env
            f = s
        end
        local own = rawget(inner, 'super')
        pr1LuaFramework = 0
        rawset(inner, 'super', function(...)
            pr1LuaFramework = pr1LuaFramework + 1
            return own(...)
        end)";

    // the four entries: the Lua content and the C# one, without the module and with it
    private static void RunC3Testimony()
    {
        Console.WriteLine("quest rework C3 PR1: testimony_single_use on a C# battlefield");
        var got = new Dictionary<string, string>();
        foreach (bool csharp in new[] { false, true })
            foreach (bool module in new[] { false, true })
            {
                worldModuleLines_ = Array.Empty<string>();
                NewWorld();
                if (module)
                {
                    Lua("xi.settings.main.RESTRICT_CONTENT = 1 xi.settings.main.ENABLE_ABYSSEA = 0");
                    zone.ModuleInitLines = new[] { TestimonyModule };
                    zone.LoadLuaModules();
                }
                if (csharp) zone.TestQuestScripts.Add(new MnkTestimonyBattlefield());
                Lua("InteractionGlobal.reload(true)");
                string key = $"{(csharp ? "csharp" : "lua")} {(module ? "module" : "plain")}";
                if (module) Lua(CountLuaFramework);
                got[key] = TestimonyEntry();
                if (module)
                {
                    Check($"c3 PR1: {key}: the module is applied (Battlefield.onBattlefieldEnter has a super)", "true",
                          Lua("report(tostring(type(rawget(getfenv(Battlefield.onBattlefieldEnter), 'super')) == " +
                              "'function'))"));
                    // the Lua content's last super is the Lua framework's method; the C# content's is the C# one
                    Check($"c3 PR1: {key}: the Lua framework's onBattlefieldEnter ran {(csharp ? 0 : 1)} time(s)",
                          csharp ? "0" : "1", Lua("report(tostring(pr1LuaFramework))"));
                }
                zone.TestQuestScripts.Clear();
            }
        worldModuleLines_ = CommittedModuleLines;
        NewWorld();

        string lua = BalgaFixtureLuaFile;
        string cs = $"csharp:{BalgaFixtureKey}";
        int wears = TextId(QC.Zone.BalgasDais, "TESTIMONY_WEARS");
        string wearMessage(int shown, int left) =>
            $"player:messageSpecial({wears},{QC.Item.MonksTestimony},{shown},{left})";
        Check("c3 PR1: the Lua content without the module: one use (3 shown, 2 left)", $"{lua}|1|True",
              Head(got["lua plain"]) + "|" + got["lua plain"].Contains(wearMessage(3, 2)));
        Check("c3 PR1: the Lua content under the module: fully worn (1 shown, 0 left)", $"{lua}|3|True",
              Head(got["lua module"]) + "|" + got["lua module"].Contains(wearMessage(1, 0)));
        Check("c3 PR1: the C# content without the module: the Lua content's calls", $"{cs}|{Tail(got["lua plain"])}",
              got["csharp plain"]);
        Check("c3 PR1: the C# content under the module: the Lua content's calls (the module's, then the framework's)",
              $"{cs}|{Tail(got["lua module"])}", got["csharp module"]);
    }

    // quest rework C3 B1 (the PR1 review's M2): the seam's guards each pinned. The C# copy of the fixture under the
    // module, with a test override applied over the module's as module_utils.lua's applyOverride would (a fresh env
    // holding super, its __index the old function's env), so the chain is two deep:
    // - stacked: the outer override counts its runs and calls super: both run for the C# content, so the walk goes
    //   to the innermost override's env (a walk that stopped at the outer one would hand the outer's super, the
    //   module's override, to the C# framework, and the module would not wear the testimony);
    // - raises: the outer override raises before super: the seam rethrows the pcall's error, so the C# hook logs it
    //   (quests: <key> onBattlefieldEnter: ...), and neither the module nor the framework wears it;
    // - nested: for the fixture's content the outer override first enters Shattering Stars (MNK) (a C# port, 101, index
    //   5) for another fake player, then calls super: the fixture's entry texts still carry its own index, 18 (the
    //   pending super restored after the nested call);
    // - stashed: the innermost super the seam set for the call, kept and called after the entry ended: nothing runs,
    //   and the host logs that no body was pending
    private const string B1OuterOverride = @"
        local prev = Battlefield.onBattlefieldEnter
        local outer = function(self, player, battlefield)
            b1.outer = b1.outer + 1
            if b1.mode == 'raise' then
                error('b1 outer override raised')
            end
            if b1.mode == 'nested' and self.battlefieldId == @FIXTURE@ then
                xi.battlefield.contents[@MNK@]:onBattlefieldEnter(b1.other, b1.otherBf)
            end
            if b1.mode == 'stash' then
                local f = prev
                local inner = nil
                while type(f) == 'function' do
                    local env = getfenv(f)
                    local s = type(env) == 'table' and rawget(env, 'super') or nil
                    if type(s) ~= 'function' then break end
                    inner = env
                    f = s
                end
                b1.stash = rawget(inner, 'super')
            end
            return super(self, player, battlefield)
        end
        setfenv(outer, setmetatable({ super = prev }, { __index = getfenv(prev) }))
        Battlefield.onBattlefieldEnter = outer";

    // one entry of the fixture's C# copy under the two overrides in mode m: the fake player's calls, the wear, the
    // outer override's runs, and (pcall) whether it raised
    private static string B1Entry(string mode) => Lua($@"
        b1 = {{ mode = '{mode}', outer = 0 }}
        local said = {{}}
        local wear = 0
        local function args(...)
            local t = {{}}
            for i = 1, select('#', ...) do t[#t + 1] = tostring((select(i, ...))) end
            return table.concat(t, ',')
        end
        local function fake(kind, w)
            local answers = {{
                getID = function() return 9001 end,
                hasItem = function() return true end,
                getWornUses = function() return w() end,
                incrementItemWear = function() return 0 end,
                getInitiator = function() return 9001, 'Initiator' end,
            }}
            return setmetatable({{}}, {{ __index = function(t, name)
                return function(self, ...)
                    said[#said + 1] = kind .. ':' .. name .. '(' .. args(...) .. ')'
                    if name == 'incrementItemWear' and kind == 'player' then wear = wear + 1 end
                    local answer = answers[name]
                    if answer then return answer() end
                end
            end }})
        end
        b1.other = fake('other', function() return 0 end)
        b1.otherBf = fake('otherbf', function() return 0 end)
        local c = xi.battlefield.contents[{BalgaFixtureId}]
        local ok, err = pcall(c.onBattlefieldEnter, c, fake('player', function() return wear end), fake('battlefield'))
        report(tostring(ok) .. '|' .. (ok and '' or tostring(err):gsub('^.*: ', '')) .. '|' .. wear .. '|' ..
               b1.outer .. '|' .. table.concat(said, ' '))");

    private static void RunC3B1Seam()
    {
        Console.WriteLine("quest rework C3 B1: the PR1 seam's guards");
        worldModuleLines_ = Array.Empty<string>();
        NewWorld();
        Lua("xi.settings.main.RESTRICT_CONTENT = 1 xi.settings.main.ENABLE_ABYSSEA = 0");
        zone.ModuleInitLines = new[] { TestimonyModule };
        zone.LoadLuaModules();
        zone.TestQuestScripts.Add(new MnkTestimonyBattlefield());
        Lua("InteractionGlobal.reload(true)");
        Lua(B1OuterOverride.Replace("@FIXTURE@", BalgaFixtureId.ToString())
                            .Replace("@MNK@", QC.Battlefield.ShatteringStarsMnk.ToString()));
        int index = TextId(QC.Zone.BalgasDais, "ENTERING_THE_BATTLEFIELD_FOR");
        int mark = log.Count, errorMark = errorLog.Count;

        string stacked = B1Entry("stacked");
        Check("c3 B1: two module overrides stacked: both run for the C# content (the outer once, the module's wears " +
              "to 2, the C# framework the third)", "true||3|1",
              string.Join("|", stacked.Split('|').Take(4)));

        int beforeRaise = log.Count;
        string raised = B1Entry("raise");
        string raisedLog = string.Join(" / ", log.Skip(beforeRaise));
        Check("c3 B1: the outer override raises before its super: the seam rethrows it and the C# hook logs it, " +
              "nothing worn, no entry text",
              "true|0|1|False|True",
              string.Join("|", raised.Split('|').Where((_, i) => i != 1).Take(3)) + "|" +
              raised.Contains($"messageSpecial({index}") + "|" +
              (raisedLog.Contains("onBattlefieldEnter: ") && raisedLog.Contains("b1 outer override raised")));

        string nested = B1Entry("nested");
        Check("c3 B1: a C# content's entry nested in another's override chain: each runs its own body (the other " +
              "player gets Shattering Stars (MNK)'s index 5, the fixture's player its index 18)",
              $"true|True|True|False",
              string.Join("|", nested.Split('|').Take(1)) + "|" +
              nested.Contains($"other:messageSpecial({index},0,5)") + "|" +
              nested.Contains($"player:messageSpecial({index},0,18)") + "|" +
              nested.Contains($"player:messageSpecial({index},0,5)"));

        B1Entry("stash");
        int beforeStash = log.Count;
        string late = Lua($@"
            local said = {{}}
            local p = setmetatable({{}}, {{ __index = function(t, name)
                return function() said[#said + 1] = name end
            end }})
            local c = xi.battlefield.contents[{BalgaFixtureId}]
            local ok = pcall(b1.stash, c, p, p)
            report(tostring(ok) .. '|' .. table.concat(said, ' '))");
        Check("c3 B1: the seam's super kept and called after its entry ended: no error, nothing run, the host logs " +
              "that no body was pending",
              "true||quests: a C# battlefield's module super ran with no body pending",
              late + "|" + string.Join(" / ", log.Skip(beforeStash)));

        // the lines these checks made the host log on purpose are dropped, so the closing checks read the rest
        log.RemoveRange(mark, log.Count - mark);
        errorLog.RemoveRange(errorMark, errorLog.Count - errorMark);
        zone.TestQuestScripts.Clear();
        worldModuleLines_ = CommittedModuleLines;
        NewWorld();
    }

    // a TestimonyEntry result's file and wear count; the rest after the file
    private static string Head(string entry)
    {
        var parts = entry.Split('|');
        return parts.Length < 2 ? entry : $"{parts[0]}|{parts[1]}";
    }

    private static string Tail(string entry)
    {
        int at = entry.IndexOf('|');
        return at < 0 ? entry : entry.Substring(at + 1);
    }
}
