// XI.Verify.QuestGolden.Live -- quest rework C5 P1 (the instance platform): the harness's instance keys. The id
// constant no Lua text holds (LuaIdConstant), the overlay's plan for an instance record (its LegacyPath file only) and
// for its owner mission's (which takes the instance's file, naming the mission, and so turns the C# instance off: the
// owners map), the instance's Lua file in a tree (InstanceLuaFile: an assault's first, as the engine resolves it), and
// the assault statement (ruling D9): its parse, its refusals and the chars.assault blob it writes.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XI.Quests;
using XI.Zone;

internal static partial class Program
{
    private static void SelfTestC5()
    {
        Console.WriteLine("quest rework C5 P1: instance keys in the harness");
        const string Key = "instance.periqia.shades_of_vengeance";
        const string File_ = "scripts/zones/Periqia/instances/shades_of_vengeance.lua";
        const string MissionKey = "mission.toau.shades_of_vengeance";
        const string MissionFile = "scripts/missions/toau/31_Shades_of_Vengeance.lua";
        const string MissionConst = "xi.mission.id.toau.SHADES_OF_VENGEANCE";
        const string InstanceText =
            "    if player:getCurrentMission(xi.mission.log_id.TOAU) == " + MissionConst + " then\n";

        Check("c5 p1 harness: an instance key's id constant is one no Lua text holds", $"xi.cs.instance.{Key} False",
              $"{LuaIdConstant(Key)} {RefersTo(InstanceText, LuaIdConstant(Key))}");
        // (no KindScripts arm: LuaPresentAtHead finds an instance's Lua file by InstanceLuaFile, review N6)
        Check("c5 p1 harness: an instance key is its own coverage key", Key, CoverageKey(Key));
        var owners = OverlayOwners(CSharpContainers());
        Check("c5 p1 harness: the overlay's owners map the instance's LegacyPath file to its key", Key,
              owners.GetValueOrDefault(File_) ?? "(none)");
        // an instance record takes its own file, not the mission's (whose text names neither the sentinel nor the file)
        var (_, taken, off) = OverlayPlanFor(
            new[] { (File_, InstanceText, ""), (MissionFile, "local mission = Mission:new(...)\n", "") },
            new[] { (Key, File_, LuaIdConstant(Key)) }, owners, () => "");
        Check("c5 p1 harness: an instance record takes its LegacyPath file only, and turns nothing else off",
              $"{File_}|{Key}",
              $"{string.Join(",", taken)}|{string.Join(",", RecordOffKeys(Key, Array.Empty<string>(), off))}");
        // the owner mission's record takes the instance's file (it names the mission) and so turns the instance off
        (_, taken, off) = OverlayPlanFor(
            new[] { (File_, InstanceText, "") },
            new[] { (MissionKey, MissionFile, MissionConst) }, owners, () => "");
        Check("c5 p1 harness: the owner mission's record takes the instance's file and turns the C# instance off",
              $"{File_}|{MissionKey},{Key}",
              $"{string.Join(",", taken)}|{string.Join(",", RecordOffKeys(MissionKey, Array.Empty<string>(), off))}");

        // InstanceLuaFile over a tree of its own
        string root = Path.Combine(Path.GetTempPath(), "c5p1-selftest-" + Environment.ProcessId);
        try
        {
            void Touch(string rel)
            {
                string p = Path.Combine(root, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(p));
                File.WriteAllText(p, "");
            }
            Touch("scripts/assaults/Periqia/seagull_grounded.lua");
            Touch("scripts/zones/Periqia/instances/seagull_grounded.lua");
            Touch("scripts/zones/Rala_Waterways_U/instances/behind_the_sluices.lua");
            Touch("scripts/zones/Rala_Waterways_U/npcs/behind_the_sluices.lua");
            Check("c5 p1 harness: InstanceLuaFile: an assault's file before the zones one, a zones instance, none",
                  "scripts/assaults/Periqia/seagull_grounded.lua " +
                  "scripts/zones/Rala_Waterways_U/instances/behind_the_sluices.lua (none) (none)",
                  $"{InstanceLuaFile(root, "instance.periqia.seagull_grounded")} " +
                  $"{InstanceLuaFile(root, "instance.rala_waterways_u.behind_the_sluices")} " +
                  $"{InstanceLuaFile(root, Key) ?? "(none)"} " +
                  $"{InstanceLuaFile(root, "mission.soa.behind_the_sluices") ?? "(none)"}");
        }
        finally
        {
            try { Directory.Delete(root, true); } catch (IOException) { }
        }

        // the assault statement
        const string head = "char zone=CaedarvaMire pos=0,0,0\n";
        try
        {
            var f = Flow.Parse(head + "assault LEUJAOAM_CLEANSING current\nlogin\n" +
                               "assault IMPERIAL_AGENT_RESCUE completed\n", "a.flow", "a", null);
            string Of(List<Statement> list) =>
                string.Join(",", list.Where(s => s.Verb == "assault").Select(s => $"{s.Name} {s.Status}"));
            Check("c5 p1 harness: assault <CONST> current|completed parses (a fixture row, then a step)",
                  "LEUJAOAM_CLEANSING current|IMPERIAL_AGENT_RESCUE completed", $"{Of(f.Setup)}|{Of(f.Steps)}");
        }
        catch (FormatException e)
        {
            Fail("c5 p1 harness: assault <CONST> current|completed parses", e.Message);
        }
        void Refused(string what, string text, string message)
        {
            try
            {
                Flow.Parse(text, "t.flow", "t", null);
                Fail(what, "parsed");
            }
            catch (FormatException e)
            {
                Check(what, message, e.Message);
            }
        }
        Refused("c5 p1 harness: assault refuses a lower-case name", head + "assault leujaoam current\n",
                "t.flow:2: an assault is an xi.assault.mission constant: leujaoam");
        Refused("c5 p1 harness: assault refuses another status", head + "assault LEUJAOAM_CLEANSING accepted\n",
                "t.flow:2: an assault status is current or completed: accepted");
        Refused("c5 p1 harness: assault takes two arguments", head + "assault LEUJAOAM_CLEANSING\n",
                "t.flow:2: assault takes 2 arguments");

        var blob = new CharData().AssaultLog;
        ApplyAssault(blob, 1, false);
        string afterAdd = $"{blob[0]} {blob[1]} {blob[3]}";
        ApplyAssault(blob, 300 - 256, false);
        string afterOther = $"{blob[0]} {blob[1]}";
        ApplyAssault(blob, 1, true);
        Check("c5 p1 harness: the assault blob: current in bytes 0-1; completed clears it and sets 2 + id",
              "1 0 0|44 0|0 0 1", $"{afterAdd}|{afterOther}|{blob[0]} {blob[1]} {blob[3]}");
    }
}
