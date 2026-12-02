using System;
using System.IO;
using System.Linq;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

// quest rework C2 Task 8 (docs/superpowers/specs/2026-11-05-quest-rework-c2-mission-platform-design.md, section 3.3):
// the battlefield kind. Cactuar Suave (Chamber of Oracles) and Rank 2 Mission 2 (Waughroon Shrine) are C#: each is
// its zone's xi.battlefield.contents entry and in contentsByZone once, a proxy content table with the fields the
// engine reads. Cactuar Suave's file sorts first in its zone, so it takes the zone's events and SC_Entrance's hooks,
// which a later Lua content (the fixture) would take without it; Balga's Dais' Rank 2 Mission comes after the Lua
// fixture there and takes only Burning_Circle's exit hook. A test-only C# copy of the Chamber of Oracles fixture
// (never in XI.QuestContent), whose Lua file is listed, takes the Lua content's place at its index, or the slot of its
// LegacyPath with the file hidden; CSHARP_QUESTS_OFF leaves the Lua file in charge, and with no file logs that it
// stays in C#; a broken one with no file logs the no-fallback line.
//
// The Lua contents are test-only fixtures (quest rework C3 B0, PR3), since part 2 deletes every Lua battlefield file:
// Fixtures/C3_Battlefield_Coo.lua (DRAGON_SCALES, listed as Chamber_of_Oracles/qsl_fixture, after cactuar_suave) and
// Fixtures/C3_Battlefield_Balga.lua (V_FORMATION, listed as Balgas_Dais/QSL_Fixture, the zone's first). Until B0 the
// checks ran on Eye of the Storm, Cat Burglar Bares Fangs and Waughroon Shrine's 3,2,1...
internal static partial class Program
{
    // the Chamber of Oracles fixture: its key, constant, require name, file and container
    private const string BfFixtureKey = QC.BattlefieldKey.DragonScales;
    private const string BfFixtureConst = "DRAGON_SCALES";
    private const string BfFixtureLuaFile = "scripts/battlefields/Chamber_of_Oracles/qsl_fixture";
    private const string BfFixtureSourceFile = "tests/XI.Verify.QuestScripts.Live/Fixtures/C3_Battlefield_Coo.lua";
    private const string BfFixtureContainer = "Battlefield[201]";
    private const int BfFixtureId = QC.Battlefield.DragonScales;
    // the Balga's Dais fixture
    private const string BalgaFixtureKey = QC.BattlefieldKey.VFormation;
    private const string BalgaFixtureConst = "V_FORMATION";
    private const string BalgaFixtureLuaFile = "scripts/battlefields/Balgas_Dais/QSL_Fixture";
    private const string BalgaFixtureSourceFile = "tests/XI.Verify.QuestScripts.Live/Fixtures/C3_Battlefield_Balga.lua";
    private const string BalgaFixtureContainer = "Battlefield[114]";
    private const int BalgaFixtureId = QC.Battlefield.VFormation;
    private const string NoSuchKey = "battlefield.no_such_battlefield";

    // the Chamber of Oracles fixture's fields; exitNpc: its exit NPC
    private sealed class SampleBattlefield : BattlefieldScript
    {
        private readonly string legacyPath_;

        public SampleBattlefield(string legacyPath = null, string exitNpc = "Shimmering_Circle",
                                 string constName = BfFixtureConst)
            : base(constName)
        {
            legacyPath_ = legacyPath;
            Data = new BattlefieldData
            {
                ZoneId = QC.Zone.ChamberOfOracles, BattlefieldId = BfFixtureId, MaxPlayers = 6,
                TimeLimit = 1800, Index = 9, EntryNpcs = new[] { "SC_Entrance" }, ExitNpcs = new[] { exitNpc },
                RequiredItems = new BattlefieldRequiredItems
                {
                    Items = new[] { QC.Item.LachesisOrb },
                    WearMessage = QC.Text.ChamberOfOracles.A_CRACK_HAS_FORMED,
                    WornMessage = QC.Text.ChamberOfOracles.ORB_IS_CRACKED,
                },
            };
        }

