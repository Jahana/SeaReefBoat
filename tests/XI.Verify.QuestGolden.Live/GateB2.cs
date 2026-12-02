using System;
using System.Collections.Generic;
using System.Linq;
using QC = XI.QuestContent;

// quest rework C3 B2 (the B2 review's finding 1): the startup gate's check of M1 (a requiredItems:worn waiver holds
// only where its arm is unreached: FlowWornWaiverProblems) on the replay's own world, so the refusal direction is
// pinned by the committed suite: the entry trade owners the register pass records
// (ZoneHost.BattlefieldEntryTradeOwners; Balga's Dais, whose first content is C#; Qu'Bia Arena, whose first content,
// An Awful Autopsy, is C# since B5; Waughroon Shrine, whose first content, 3, 2, 1..., is C# since B4), the worn
// shadows (ZoneHost.BattlefieldWornShadow), the replay's own helper on a made-up flow (a worn waiver of a reached arm
// refused, Waughroon's and Qu'Bia's Shattering Stars among them; of a shadowed one held), a content with required
// items and no worn message (its order row Worn=False).
// The checks that need a Lua battlefield as a zone's first content naming the entry NPC (a Lua owner's waiver held)
// and a Lua content that is not the zone's first (the register pass's reload branch: !reloadbattlefield of it, then
// InteractionGlobal.reload(true)) run in a world of their own with two test-only Lua battlefields in Qu'Bia Arena
// (Fixtures/GateB2_QuBia_First.lua, Fixtures/GateB2_QuBia_Reload.lua, on constants no Lua file and no C# battlefield
// names), listed as extra container files (ScriptEngine.ExtraContainerFiles) in that world only. They ran on Waughroon
// Shrine until B4 and on Qu'Bia Arena's own Lua contents (Awful Autopsy, Brothers D'Aurphe) until B5, which ported the
// last of them; the Lua battlefields left after B5 are B8's, ported at the same time, so a fixture holds the checks.
// Since C3 Finale F2 scripts/globals/battlefield.lua holds no class: that world alone also runs the class frozen in
// QuestScripts.Live's Fixtures/LuaBattlefieldClass.lua after scripts/globals (ScriptEngine.ExtraGlobalFiles,
// Harness.cs NewWorld), so the fixtures' Battlefield:new is the class's and the C# arms these checks guard (a Lua owner
// of a zone's entry NPC, the register pass's reload branch) stay pinned
// Not in QuestScripts.Live: its fixture makes the Lua V_FORMATION Balga's Dais's first content (B0 review M9)
internal static partial class Program
{
    // the fixture world's Lua battlefields (require name -> file): the zone's first (upper case sorts first) and one
    // after it, the one the reload check reloads
    private const string GateB2FirstFile = "scripts/battlefields/QuBia_Arena/GateB2_First";
    private const string GateB2ReloadFile = "scripts/battlefields/QuBia_Arena/gate_b2_reload";
    private const string GateB2ReloadSource = "tests/XI.Verify.QuestGolden.Live/Fixtures/GateB2_QuBia_Reload.lua";
    // the Lua battlefield class the fixtures are built with (C3 Finale F2), run in their world only
    private const string LuaBattlefieldClassFile = "tests/XI.Verify.QuestScripts.Live/Fixtures/LuaBattlefieldClass.lua";
    private static readonly IReadOnlyDictionary<string, string> GateB2Fixtures = new Dictionary<string, string>
    {
        [GateB2FirstFile] = "tests/XI.Verify.QuestGolden.Live/Fixtures/GateB2_QuBia_First.lua",
        [GateB2ReloadFile] = GateB2ReloadSource,
    };

