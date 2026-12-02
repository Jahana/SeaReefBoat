using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// C3 Finale F1 (F0 design, section 6): record --lua-at when HEAD's scripts/globals/battlefield.lua keeps its path but
// holds no Battlefield class (F2: Battlefield:new and its methods, BattlefieldMission and BattlefieldQuest gone). A
// battlefield's Lua file from an older commit calls them, so its record must run on that commit's framework: the
// overlay takes it whenever a battlefield's Lua runs in the record (its key is a battlefield's, a taken file is a C#
// battlefield's LegacyPath file and turns it off, or a taken file is a battlefield file no C# battlefield owns:
// OverlayPlan, OverlayPlanFor). These cases pin that over a framework without the class at HEAD, and the refusal when
// the framework the record would run has none either (FrameworkClassRefusal), through the plan's refusals as Overlay
// runs them (OverlayRefusal, on OverlayPlanFor's real output). Pure, no database
internal static partial class Program
{
    private static void SelfTestF1()
    {
        Console.WriteLine("c3 finale F1: --lua-at over a framework without the Battlefield class");
        const string Fw = BattlefieldFramework;
        const string Cls = "Battlefield         = setmetatable({}, { __index = Container })\n" +
                           "Battlefield.__index = Battlefield\n";
        const string New = "function Battlefield:new(data)\n    local obj = Container:new(data)\n    return obj\nend\n";
        const string Mission = "BattlefieldMission         = setmetatable({ }, { __index = Battlefield })\n";
        const string Quest = "BattlefieldQuest         = setmetatable({ }, { __index = Battlefield })\n";
        const string Full = Cls + New + Mission + Quest;
        // F2's slim file as F0 describes it: the bare class, the testimony module's stub, a loud Battlefield.new
        const string Slim = Cls +
                            "function Battlefield.new()\n" +
                            "    error('Lua battlefields are gone; write a C# BattlefieldScript')\nend\n" +
                            "function Battlefield:onBattlefieldEnter(player, battlefield)\nend\n";
        const string Tail = ": use --lua-at a commit whose framework still has the class";
        var owners = OverlayOwners(CSharpContainers());
        int asked = 0;
        string AtCommit(string text) { asked++; return text; }
        string Join(IEnumerable<string> s) => string.Join(",", s);
        static IEnumerable<(string Rel, string NowText)> NoCallers(ISet<string> offOrKeys) =>
            Array.Empty<(string, string)>();
        static string Call(string key) => $"    if xi.cs.quest(player, npc, '{key}', 'onTrigger') then\n        return\n    end\n";

        Check("c3 finale F1: HasBattlefieldClass: a full framework has it; the slim one (a loud Battlefield.new), " +
              "a commented-out one and a method of another name have not",
              "True/False/False/False",
              $"{HasBattlefieldClass(Full)}/{HasBattlefieldClass(Slim)}/" +
              $"{HasBattlefieldClass("-- function Battlefield:new(data)\n")}/" +
              $"{HasBattlefieldClass("function Battlefield:newer(data)\nend\n")}");
        // review nit 2: Lua comments are not the class (F2 may keep the old body commented out for reference), and a
        // comment opener inside a string or a long string opens none
        Check("c3 finale F1: HasBattlefieldClass ignores the class in a --[[ ]] block, a --[==[ ]==] block (an inner " +
              "]] closes nothing) and -- lines, BattlefieldQuest/Mission in a block; a --[[ in a string or long " +
              "string is no comment",
              "False/False/False/False/True/True",
              $"{HasBattlefieldClass(Cls + "--[[\n" + New + "]]\n" + Mission + Quest)}/" +
              $"{HasBattlefieldClass(Cls + "--[==[\n" + New + "]]\n]==]\n" + Mission + Quest)}/" +
              $"{HasBattlefieldClass(Cls + string.Concat(New.Split('\n').Where(l => l != "").Select(l => "-- " + l + "\n")) + Mission + Quest)}/" +
              $"{HasBattlefieldClass(Cls + New + "--[[\n" + Mission + Quest + "]]\n")}/" +
              $"{HasBattlefieldClass("local s = '--[['\nlocal t = \"--[==[\"\n" + Full)}/" +
              $"{HasBattlefieldClass("local u = [[\n--[[\n]]\n" + Full)}");
        // review nit 2: what old battlefield files call (BattlefieldQuest:new, BattlefieldMission:new) must be there,
        // and the dot form F2's loud stub takes is no class
        Check("c3 finale F1: MissingBattlefieldClass: a dot-form Battlefield.new stub (function or assigned), no " +
              "BattlefieldQuest, no BattlefieldMission; the full framework misses nothing",
              "Battlefield:new/Battlefield:new/BattlefieldQuest/BattlefieldMission/(none)",
              $"{MissingBattlefieldClass(Cls + "function Battlefield.new(data)\n    error('gone')\nend\n" + Mission + Quest)}/" +
              $"{MissingBattlefieldClass(Cls + "Battlefield.new = function(self, data)\nend\n" + Mission + Quest)}/" +
              $"{MissingBattlefieldClass(Cls + New + Mission)}/" +
              $"{MissingBattlefieldClass(Cls + New + Quest)}/" +
              $"{MissingBattlefieldClass(Full) ?? "(none)"}");

        // a battlefield record: its file (deleted at HEAD) and the framework (full at the commit, slim at HEAD)
        const string Bf = "scripts/battlefields/Chamber_of_Oracles/cactuar_suave.lua";
        const string BfKey = "battlefield.cactuar_suave";
        var bfRecord = new[] { (BfKey, Bf, "xi.battlefield.id.CACTUAR_SUAVE") };
        var (changed, taken, off) = OverlayPlanFor(
            new[] { (Bf, "local content = BattlefieldQuest:new({})\n", ""), (Fw, Full, Slim) }, bfRecord, owners,
            () => AtCommit(Full));
        Check("c3 finale F1: a battlefield record over a slim HEAD framework takes its file and the commit's " +
              "framework, not refused",
              $"{Bf},{Fw}|0|(none)",
              $"{Join(taken)}|{asked}|" +
              $"{OverlayRefusal(changed, taken, off, new[] { BfKey }, owners, () => Slim, NoCallers) ?? "(none)"}");

        // a quest whose flows fight one: Trial by Earth's battlefield file names the quest at the commit, so the plan
        // takes it, its C# battlefield goes off as the file's owner, and the framework comes from the commit
        const string TbeBf = "scripts/battlefields/Cloister_of_Tremors/trial_by_earth.lua";
        const string TbeKey = "bastok.trial_by_earth";
        var tbeRecord = new[] { (TbeKey, "scripts/quests/bastok/Trial_by_Earth.lua", "xi.quest.id.bastok.TRIAL_BY_EARTH") };
        (changed, taken, off) = OverlayPlanFor(
            new[] { (TbeBf, "    quest     = xi.quest.id.bastok.TRIAL_BY_EARTH,\n", ""), (Fw, Full, Slim) },
            tbeRecord, owners, () => AtCommit(Full));
        Check("c3 finale F1: a quest record that fights its battlefield takes the battlefield's file and the " +
              "commit's framework, the C# battlefield off, not refused",
              $"{TbeBf},{Fw}|battlefield.trial_by_earth|0|(none)",
              $"{Join(taken)}|{Join(off)}|{asked}|" +
              $"{OverlayRefusal(changed, taken, off, new[] { TbeKey }, owners, () => Slim, NoCallers) ?? "(none)"}");

        // a mission whose flows fight one, the framework unchanged since the commit (so not in the diff): the plan's
        // second pass adds it for the battlefield gone off (OverlayPlanFor)
        const string StcBf = "scripts/battlefields/Ghelsba_Outpost/save_the_children.lua";
        const string StcKey = "mission.sandoria.save_the_children";
        var stcRecord = new[] { (StcKey, "scripts/missions/sandoria/1_3_Save_the_Children.lua",
                                 "xi.mission.id.sandoria.SAVE_THE_CHILDREN") };
        (changed, taken, off) = OverlayPlanFor(
            new[] { (StcBf, "    mission               = xi.mission.id.sandoria.SAVE_THE_CHILDREN,\n", "") },
            stcRecord, owners, () => AtCommit(Full));
        Check("c3 finale F1: a mission record that fights its battlefield gets the commit's framework added for the " +
              "battlefield gone off, not refused",
              $"{StcBf},{Fw}|battlefield.save_the_children|1|(none)",
              $"{Join(taken)}|{Join(off)}|{asked}|" +
              $"{OverlayRefusal(changed, taken, off, new[] { StcKey }, owners, () => Slim, NoCallers) ?? "(none)"}");

        // a quest record whose flow fights a C# battlefield whose file it does not take: no battlefield Lua runs, the
        // framework stays HEAD's (slim), and that is no refusal (the C# proxies are Container:new, not the class)
        asked = 0;
        (changed, taken, off) = OverlayPlanFor(
            new[] { (Bf, "local content = BattlefieldQuest:new({})\n", ""), (Fw, Full, Slim) },
            new[] { ("bastok.groceries", (string)null, "xi.quest.id.bastok.GROCERIES") }, owners,
            () => AtCommit(Full));
        Check("c3 finale F1: a quest record that takes no battlefield file leaves the framework at HEAD, not refused",
              "||0|(none)",
              $"{Join(taken)}|{Join(off)}|{asked}|" +
              $"{OverlayRefusal(changed, taken, off, new[] { "bastok.groceries" }, owners, () => Slim, NoCallers) ?? "(none)"}");

        // the refusal: a battlefield record at a commit whose framework has no class (the slim one both there and at
        // HEAD, so it is added from the commit), its file gone there
        (changed, taken, off) = OverlayPlanFor(Array.Empty<(string, string, string)>(), bfRecord, owners,
                                               () => AtCommit(Slim));
        Check("c3 finale F1: a battlefield record at a commit whose framework has no Battlefield:new is refused",
              $"{Fw}|{Fw} at the commit has no Battlefield:new (the Lua battlefield class is gone), but " +
              $"the record runs the Lua of {BfKey} on it{Tail}",
              $"{Join(taken)}|{OverlayRefusal(changed, taken, off, new[] { BfKey }, owners, () => Full, NoCallers)}");
        // ... one whose framework there keeps Battlefield:new but not BattlefieldQuest, which old files call
        (changed, taken, off) = OverlayPlanFor(Array.Empty<(string, string, string)>(), bfRecord, owners,
                                               () => AtCommit(Cls + New + Mission));
        Check("c3 finale F1: ... and one at a commit whose framework has Battlefield:new but no BattlefieldQuest",
              $"{Fw} at the commit has no BattlefieldQuest (the Lua battlefield class is gone), but the record runs " +
              $"the Lua of {BfKey} on it{Tail}",
              OverlayRefusal(changed, taken, off, new[] { BfKey }, owners, () => Full, NoCallers));
        // ... the Lua of a battlefield gone off with a quest record too (OverlayRefusal looks at the keys and those
        // gone off with the overlay, not the record's keys alone)
        (changed, taken, off) = OverlayPlanFor(
            new[] { (TbeBf, "    quest     = xi.quest.id.bastok.TRIAL_BY_EARTH,\n", "") }, tbeRecord, owners,
            () => AtCommit(Slim));
        Check("c3 finale F1: ... a quest record whose battlefield goes off with it, at such a commit, too",
              $"{Fw} at the commit has no Battlefield:new (the Lua battlefield class is gone), but the " +
              $"record runs the Lua of battlefield.trial_by_earth on it{Tail}",
              OverlayRefusal(changed, taken, off, new[] { TbeKey }, owners, () => Full, NoCallers));
        // ... at HEAD (no overlay): the working tree's framework
        Check("c3 finale F1: ... a battlefield record at HEAD whose framework has none",
              $"{Fw} at HEAD has no Battlefield:new (the Lua battlefield class is gone), but the " +
              $"record runs the Lua of {BfKey} on it{Tail}",
              FrameworkClassRefusal(Array.Empty<(string, string, string)>(), Array.Empty<string>(), new[] { BfKey },
                                    null, () => Slim));
        // no refusal when no battlefield's Lua runs, even with a slim framework taken (a quest file that requires it)
        const string Qf = "scripts/quests/bastok/Groceries.lua";
        (changed, taken, off) = OverlayPlanFor(
            new[] { (Qf, "require('scripts/globals/battlefield')\nxi.quest.id.bastok.GROCERIES\n", ""), (Fw, Slim, Slim + "-- now\n") },
            new[] { ("bastok.groceries", Qf, "xi.quest.id.bastok.GROCERIES") }, owners, () => AtCommit(Slim));
        Check("c3 finale F1: a quest record that takes a slim framework only as a require is not refused",
              $"{Qf},{Fw}|(none)",
              $"{Join(taken)}|" +
              $"{OverlayRefusal(changed, taken, off, new[] { "bastok.groceries" }, owners, () => Slim, NoCallers) ?? "(none)"}");

        // review nit 1: the plan's refusals in Overlay's order, the first wins: half-ported, then the framework class,
        // then a stray script left at HEAD (OverlayStray over the scripts that call a key or an off quest)
        const string Npc = "scripts/zones/Chamber_of_Oracles/npcs/x.lua";
        (changed, taken, off) = OverlayPlanFor(new[] { (Npc, Call(BfKey), Call(BfKey)) }, bfRecord, owners,
                                               () => AtCommit(Slim));
        Check("c3 finale F1: OverlayRefusal: a half-ported quest comes before the framework class",
              $"{Fw},{Npc}|{BfKey} is half-ported at the commit: {Npc} calls it there, and the record turns it off, " +
              "so that call would find no quest and fall through",
              $"{Join(taken)}|{OverlayRefusal(changed, taken, off, new[] { BfKey }, owners, () => Full, NoCallers)}");
        const string Stray = "scripts/zones/Cloister_of_Tremors/npcs/y.lua";
        var asked4 = new List<string>();
        IEnumerable<(string Rel, string NowText)> StrayCaller(ISet<string> offOrKeys)
        {
            asked4.Add(Join(offOrKeys));
            return new[] { (Stray, Call("battlefield.trial_by_earth")) };
        }
        (changed, taken, off) = OverlayPlanFor(
            new[] { (TbeBf, "    quest     = xi.quest.id.bastok.TRIAL_BY_EARTH,\n", "") }, tbeRecord, owners,
            () => AtCommit(Slim));
        Check("c3 finale F1: ... the framework class comes before a stray script (whose callers are not asked)",
              $"{Fw} at the commit has no Battlefield:new (the Lua battlefield class is gone), but the record runs " +
              $"the Lua of battlefield.trial_by_earth on it{Tail}|",
              $"{OverlayRefusal(changed, taken, off, new[] { TbeKey }, owners, () => Full, StrayCaller)}|{Join(asked4)}");
        (changed, taken, off) = OverlayPlanFor(
            new[] { (TbeBf, "    quest     = xi.quest.id.bastok.TRIAL_BY_EARTH,\n", "") }, tbeRecord, owners,
            () => AtCommit(Full));
        Check("c3 finale F1: ... a stray script over the keys and those gone off refuses a plan with the class",
              $"{Stray} calls battlefield.trial_by_earth, which the record turns off, and the overlay leaves that " +
              "script as it is at HEAD (unchanged since the commit, or added after it): its call would find no " +
              "quest|bastok.trial_by_earth,battlefield.trial_by_earth|(none)",
              $"{OverlayRefusal(changed, taken, off, new[] { TbeKey }, owners, () => Full, StrayCaller)}|" +
              $"{Join(asked4)}|{OverlayRefusal(changed, taken, off, new[] { TbeKey }, owners, () => Full, NoCallers) ?? "(none)"}");

        // review nit 3: a battlefield file the plan takes that no C# battlefield owns (no LegacyPath matches it; every
        // file under scripts/battlefields is loaded) runs its Lua too: the framework comes from the commit, and a
        // commit without the class refuses, naming the file. A taken helpers.lua is no battlefield's (not loaded)
        const string Orphan = "scripts/battlefields/Nowhere_Arena/orphan.lua";
        const string Helpers = "scripts/battlefields/Nowhere_Arena/helpers.lua";
        var groceries = new[] { ("bastok.groceries", (string)null, "xi.quest.id.bastok.GROCERIES") };
        asked = 0;
        (changed, taken, off) = OverlayPlanFor(
            new[] { (Orphan, "    quest = xi.quest.id.bastok.GROCERIES,\n", "") }, groceries, owners,
            () => AtCommit(Full));
        Check("c3 finale F1: an orphan battlefield file the plan takes brings the commit's framework, not refused",
              $"{owners.ContainsKey(Orphan)}|{Orphan},{Fw}||1|(none)",
              $"{owners.ContainsKey(Orphan)}|{Join(taken)}|{Join(off)}|{asked}|" +
              $"{OverlayRefusal(changed, taken, off, new[] { "bastok.groceries" }, owners, () => Slim, NoCallers) ?? "(none)"}");
        (changed, taken, off) = OverlayPlanFor(
            new[] { (Orphan, "    quest = xi.quest.id.bastok.GROCERIES,\n", ""), (Fw, Slim, Slim + "-- now\n") },
            groceries, owners, () => AtCommit(Slim));
        Check("c3 finale F1: ... and at a commit whose framework has no class it is refused, naming the file",
              $"{Orphan},{Fw}|{Fw} at the commit has no Battlefield:new (the Lua battlefield class is gone), but the " +
              $"record runs the Lua of {Orphan} on it{Tail}",
              $"{Join(taken)}|{OverlayRefusal(changed, taken, off, new[] { "bastok.groceries" }, owners, () => Full, NoCallers)}");
        asked = 0;
        (changed, taken, off) = OverlayPlanFor(
            new[] { (Helpers, "    quest = xi.quest.id.bastok.GROCERIES,\n", "") }, groceries, owners,
            () => AtCommit(Slim));
        Check("c3 finale F1: ... a taken battlefield helpers.lua brings no framework and is not refused",
              $"{Helpers}|0|(none)",
              $"{Join(taken)}|{asked}|" +
              $"{OverlayRefusal(changed, taken, off, new[] { "bastok.groceries" }, owners, () => Slim, NoCallers) ?? "(none)"}");

        // C3 Finale F2 slimmed the working tree's framework (F0 section 1): no class, its loud stub the dot form
        // (Battlefield.new) the detector does not take for the class, so a record that runs a battlefield's Lua is
        // refused at HEAD (case 8 on the real file) and takes the commit's framework through the overlay (cases 2-4)
        string real = File.ReadAllText(Path.Combine(Root, Fw));
        Check("c3 finale F2: the working tree's scripts/globals/battlefield.lua has no Battlefield class (its first " +
              "missing part Battlefield:new: the loud stub is Battlefield.new)",
              "False|Battlefield:new", $"{HasBattlefieldClass(real)}|{MissingBattlefieldClass(real)}");
        Check("c3 finale F2: ... so a battlefield record at HEAD is refused on it",
              $"{Fw} at HEAD has no Battlefield:new (the Lua battlefield class is gone), but the " +
              $"record runs the Lua of {BfKey} on it{Tail}",
              FrameworkClassRefusal(Array.Empty<(string, string, string)>(), Array.Empty<string>(), new[] { BfKey },
                                    null, () => real));
    }
}