        public override string LegacyPath => legacyPath_;
        public override BattlefieldData Data { get; }
    }

    // the battlefield ids of xi.battlefield.contentsByZone[zone], in order
    private static string ZoneContents(ushort zoneId) => Lua($@"
        local ids = {{}}
        for _, c in ipairs(xi.battlefield.contentsByZone[{zoneId}] or {{}}) do
            ids[#ids + 1] = tostring(c.battlefieldId)
        end
        report(table.concat(ids, ','))");

    // the files of a content's hooks: the lookup's entries of zone/second/third that the container with the id owns
    private static string Hooks(ushort zoneId, string second, string third, int id) =>
        Owners(zoneId, second, third, $"Battlefield[{id}]");

    private static void RunC2Battlefields()
    {
        Console.WriteLine("quest rework C2: the battlefield kind");
        ushort coo = QC.Zone.ChamberOfOracles, ws = QC.Zone.WaughroonShrine;
        int cactuar = QC.Battlefield.CactuarSuave, rank2 = QC.Battlefield.Rank2Mission2;
        string cKey = QC.BattlefieldKey.CactuarSuave, rKey = QC.BattlefieldKey.Rank2Mission2;
        string root = Path.GetDirectoryName(dataDir_);
        NewWorld();
        Check("c2 battlefield: the two Lua files are gone", "False False",
            $"{File.Exists(Path.Combine(root, "scripts/battlefields/Chamber_of_Oracles/cactuar_suave.lua"))} " +
            File.Exists(Path.Combine(root, "scripts/battlefields/Waughroon_Shrine/rank_2_mission.lua")));
        Check("c2 battlefield: contents[197] and contents[64] are the C# proxies; CSharpQuests.live has both",
            $"csharp:{cKey} csharp:{rKey} {cKey} {rKey}",
            Lua($"report(tostring(xi.battlefield.contents[{cactuar}].filename) .. ' ' .. " +
                $"tostring(xi.battlefield.contents[{rank2}].filename) .. ' ' .. " +
                $"tostring(CSharpQuests.live['Battlefield[{cactuar}]']) .. ' ' .. " +
                $"tostring(CSharpQuests.live['Battlefield[{rank2}]']))"));
        string coos = ZoneContents(coo), wss = ZoneContents(ws);
        Check("  each in its zone's contentsByZone once; Cactuar Suave first in Chamber of Oracles", "True 1 1",
            $"{coos.StartsWith($"{cactuar},")} {coos.Split(',').Count(x => x == $"{cactuar}")} " +
            wss.Split(',').Count(x => x == $"{rank2}"));
        Check("  the fields the engine reads (Rank 2: levelCap MAX_LEVEL, a mission, no exp loss, trusts, 6, 900)",
            "99 true false true 6 900 true",
            Lua($"local c = xi.battlefield.contents[{rank2}] report(tostring(c.levelCap) .. ' ' .. " +
                "tostring(c.isMission) .. ' ' .. tostring(c.canLoseExp) .. ' ' .. tostring(c.allowTrusts) .. ' ' .. " +
                "tostring(c.maxPlayers) .. ' ' .. tostring(c.timeLimit) .. ' ' .. tostring(c.showTimer))"));
        Check("  Cactuar Suave's requiredItems and tradeItems as Battlefield:new leaves them",
            $"1 {QC.Item.ClothoOrb} true true {QC.Item.ClothoOrb} 9",
            Lua($"local c = xi.battlefield.contents[{cactuar}] report(#c.requiredItems .. ' ' .. " +
                "tostring(c.requiredItems[1]) .. ' ' .. tostring(c.requiredItems.wearMessage ~= nil) .. ' ' .. " +
                "tostring(c.requiredItems.wornMessage ~= nil) .. ' ' .. tostring(c.tradeItems[1]) .. ' ' .. #c.loot)"));
        Check("c2 battlefield: Cactuar Suave takes Chamber of Oracles' events and SC_Entrance's hooks, the later Lua " +
              "one (the fixture) none; both keep their exit hooks",
            $"csharp:{cKey}|csharp:{cKey}|csharp:{cKey}|true||||nil|csharp:{cKey}|{BfFixtureLuaFile}",
            $"{Hooks(coo, "SC_Entrance", "onTrigger", cactuar)}|{Hooks(coo, "SC_Entrance", "onTrade", cactuar)}|" +
            $"{Hooks(coo, "onEventUpdate", "32000", cactuar)}|" +
            Lua($"report(tostring(xi.battlefield.contents[{cactuar}].hasListeners))") + "|" +
            $"{Hooks(coo, "SC_Entrance", "onTrigger", BfFixtureId)}|" +
            $"{Hooks(coo, "onEventUpdate", "32000", BfFixtureId)}|" +
            $"{Hooks(coo, "onEventFinish", "32001", BfFixtureId)}|" +
            Lua($"report(tostring(xi.battlefield.contents[{BfFixtureId}].hasListeners))") + "|" +
            $"{Hooks(coo, "Shimmering_Circle", "onTrigger", cactuar)}|" +
            Hooks(coo, "Shimmering_Circle", "onTrigger", BfFixtureId));
        // Balga's Dais: the Lua fixture is the zone's first content, the C# Rank 2 Mission a later one
        ushort bd = QC.Zone.BalgasDais;
        int bdRank2 = QC.Battlefield.Rank2Mission;
        string bdKey = QC.BattlefieldKey.Rank2Mission;
        Check("c2 battlefield: Balga's Dais' Rank 2 after the Lua fixture: Burning_Circle's exit hook only, " +
              "BC_Entrance and the events stay the fixture's",
            $"csharp:{bdKey}|||nil|{BalgaFixtureLuaFile}|{BalgaFixtureLuaFile}|{BalgaFixtureLuaFile}|true",
            $"{Hooks(bd, "Burning_Circle", "onTrigger", bdRank2)}|{Hooks(bd, "BC_Entrance", "onTrigger", bdRank2)}|" +
            $"{Hooks(bd, "onEventUpdate", "32000", bdRank2)}|" +
            Lua($"report(tostring(xi.battlefield.contents[{bdRank2}].hasListeners))") + "|" +
            $"{Hooks(bd, "BC_Entrance", "onTrigger", BalgaFixtureId)}|" +
            $"{Hooks(bd, "onEventUpdate", "32000", BalgaFixtureId)}|" +
            $"{Hooks(bd, "onEventFinish", "32001", BalgaFixtureId)}|" +
            Lua($"report(tostring(xi.battlefield.contents[{BalgaFixtureId}].hasListeners))"));

        // each battlefield's exit hook is its own: the Lua ones' sections keep Battlefield.onExitTrigger (a C# hook
        // written into another content's section too would play the same, so the lookup's owners cannot tell)
        Check("c2 battlefield: the Lua fixtures keep Battlefield.onExitTrigger; the C# ones' (Balga's Dais' and " +
              "Waughroon Shrine's Rank 2, Cactuar Suave) are not it",
            "true true false false false",
            Lua("local function exit(id, zone, npc) " +
                "return tostring(xi.battlefield.contents[id].sections[1][zone][npc]" +
                ".onTrigger == Battlefield.onExitTrigger) end " +
                $"report(exit({BalgaFixtureId}, {bd}, 'Burning_Circle') .. ' ' .. " +
                $"exit({BfFixtureId}, {coo}, 'Shimmering_Circle') .. ' ' .. " +
                $"exit({bdRank2}, {bd}, 'Burning_Circle') .. ' ' .. exit({rank2}, {ws}, 'Burning_Circle') .. ' ' .. " +
                $"exit({cactuar}, {coo}, 'Shimmering_Circle'))"));

        // Task 9: the BattlefieldMission and BattlefieldQuest proxies carry their class's fields
        int stc = QC.Battlefield.SaveTheChildren, tbe = QC.Battlefield.TrialByEarth;
        Check("c2 battlefield: Task 9's three Lua files are gone", "False False False",
            $"{File.Exists(Path.Combine(root, "scripts/battlefields/Ghelsba_Outpost/save_the_children.lua"))} " +
            $"{File.Exists(Path.Combine(root, "scripts/battlefields/Cloister_of_Tremors/trial_by_earth.lua"))} " +
            File.Exists(Path.Combine(root, "scripts/missions/sandoria/1_3_Save_the_Children.lua")));
        Check("c2 battlefield: Save the Children's proxy: C#, BattlefieldMission:new's fields (isMission, no exp " +
              "loss, San d'Oria's 2, the status from log 0, required 2, skip 2, no missionStatus or requiredVar), " +
              "area 1, levelCap MAX_LEVEL",
            $"csharp:{QC.BattlefieldKey.SaveTheChildren} true false 0 2 0 2 2 nil nil 1 99",
            Lua($"local c = xi.battlefield.contents[{stc}] report(tostring(c.filename) .. ' ' .. " +
                "tostring(c.isMission) .. ' ' .. tostring(c.canLoseExp) .. ' ' .. tostring(c.missionArea) .. ' ' .. " +
                "tostring(c.mission) .. ' ' .. tostring(c.missionStatusArea) .. ' ' .. " +
                "tostring(c.requiredMissionStatus) .. ' ' .. tostring(c.skipMissionStatus) .. ' ' .. " +
                "tostring(c.missionStatus) .. ' ' .. tostring(c.requiredVar) .. ' ' .. tostring(c.area) .. ' ' .. " +
                "tostring(c.levelCap))"));
        Check("c2 battlefield: Trial by Earth's proxy: C#, BattlefieldQuest:new's fields (Bastok's quest 61, not " +
              "repeatable, isQuest), no exp loss, not a mission, the Tuning Fork of Earth",
            $"csharp:{QC.BattlefieldKey.TrialByEarth} 1 61 false true false false {QC.KeyItem.TuningForkOfEarth}",
            Lua($"local c = xi.battlefield.contents[{tbe}] report(tostring(c.filename) .. ' ' .. " +
                "tostring(c.questArea) .. ' ' .. tostring(c.quest) .. ' ' .. tostring(c.repeatable) .. ' ' .. " +
                "tostring(c.isQuest) .. ' ' .. tostring(c.canLoseExp) .. ' ' .. tostring(c.isMission) .. ' ' .. " +
                "tostring(c.requiredKeyItems[1]))"));

        // a reload: the zones' lists and hooks are the same (Cactuar Suave keeps SC_Entrance and the events, the later
        // Lua fixture gets neither; its exit hook shows its container is there)
        Lua("InteractionGlobal.reload(true)");
        Check("c2 battlefield: after a reload the zones' contents and hooks are the same",
            $"{coos}|{wss}|csharp:{cKey}|csharp:{cKey}|||{BfFixtureLuaFile}",
            $"{ZoneContents(coo)}|{ZoneContents(ws)}|{Hooks(coo, "SC_Entrance", "onTrigger", cactuar)}|" +
            $"{Hooks(coo, "onEventUpdate", "32000", cactuar)}|" +
            $"{Hooks(coo, "SC_Entrance", "onTrigger", BfFixtureId)}|" +
            $"{Hooks(coo, "onEventUpdate", "32000", BfFixtureId)}|" +
            Hooks(coo, "Shimmering_Circle", "onTrigger", BfFixtureId));

        // the test copy of the fixture with its Lua file listed: at the Lua content's index, the list otherwise the
        // same
        Check("c2 battlefield: the Chamber of Oracles fixture's Lua file is there, its container the file's",
            $"True {BfFixtureLuaFile}",
            $"{File.Exists(Path.Combine(root, BfFixtureSourceFile))} {ContainerFile(BfFixtureContainer)}");
        var luaOrder = zone.ContainerOrder(lua);
        int luaAt = luaOrder.IndexOf(BfFixtureContainer);
        int mark = log.Count;
        zone.TestQuestScripts.Add(new SampleBattlefield());
        Lua("InteractionGlobal.reload(true)");
        var order = zone.ContainerOrder(lua);
        Check($"c2 battlefield: registered, the container at {BfFixtureContainer}'s index is the C# one",
            $"True {luaAt} csharp:{BfFixtureKey}",
            $"{luaAt >= 0} {order.IndexOf(BfFixtureContainer)} {ContainerFile(BfFixtureContainer)}");
        Check("  the list is otherwise the same", string.Join("\n", luaOrder), string.Join("\n", order));
        Check($"  contents[{BfFixtureId}] is it, in contentsByZone once; the zone's other hooks unchanged",
            $"csharp:{BfFixtureKey} 1 csharp:{cKey}|csharp:{BfFixtureKey}",
            Lua($"report(tostring(xi.battlefield.contents[{BfFixtureId}].filename))") + " " +
            ZoneContents(coo).Split(',').Count(x => x == $"{BfFixtureId}") + " " +
            $"{Hooks(coo, "SC_Entrance", "onTrigger", cactuar)}|" +
            Hooks(coo, "Shimmering_Circle", "onTrigger", BfFixtureId));
        Check("  no quests: line", "",
            string.Join(" | ", log.Skip(mark).Where(l => l.StartsWith("quests: ") && !IsRegistered(l))));

        // the Lua file hidden: the C# one takes the file's slot by its LegacyPath
        NewWorld(new[] { BfFixtureLuaFile }, false);
        zone.TestQuestScripts.Add(new SampleBattlefield(BfFixtureLuaFile));
        Lua("InteractionGlobal.reload(true)");
        order = zone.ContainerOrder(lua);
        Check("c2 battlefield: the Lua file hidden: inserted at its LegacyPath's slot, the list as with the file",
            $"{luaAt} csharp:{BfFixtureKey} True",
            $"{order.IndexOf(BfFixtureContainer)} {ContainerFile(BfFixtureContainer)} " +
            $"{order.SequenceEqual(luaOrder)}");

        // a broken one with no Lua file: the no-fallback line, the key in QuestLoadFailures, no container
        NewWorld(new[] { BfFixtureLuaFile }, false);
        zone.TestQuestScripts.Add(new SampleBattlefield(BfFixtureLuaFile, "No_Such_Circle"));
        mark = log.Count;
        Lua("InteractionGlobal.reload(true)");
        Check("c2 battlefield: a broken one with no Lua file: the no-fallback line",
            $"quests: C# battlefield {BfFixtureKey} failed to load and has no Lua fallback: " +
            $"no NPC No_Such_Circle in zone {coo}",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains("no Lua fallback"))));
        Check("  QuestLoadFailures has the key, no container has its id", $"{BfFixtureKey} False",
            $"{string.Join(",", zone.QuestLoadFailures)} {zone.ContainerOrder(lua).Contains(BfFixtureContainer)}");

        // an unknown constant with no Lua file at its LegacyPath: the no-fallback line, the key counted
        NewWorld(new[] { BfFixtureLuaFile }, false);
        zone.TestQuestScripts.Add(new SampleBattlefield(BfFixtureLuaFile, constName: "NO_SUCH_BATTLEFIELD"));
        mark = log.Count;
        Lua("InteractionGlobal.reload(true)");
        Check("c2 battlefield: an unknown constant with no Lua file: the no-fallback line, the key in " +
              "QuestLoadFailures",
            $"quests: C# battlefield {NoSuchKey} failed to load and has no Lua fallback: unknown battlefield " +
            $"constant|{NoSuchKey}",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains(NoSuchKey))) + "|" +
            string.Join(",", zone.QuestLoadFailures));
        // with the Lua file at its LegacyPath there: not registered, nothing counted
        NewWorld();
        zone.TestQuestScripts.Add(new SampleBattlefield(BfFixtureLuaFile, constName: "NO_SUCH_BATTLEFIELD"));
        mark = log.Count;
        Lua("InteractionGlobal.reload(true)");
        Check("c2 battlefield: an unknown constant with the Lua file there: not registered, nothing counted",
            $"quests: {NoSuchKey} not registered: unknown battlefield constant|",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains(NoSuchKey))) + "|" +
            string.Join(",", zone.QuestLoadFailures));

        // two classes with the key and no Lua file: the first registered, the second's no-fallback line
        NewWorld(new[] { BfFixtureLuaFile }, false);
        zone.TestQuestScripts.Add(new SampleBattlefield(BfFixtureLuaFile));
        zone.TestQuestScripts.Add(new SampleBattlefield(BfFixtureLuaFile));
        mark = log.Count;
        Lua("InteractionGlobal.reload(true)");
        string duplicateLine = $"quests: C# battlefield {BfFixtureKey} failed to load and has no Lua fallback: " +
                               "another C# container (";
        Check("c2 battlefield: a second class with the key and no Lua file: the no-fallback line, the key counted, " +
              "the first in C#",
            $"1 True|{BfFixtureKey}|csharp:{BfFixtureKey}",
            $"{log.Skip(mark).Count(l => l.Contains("no Lua fallback"))} " +
            $"{log.Skip(mark).Any(l => l.StartsWith(duplicateLine, StringComparison.Ordinal))}|" +
            $"{string.Join(",", zone.QuestLoadFailures)}|{ContainerFile(BfFixtureContainer)}");

        // the shared crate callback with no C# callback pending: logged, the crate stays shut (false)
        NewWorld();
        mark = log.Count;
        lua.PushRef(zone.openCrateCallback_);
        lua.Call(0, 1);
        bool opened = lua.ToBoolean(-1);
        lua.Pop(1);
        Check("c2 battlefield: the crate callback with none pending: logged, false",
            "quests: a C# battlefield crate callback ran with no callback pending; the crate stays shut|False",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains("crate callback"))) + $"|{opened}");

        // CSHARP_QUESTS_OFF with the Lua file there: the file stays in charge
        NewWorld(BfFixtureKey);
        zone.TestQuestScripts.Add(new SampleBattlefield());
        mark = log.Count;
        Lua("InteractionGlobal.reload(true)");
        Check("c2 battlefield: CSHARP_QUESTS_OFF with the Lua file: the Lua content stays, nothing logged",
            $"{BfFixtureLuaFile} {BfFixtureLuaFile} ", $"{ContainerFile(BfFixtureContainer)} " +
            Lua($"report(tostring(xi.battlefield.contents[{BfFixtureId}].filename))") + " " +
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains(BfFixtureKey))));

        // CSHARP_QUESTS_OFF with no Lua file: logged, it stays in C#
        NewWorld(new[] { BfFixtureLuaFile }, false, BfFixtureKey);
        zone.TestQuestScripts.Add(new SampleBattlefield(BfFixtureLuaFile));
        mark = log.Count;
        Lua("InteractionGlobal.reload(true)");
        Check("c2 battlefield: CSHARP_QUESTS_OFF with no Lua file: logged, it stays in C#",
            $"quests: {BfFixtureKey} in CSHARP_QUESTS_OFF has no Lua file; it stays in C#/csharp:{BfFixtureKey}",
            string.Join(" | ", log.Skip(mark).Where(l => l.Contains(BfFixtureKey))) + "/" +
            ContainerFile(BfFixtureContainer));

        // CSHARP_QUESTS_OFF for Cactuar Suave (no Lua file): it stays in C#
        NewWorld(cKey);
        Check("c2 battlefield: CSHARP_QUESTS_OFF for Cactuar Suave: it stays in C# (its file is gone)",
            $"csharp:{cKey}", Lua($"report(tostring(xi.battlefield.contents[{cactuar}].filename))"));
        zone.TestQuestScripts.Clear();
        NewWorld();
    }
}