    private static void GateB2WornWaiver()
    {
        string Owners(string key) => zone.BattlefieldEntryTradeOwners(key) is { } owners
            ? string.Join(" ", owners.Select(o => o.Owner is { } w
                ? $"{o.Npc}={w.BattlefieldId}:{(w.CSharp ? "C#" : "Lua")}"
                : $"{o.Npc}=none"))
            : "(no C# battlefield)";
        string Shadow(string key) => zone.BattlefieldWornShadow(key)?.ToString() ?? "null";
        string mnk = QC.BattlefieldKey.ShatteringStarsMnk, bst = QC.BattlefieldKey.ShatteringStarsBst;
        string brd = QC.BattlefieldKey.ShatteringStarsBrd;
        string harem = QC.BattlefieldKey.HaremScarem, doom = QC.BattlefieldKey.CreepingDoom;
        string Refused(int owner) =>
            "gate_b2_worn.flow:1: waiver requiredItems:worn of a reachable arm: BC_Entrance's trade is the C# " +
            $"battlefield {owner}'s (the C# framework's onEntryTrade checks this content's worn item there): take it " +
            "with a flow";

        Check("gate: c3 B2: Balga's Dais: shattering_stars_mnk's entry trade is Beyond Infinity's (116, C#)",
              $"BC_Entrance={QC.Battlefield.BeyondInfinityBalgasDais}:C#", Owners(mnk));
        Check("gate: c3 B2: Qu'Bia Arena: shattering_stars_brd's entry trade is Awful Autopsy's (527, C# since B5: " +
              "the zone's first content naming BC_Entrance)",
              $"BC_Entrance={QC.Battlefield.AwfulAutopsy}:C#", Owners(brd));
        Check("gate: c3 B2: Waughroon Shrine: shattering_stars_bst's entry trade is 3_2_1's (69, C# since B4: the " +
              "zone's first content naming BC_Entrance)",
              $"BC_Entrance={QC.Battlefield.ThreeTwoOne}:C#", Owners(bst));
        Check("gate: c3 B2: the worn shadows: harem_scarem Creeping Doom's; creeping_doom, shattering_stars_mnk and " +
              "shattering_stars_brd none",
              $"{QC.Battlefield.CreepingDoom} null null null",
              $"{Shadow(harem)} {Shadow(doom)} {Shadow(mnk)} {Shadow(brd)}");

        // a made-up flow with a worn waiver, through the replay's own check, under four keys
        var made = Flow.Parse("uncovered: requiredItems:worn -- the startup gate's made-up waiver\n" +
                              "char zone=BalgasDais pos=0,0,0\nlogin\n", "gate_b2_worn.flow", mnk, null);
        Check("gate: c3 B2: a worn waiver of shattering_stars_mnk (its arm reached at BC_Entrance): refused",
              Refused(QC.Battlefield.BeyondInfinityBalgasDais), string.Join(" | ", FlowWornWaiverProblems(made, mnk)));
        Check("gate: c3 B2: the same waiver of harem_scarem (shadowed): held",
              "", string.Join(" | ", FlowWornWaiverProblems(made, harem)));
        Check("gate: c3 B2: the same waiver of shattering_stars_bst (its arm reached at BC_Entrance, 3_2_1 on C# " +
              "since B4): refused",
              Refused(QC.Battlefield.ThreeTwoOne), string.Join(" | ", FlowWornWaiverProblems(made, bst)));
        Check("gate: c3 B2: the same waiver of shattering_stars_brd (its arm reached at BC_Entrance, Awful Autopsy " +
              "on C# since B5): refused",
              Refused(QC.Battlefield.AwfulAutopsy), string.Join(" | ", FlowWornWaiverProblems(made, brd)));

        // a content with required items and no worn message: its row in the zone's order
        var flames = zone.BattlefieldWornOrder(QC.Zone.CloisterOfFlames);
        var row = flames?.FirstOrDefault(c => c.Id == QC.Battlefield.TrialSizeTrialByFire);
        Check("gate: c3 B2: Cloister of Flames' worn order: Trial-Size Trial by Fire's row (the mini fork, no worn " +
              "message)", $"{QC.Battlefield.TrialSizeTrialByFire} {QC.Item.MiniTuningForkOfFire} Worn=False",
              row is { } r && r.Id != 0 ? $"{r.Id} {r.Items} Worn={r.Worn}" : "(none)");

        // the fixture world: the two Lua battlefields in Qu'Bia Arena, listed in this world only (the gate's next
        // world, NewWorld(hidden), lists none)
        // (C3 Finale F2) with the class they are built with, frozen in QuestScripts.Live, run after scripts/globals
        extraContainerFiles_ = GateB2Fixtures;
        extraGlobalFiles_ = new[] { LuaBattlefieldClassFile };
        try
        {
            NewWorld(null);
        }
        finally
        {
            extraContainerFiles_ = null;
            extraGlobalFiles_ = null;
        }
        Check("gate: c3 B2: fixture world: shattering_stars_brd's entry trade is GateB2_First's (529, Lua: the " +
              "zone's first content naming BC_Entrance), no shadow",
              $"BC_Entrance={QC.Battlefield.MirrorImages}:Lua null", $"{Owners(brd)} {Shadow(brd)}");
        Check("gate: c3 B2: fixture world: the same waiver of shattering_stars_brd (a Lua owner): held",
              "", string.Join(" | ", FlowWornWaiverProblems(made, brd)));

        // the reload branch: the second fixture (530, Lua, not Qu'Bia Arena's first content) reloaded by the GM
        // command (its file found where its require name says: io.open mapped for the call, as QuestScripts.Live's
        // reload check does), then the register pass again: the old content is a reload's earlier one (not in the
        // container list), first in the zone's order, so no placed content sets BC_Entrance up and the owner recorded
        // is the old content's (a Lua one: a worn waiver of the zone holds). The lookup then holds no BC_Entrance trade
        // at all (the zone's first content loses it as a placed content with an earlier one naming the NPC), unlike
        // the Lua alone, where its section keeps it (battlefield.lua's register touches only the new content's
        // section, reload(true) re-reads the sections): a GM-only reload quirk of the register pass, named in the B2
        // fix round's report, not this check's subject
        string said = Lua($@"
            local cmd = dofile('scripts/commands/reloadbattlefield.lua')
            local said = {{}}
            local gm = {{ printToPlayer = function(self, msg) said[#said + 1] = msg end }}
            local open = io.open
            io.open = function(path, mode)
                if path == '{GateB2ReloadFile}.lua' then path = '{GateB2ReloadSource}' end
                return open(path, mode)
            end
            local ok, err = pcall(cmd.onTrigger, gm, 'furious_finale')
            io.open = open
            if not ok then error(err) end
            InteractionGlobal.reload(true)
            report(table.concat(said, ' | '))");
        Check("gate: c3 B2: fixture world: after !reloadbattlefield furious_finale and reload(true): " +
              "shattering_stars_brd's entry trade is the old gate_b2_reload's (530, Lua)",
              $"Battlefield 'furious_finale' at '{GateB2ReloadFile}' has been reloaded. / " +
              $"BC_Entrance={QC.Battlefield.FuriousFinale}:Lua", said + " / " + Owners(brd));
    }
}
