using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;
using XI.Script;
using QC = XI.QuestContent;

// quest rework C5 K1: the seam for Lua globals whose bodies are C# (ZoneHost.LuaGlobalPorts.cs) on the live bridge. A
// test port (ZoneHost.TestLuaGlobalPorts) at names no Lua defines is installed: each shape's player, npc, csid and
// option, an argument by position, each result kind (nothing, an int, a double, a bool), the labels reported under its
// key, and a body's throw as a Lua error. A port whose names the Lua defines runs on Lua, untouched; one the Lua
// defines in part is refused and installs nothing. The shipped campaign port runs on C# with campaign.lua's enums
// kept, and the file watcher's re-run of campaign.lua (its table made anew) puts the C# functions back
internal static partial class Program
{
    // the next worlds' test ports (NewWorld adds them before InitScripts)
    private static IReadOnlyList<LuaGlobalPort> worldGlobalPorts_ = Array.Empty<LuaGlobalPort>();

    private sealed class K1TestPort : LuaGlobalPort
    {
        private readonly string key_;
        private readonly LuaGlobalFunction[] functions_;

        public K1TestPort(string key, params LuaGlobalFunction[] functions)
        {
            key_ = key;
            functions_ = functions;
        }

        public override string CoverageKey => key_;
        public override string LuaFile => "scripts/globals/k1_none.lua";
        public override IReadOnlyList<LuaGlobalFunction> Functions => functions_;
        public override IReadOnlyList<string> ArmLabels { get; } = new[] { "arm:one" };
    }

    private static readonly K1TestPort K1Live = new K1TestPort("k1live",
        new LuaGlobalFunction("xi.k1live.event", LuaGlobalShape.PlayerCsidOptionNpc, c =>
        {
            c.Reached("arm:one");
            return (double)(c.Q.Csid * 1000 + c.Q.Option) + (c.Q.Npc != null ? 0.5 : 0);
        }),
        new LuaGlobalFunction("xi.k1live.option", LuaGlobalShape.PlayerCsidOptionNpc,
            c => (double)unchecked((uint)c.Q.Option)),
        new LuaGlobalFunction("xi.k1live.npc", LuaGlobalShape.PlayerNpc, c => c.Q.Npc?.Id ?? -1),
        new LuaGlobalFunction("xi.k1live.extra", LuaGlobalShape.Player, c => c.Number(2) is double d ? d : -1.0),
        new LuaGlobalFunction("xi.k1live.count", LuaGlobalShape.Player, c => c.ArgCount),
        new LuaGlobalFunction("xi.k1live.none", LuaGlobalShape.Player, c => null),
        new LuaGlobalFunction("xi.k1live.zone", LuaGlobalShape.Player, c => (int)c.Q.Zone),
        new LuaGlobalFunction("xi.k1live.held", LuaGlobalShape.Player, c => c.Q.Player.HasKeyItem(924)),
        new LuaGlobalFunction("xi.k1live.throws", LuaGlobalShape.Player,
            c => throw new InvalidOperationException("k1 body threw")),
        // the K1 review's N3: a port's context has no quest or mission
        new LuaGlobalFunction("xi.k1live.quest", LuaGlobalShape.Player, c => c.Q.Quest != null),
        new LuaGlobalFunction("xi.k1live.mission", LuaGlobalShape.Player, c => c.Q.Mission != null));

    // names the Lua defines (extravaganza.lua): it runs on Lua
    private static readonly K1TestPort K1OnLua = new K1TestPort("k1lua",
        new LuaGlobalFunction("xi.extravaganza.campaignActive", LuaGlobalShape.Player, c => 7));

    // one name the Lua defines and one it does not: a half port
    private static readonly K1TestPort K1Half = new K1TestPort("k1half",
        new LuaGlobalFunction("xi.extravaganza.campaignActive", LuaGlobalShape.Player, c => 7),
        new LuaGlobalFunction("xi.k1half.missing", LuaGlobalShape.Player, c => 8));

