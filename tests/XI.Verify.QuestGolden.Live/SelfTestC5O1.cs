using System;
using System.Collections.Generic;
using System.Linq;
using XI.QuestContent.Assaults;

// Quest rework C5 O1: the assault orders' C# Lua global port (XI.QuestContent.Assaults.AssaultOrdersPort, key
// assault, on K1's seam) in the harness, its pure parts, in the self-test (no database): an assault.<topic> flow's
// port, coverage key and Lua constant, the Lua text test, the fn: label form in port flows only, the record's overlay
// of npc_handler.lua, and the coverage counting for the one key. The live side runs in the assault.* flows
internal static partial class Program
{
    private static void SelfTestC5O1()
    {
        Console.WriteLine("quest rework C5 O1: the assault orders' Lua global port");
        Check("c5 o1 keys: the port of an assault flow and of its key", "assault/assault",
              $"{GlobalPortOf("assault.rytaal#refill")?.CoverageKey}/{GlobalPortOf("assault")?.CoverageKey}");
        Check("c5 o1 keys: the coverage key of an assault flow", "assault", CoverageKey("assault.rytaal#refill"));
        Check("c5 o1 keys: a key that only starts alike, a quest's", "assaults.x/ahtUrhgan.assault_orders",
              $"{CoverageKey("assaults.x")}/{CoverageKey("ahtUrhgan.assault_orders")}");
        Check("c5 o1 keys: the Lua constant is the port's first function", "xi.assault.onMissionGiverTrigger",
              LuaIdConstant("assault.orders"));
        var port = GlobalPortOf("assault");
        string lua = string.Concat(port.Functions.Select(f => f.Path + " = function(player, npc)\nend\n"));
        Check("c5 o1 keys: npc_handler.lua's form (xi.assault.x = function) is the port's Lua", true,
              LuaDefinesPort(lua, port));
        Check("c5 o1 keys: a caller's text (Rytaal.lua) is not", false,
              LuaDefinesPort("entity.onTrigger = function(player, npc)\n    xi.assault.onRytaalTrigger(player, npc)\n" +
                             "end\n", port));
        Check("c5 o1 keys: the labels, the five functions' then the arms'", "29/onMissionGiverTrigger," +
              "onMissionGiverUpdate,onMissionGiverEventFinish,onRytaalTrigger,onRytaalEventFinish," +
              AssaultLabels.GiverMenu,
              $"{port.CoverageLabels().Count}/" + string.Join(",", port.CoverageLabels().Take(6)));

        var labels = new[] { "fn:onRytaalTrigger:tags", "fn:onMissionGiverEventFinish:ordersRefused", "fn:a:b:c",
                             "onRytaalTrigger" };
        Check("c5 o1 labels: fn: and function labels parse as waivers in an assault flow", string.Join(",", labels),
              string.Join(",", Flow.Parse(C4Head + string.Concat(labels.Select(l => $"uncovered: {l} -- x\n")) +
                                          "login\n", "a.flow", "assault.labels", null)
                                   .Waivers.Select(w => w.Label)));
        foreach (var bad in new[] { "fn:onRytaalTrigger", "fn::tags", "fn:onRytaalTrigger:", "fn:1x:tags" })
            Check($"c5 o1 labels: {bad} is no label", "refused",
                  C5O1Refused("assault.labels", $"uncovered: {bad} -- x"));
        Check("c5 o1 labels: a fn: label in a quest's flow is refused", "refused",
              C5O1Refused("ahtUrhgan.assault_orders", "uncovered: fn:onRytaalTrigger:tags -- x"));

        // the overlay: an assault record takes npc_handler.lua from the commit (its legacy file), and a changed file
        // that named the port's constant (its first function) there; nothing else
        var changed = new List<(string Rel, string OldText, string NowText)>
        {
            (AssaultOrdersPort.File, "xi.assault.onMissionGiverTrigger = function(player, npc) end\n", ""),
            ("scripts/globals/caskets.lua", "local x = 1\n", "local x = 2\n"),
            ("scripts/zones/Aht_Urhgan_Whitegate/npcs/Yahsra.lua",
             "xi.assault.onMissionGiverTrigger(player, npc, 273, 0)\n",
             "xi.assault.onMissionGiverTrigger(player, npc, 273, 0) -- now\n"),
        };
        var record = new[] { (Key: "assault.orders", Legacy: port.LuaFile, Constant: LuaIdConstant("assault.orders")) };
        Check("c5 o1 overlay: an assault record takes npc_handler.lua and the file naming its first function",
              "scripts/globals/assault/npc_handler.lua,scripts/zones/Aht_Urhgan_Whitegate/npcs/Yahsra.lua",
              string.Join(",", OverlayPlan(changed, record).Taken));

        // coverage: every assault flow counts for the one key assault
        var all = new List<Flow>
        {
            Flow.Parse(C4Head + "login\n", "a.flow", "assault.orders", null),
            Flow.Parse(C4Head + "uncovered: fn:onRytaalTrigger:locked -- x\nlogin\n", "b.flow", "assault.rytaal#x",
                       null),
        };
        var cov = new Coverage();
        cov.Ran.Add("assault.orders");
        cov.Ran.Add("assault.rytaal#x");
        cov.Declared["assault"] = new List<string> { "fn:onRytaalTrigger:tags", "fn:onRytaalTrigger:locked" };
        cov.Add("assault", "fn:onRytaalTrigger:tags", "assault.orders");
        Check("c5 o1 coverage: every assault flow counts for the one key",
              "PASS coverage assault: 1 of 2 handlers reached, 1 waived",
              string.Join(" | ", CoverageResults(cov, all)));
    }

    private static string C5O1Refused(string key, string line)
    {
        try
        {
            Flow.Parse(C4Head + line + "\nlogin\n", "a.flow", key, null);
            return "parsed";
        }
        catch (FormatException)
        {
            return "refused";
        }
    }
}
