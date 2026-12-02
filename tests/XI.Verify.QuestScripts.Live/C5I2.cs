using System;
using System.Linq;

// quest rework C5 I2 (Nyzul, Ambuscade and the unreachable instance scripts): the bridge's two additions. A port with
// no instance_list row (InstanceId 0: Wamoura Farm Raid, the Everbloom Hollow and Ruhotz Silvermines doomvoids) binds
// with no row to check and is never loaded. The ported Nyzul Isle Investigation's file is required by name by the
// zone's Rune_of_Transfer.lua and Rune_of_Transfer_Start.lua: package.loaded of the name holds the proxy, so the
// require returns the instance table, as the file's own return did.
internal static partial class Program
{
    private const string C5NyzulPath = "scripts/zones/Nyzul_Isle/instances/nyzul_isle_investigation";

    private static void RunC5I2Live()
    {
        Console.WriteLine("quest rework C5 I2: rowless instance ports, the Nyzul module claim");
        zone.TestQuestScripts.Clear();
        int mark = log.Count;
        NewWorld();
        zone.InitializeInstances();
        string[] rowless =
        {
            "instance.lebros_cavern.wamoura_farm_raid", "instance.everbloom_hollow.doomvoid",
            "instance.ruhotz_silvermines.doomvoid",
        };
        Check("c5 i2: the three ports with no instance_list row bound, none refused",
            "True True True|",
            string.Join(" ", rowless.Select(k => zone.InstanceScriptBound(k))) + "|" +
            string.Join(" | ", log.Skip(mark).Where(l => rowless.Any(k => l.Contains(k))).Distinct()));
        Check("c5 i2: package.loaded of Nyzul Isle Investigation's file is its proxy, and a require of it returns it",
            "true true true",
            Lua($"local s = GetCachedInstanceScript(7704) " +
                $"report(tostring(type(s) == 'table') .. ' ' .. " +
                $"tostring(rawequal(package.loaded['{C5NyzulPath}'], s)) .. ' ' .. " +
                $"tostring(rawequal(require('{C5NyzulPath}'), s)))"));
        Lua("InteractionGlobal.reload(true)");
        zone.InitializeInstances();
        Check("c5 i2: ... after a later pass's new proxy, the claim is the new one",
            "true true",
            Lua($"local s = GetCachedInstanceScript(7704) " +
                $"report(tostring(rawequal(package.loaded['{C5NyzulPath}'], s)) .. ' ' .. " +
                $"tostring(rawequal(require('{C5NyzulPath}'), s)))"));
        Check("c5 i2: the Nyzul runes' scripts load with the instance file gone",
            "table table",
            Lua("report(type(require('scripts/zones/Nyzul_Isle/npcs/Rune_of_Transfer')) .. ' ' .. " +
                "type(require('scripts/zones/Nyzul_Isle/npcs/Rune_of_Transfer_Start')))"));
        // review N5: unbound (CSHARP_QUESTS off) with the file gone, the module is an empty table the bridge holds, so
        // the runes' scripts still load; back on, the proxy claims it again
        string Runes() =>
            "package.loaded['scripts/zones/Nyzul_Isle/npcs/Rune_of_Transfer'] = nil " +
            "package.loaded['scripts/zones/Nyzul_Isle/npcs/Rune_of_Transfer_Start'] = nil " +
            "local a = type(require('scripts/zones/Nyzul_Isle/npcs/Rune_of_Transfer')) " +
            "local b = type(require('scripts/zones/Nyzul_Isle/npcs/Rune_of_Transfer_Start')) ";
        zone.CSharpQuestsEnabled = false;
        Lua("InteractionGlobal.reload(true)");
        Check("c5 i2: CSHARP_QUESTS off, the file gone: Nyzul unbound, its module an empty table, the runes load",
            "False table 0 table table",
            zone.InstanceScriptBound("instance.nyzul_isle.nyzul_isle_investigation") + " " +
            Lua(Runes() + $"local m = package.loaded['{C5NyzulPath}'] " +
                "report(type(m) .. ' ' .. tostring(type(m) == 'table' and next(m) == nil and 0 or 1) .. ' ' .. " +
                "a .. ' ' .. b)"));
        zone.CSharpQuestsEnabled = true;
        Lua("InteractionGlobal.reload(true)");
        zone.InitializeInstances();
        Check("c5 i2: ... back on: the empty table let go, the new proxy claims the module, the runes load",
            "True true table table",
            zone.InstanceScriptBound("instance.nyzul_isle.nyzul_isle_investigation") + " " +
            Lua(Runes() + $"local s = GetCachedInstanceScript(7704) " +
                $"report(tostring(rawequal(package.loaded['{C5NyzulPath}'], s)) .. ' ' .. a .. ' ' .. b)"));
        NewWorld();
    }
}