    private static void RunC5K1Seam()
    {
        Console.WriteLine("quest rework C5 K1: the Lua global port seam");
        uint id = CharIds[0];
        Cleanup(db, id);
        Fixture(id, QC.Zone.BastokMarketsS, -248.5f, 0f, 81.2f, 0);
        worldGlobalPorts_ = new LuaGlobalPort[] { K1Live, K1OnLua, K1Half };
        var reached = new List<string>();
        try
        {
            NewWorld();
            Login();
            zone.HandlerCalled = (k, label) =>
            {
                if (k.StartsWith("k1", StringComparison.Ordinal)) reached.Add($"{k}:{label}");
            };
            K1SeamInstalled(reached);
            K1SeamRefusals();
            K1SeamCampaign();
        }
        finally
        {
            zone.HandlerCalled = null;
            zone.DisableFileWatcher();
            worldGlobalPorts_ = Array.Empty<LuaGlobalPort>();
            Logout();
            Cleanup(db, id);
            NewWorld();
        }
    }

    // a function's kind: C# (the bridge's wrapper chunk, LuaState's xi_wrap) or Lua
    private const string K1Kind =
        "local function kind(f) return debug.getinfo(f, 'S').source == '=xi_wrap' and 'C#' or 'Lua' end ";

    private static void K1SeamInstalled(List<string> reached)
    {
        Check("c5 k1 seam: a port at names no Lua defines runs on C#, its functions C functions", "False C# C#",
              $"{zone.LuaGlobalPortOnLua("k1live")} " +
              Lua(K1Kind + "report(kind(xi.k1live.event) .. ' ' .. kind(xi.k1live.none))"));
        Check("c5 k1 seam: (player, csid, option, npc): the csid and option, the npc there",
              "13001.5", Lua("report(tostring(xi.k1live.event(player, 13, 1, player)))"));
        Check("c5 k1 seam: ... no npc", "110514", Lua("report(tostring(xi.k1live.event(player, 110, 514)))"));
        Check("c5 k1 seam: ... an option past int32 (the engine passes a uint32) reaches the body as its bits",
              "2147483649", Lua("report(string.format('%d', xi.k1live.option(player, 0, 2147483649)))"));
        Check("c5 k1 seam: (player, npc): the npc's id; none: -1", $"{CharId} true",
              Lua("report(tostring(xi.k1live.npc(player, player)) .. ' ' .. tostring(xi.k1live.npc(player) == -1))"));
        Check("c5 k1 seam: an argument by position, a fraction kept; nil or a string: none (-1)", "7.25 true true",
              Lua("report(tostring(xi.k1live.extra(player, 7.25)) .. ' ' .. tostring(xi.k1live.extra(player) == -1) " +
                  ".. ' ' .. tostring(xi.k1live.extra(player, 'x') == -1))"));
        Check("c5 k1 seam: the number of arguments passed", "3",
              Lua("report(tostring(xi.k1live.count(player, 1, 2)))"));
        Check("c5 k1 seam: a null result returns nothing", "0",
              Lua("report(tostring(select('#', xi.k1live.none(player))))"));
        Check("c5 k1 seam: an int, a bool: one number (the char's zone, through getZoneID), one boolean",
              "number true boolean false",
              Lua("local z = xi.k1live.zone(player) local h = xi.k1live.held(player) " +
                  "report(type(z) .. ' ' .. tostring(z == player:getZoneID()) .. ' ' .. type(h) .. ' ' .. " +
                  "tostring(h))"));
        reached.Clear();
        Lua("xi.k1live.event(player, 1, 2) xi.k1live.none(player)");
        Check("c5 k1 seam: each call reports its function's label, then the body's arms, under the port's key",
              "k1live:event,k1live:arm:one,k1live:none", string.Join(",", reached));
        Check("c5 k1 seam: the coverage labels, the functions' then the arms'",
              "event,option,npc,extra,count,none,zone,held,throws,quest,mission,arm:one",
              string.Join(",", zone.HandlerLabels("k1live")));
        Check("c5 k1 seam: a body's throw is a Lua error at the call (pcall false, the message)", "false true",
              Lua("local ok, err = pcall(xi.k1live.throws, player) report(tostring(ok) .. ' ' .. tostring(" +
                  "string.find(tostring(err), 'k1 body threw', 1, true) ~= nil))"));
        Check("c5 k1 seam: q.Quest and q.Mission in a body: a Lua error that says the context has neither",
              "false true false true",
              Lua("local function says(f) local ok, err = pcall(f, player) return tostring(ok) .. ' ' .. " +
                  "tostring(string.find(tostring(err), 'context has no quest or mission', 1, true) ~= nil) end " +
                  "report(says(xi.k1live.quest) .. ' ' .. says(xi.k1live.mission))"));
    }

    private static void K1SeamRefusals()
    {
        Check("c5 k1 seam: a port whose names the Lua defines runs on Lua, the Lua function kept, no labels",
              "True Lua null",
              $"{zone.LuaGlobalPortOnLua("k1lua")} " +
              Lua(K1Kind + "report(kind(xi.extravaganza.campaignActive))") + " " +
              (zone.HandlerLabels("k1lua") == null ? "null" : "labels"));
        // k1half and k1lua both name xi.extravaganza.campaignActive: the set's line first (the K1 review's N1)
        Check("c5 k1 seam: a path two ports name, and a half port refused: the lines say which, nothing installed",
              "ports: xi.extravaganza.campaignActive is named by k1lua and k1half / " +
              "k1half: half ported: the Lua defines xi.extravaganza.campaignActive and not xi.k1half.missing|nil|Lua",
              string.Join(" / ", zone.LuaGlobalPortProblems) + "|" +
              Lua("report(type(xi.k1half) == 'table' and type(xi.k1half.missing) or 'nil')") + "|" +
              Lua(K1Kind + "report(kind(xi.extravaganza.campaignActive))"));
    }

    private static void K1SeamCampaign()
    {
        Check("c5 k1 seam: the campaign port runs on C#: its four functions C functions, the enums campaign.lua's",
              "False C# C# C# C# 2 5 6",
              $"{zone.LuaGlobalPortOnLua("campaign")} " +
              Lua(K1Kind + "local c = xi.campaign report(kind(c.getMedalRank) .. ' ' .. " +
                  "kind(c.sigilOnTrigger) .. ' ' .. kind(c.sigilOnEventUpdate) " +
                  ".. ' ' .. kind(c.sigilOnEventFinish) .. ' ' .. tostring(c.control.SANDORIA) .. " +
                  "' ' .. tostring(c.union.ELAND) .. ' ' .. tostring(c.army.KINDRED))"));
        Check("c5 k1 seam: xi.campaign.getMedalRank from Lua: 0, then 1 with the Bronze Ribbon", "0 1",
              Lua("local a = xi.campaign.getMedalRank(player) player:addKeyItem(xi.keyItem.BRONZE_RIBBON_OF_SERVICE) " +
                  "report(tostring(a) .. ' ' .. tostring(xi.campaign.getMedalRank(player)))"));

        // the file watcher runs campaign.lua again: xi.campaign is a new table, and the port's functions go back on it
        zone.EnableFileWatcher(new ScriptFileWatcher(Array.Empty<(string, string)>(), log.Add));
        Lua("xi.campaign.k1marker = 1");
        zone.FileWatcher.Enqueue("scripts/globals/campaign.lua", ScriptFileWatcher.FileAction.Modified);
        zone.TryReloadFilewatchList();
        Check("c5 k1 seam: after the watcher's re-run of campaign.lua: a new table, the C# functions on it again, " +
              "the enums", "nil C# C# 2 False",
              Lua(K1Kind + "local c = xi.campaign report(tostring(c.k1marker) .. ' ' .. kind(c.getMedalRank) " +
                  ".. ' ' .. kind(c.sigilOnEventFinish) .. ' ' .. tostring(c.control.SANDORIA))") +
              $" {zone.LuaGlobalPortOnLua("campaign")}");
        zone.DisableFileWatcher();
    }
}
