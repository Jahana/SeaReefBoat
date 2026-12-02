using System;
using QC = XI.QuestContent;

// quest rework C3 Finale F2 (wt/quest-c3-finale-sdd/F0-design.md, sections 1, 4 and 5): scripts/globals/battlefield.lua
// keeps its path, its data tables and the functions the C# calls, and holds no class. A world without the frozen
// class copy is the engine's: Battlefield is a bare Container class (the C# action builders call its event,
// progressEvent and progressOptionalCutscene), Battlefield.new errors loudly at the caller's line (an old Lua
// battlefield written as Battlefield:new(...) fails with the message, not a nil call), BattlefieldMission and
// BattlefieldQuest are gone, onBattlefieldEnter is the empty base the testimony module's override takes as its super
// (the C# framework's seam stands in for it), and the C# battlefields register as before. Every other world of this
// suite runs Fixtures/LuaBattlefieldClass.lua (the class frozen at F2's base, ScriptEngine.ExtraGlobalFiles) after
// scripts/globals and before the modules, so the two Lua battlefield fixtures are built with the frozen class
internal static partial class Program
{
    private const string LuaBattlefieldClassFile = "tests/XI.Verify.QuestScripts.Live/Fixtures/LuaBattlefieldClass.lua";
    // whether the next worlds run the frozen class (false: the engine's framework, and no battlefield fixture listed)
    private static bool luaBattlefieldClass_ = true;
    private const string LuaBattlefieldsGone = "Lua battlefields are gone; write a C# BattlefieldScript";

    // the number of xi.battlefield.contents entries
    private static string ContentCount() =>
        Lua("local n = 0 for _ in pairs(xi.battlefield.contents) do n = n + 1 end report(tostring(n))");

    private static void RunC3FinaleF2()
    {
        Console.WriteLine("quest rework C3 Finale F2: battlefield.lua holds no class");
        NewWorld();
        string withClass = ContentCount();
        luaBattlefieldClass_ = false;
        try
        {
            NewWorld();
        }
        finally
        {
            luaBattlefieldClass_ = true;
        }
        int cactuar = QC.Battlefield.CactuarSuave;
        string cKey = QC.BattlefieldKey.CactuarSuave;
        Check("c3 finale F2: the engine's framework: an old Lua battlefield's Battlefield:new, " +
              "BattlefieldMission:new and BattlefieldQuest:new each fail at its own line with the loud message",
            $"false|f2_old_battlefield:2: {LuaBattlefieldsGone} / false|f2_old_mission:3: {LuaBattlefieldsGone} / " +
            $"false|f2_old_quest:4: {LuaBattlefieldsGone}",
            Lua(@"
                local said = {}
                for _, c in ipairs({ { 'Battlefield', 'f2_old_battlefield', 1 },
                    { 'BattlefieldMission', 'f2_old_mission', 2 }, { 'BattlefieldQuest', 'f2_old_quest', 3 } }) do
                    local f = loadstring(string.rep('local zone = 1\n', c[3]) ..
                        'local content = ' .. c[1] .. ':new({ zoneId = zone })\nreturn content:register()\n',
                        '=' .. c[2])
                    local ok, err = pcall(f)
                    said[#said + 1] = tostring(ok) .. '|' .. tostring(err)
                end
                report(table.concat(said, ' / '))"));
        Check("c3 finale F2: ... Battlefield is a bare Container class: its own fields are __eq, __index, new and " +
              "onBattlefieldEnter; BattlefieldMission and BattlefieldQuest are tables whose one field, new, is " +
              "Battlefield.new",
            "__eq,__index,new,onBattlefieldEnter|true|table table|new new|true true",
            Lua(@"
                local function keys(t)
                    local k = {}
                    for name in pairs(t) do k[#k + 1] = tostring(name) end
                    table.sort(k)
                    return table.concat(k, ',')
                end
                local m, q = BattlefieldMission, BattlefieldQuest
                local tables = type(m) == 'table' and type(q) == 'table'
                report(keys(Battlefield) .. '|' .. tostring(Battlefield.__index == Battlefield) .. '|' ..
                    type(m) .. ' ' .. type(q) .. '|' ..
                    (tables and keys(m) .. ' ' .. keys(q) or '-') .. '|' ..
                    (tables and tostring(rawget(m, 'new') == Battlefield.new) .. ' ' ..
                        tostring(rawget(q, 'new') == Battlefield.new) or '-'))"));
        // (container.lua runs again after battlefield.lua, so the class's metatable holds the Container table of its
        // own load, not the global one: the methods are told by their file)
        Check("c3 finale F2: ... the C# action builders' methods through it are Container's (event, progressEvent, " +
              "progressOptionalCutscene), as its metatable's new",
            "true true true true",
            Lua(@"
                local function container(f)
                    return tostring(type(f) == 'function' and
                        debug.getinfo(f, 'S').source:find('scripts/globals/interaction/container.lua', 1, true) ~= nil)
                end
                report(container(Battlefield.event) .. ' ' .. container(Battlefield.progressEvent) .. ' ' ..
                    container(Battlefield.progressOptionalCutscene) .. ' ' ..
                    container(getmetatable(Battlefield).__index.new))"));
        Check("c3 finale F2: ... onBattlefieldEnter is battlefield.lua's empty base (runs, returns nothing)",
            "true 0 true",
            Lua(@"
                local r = { pcall(Battlefield.onBattlefieldEnter, Battlefield, nil, nil) }
                report(tostring(r[1]) .. ' ' .. tostring(#r - 1) .. ' ' ..
                    tostring(debug.getinfo(Battlefield.onBattlefieldEnter, 'S').source:find(
                        'scripts/globals/battlefield.lua', 1, true) ~= nil))"));
        Check("c3 finale F2: ... the data tables and the functions the C# calls stay",
            "table table table table table table table table|function function function function function",
            Lua(@"
                local b = xi.battlefield
                report(table.concat({ type(b.contents), type(b.contentsByZone), type(b.status), type(b.returnCode),
                    type(b.leaveCode), type(b.id), type(b.itemUses), type(xi.loot.weight) }, ' ') .. '|' ..
                    table.concat({ type(b.getMaxAreas), type(b.getBattlefieldOptions), type(b.rejectLevelSyncedParty),
                    type(b.SendTimePrompts), type(onBattlefieldHandlerInitialize) }, ' '))"));
        Check("c3 finale F2: ... the C# battlefields register on it (Cactuar Suave's proxy), the world loads with no " +
              "error, and it has the class world's contents but the two Lua fixtures",
            $"csharp:{cKey} 0 {(int.TryParse(withClass, out int n) ? n - 2 : -1)}",
            Lua($"report(tostring(xi.battlefield.contents[{cactuar}].filename))") + $" {scripts.LoadErrors} " +
            ContentCount());

        // the other worlds: the frozen class, run after scripts/globals
        NewWorld();
        Check("c3 finale F2: the suite's other worlds: Battlefield:new, its methods, BattlefieldMission:new and " +
              "BattlefieldQuest:new are the frozen class's (Fixtures/LuaBattlefieldClass.lua)",
            "true true true true",
            Lua(@"
                local file = '@tests/XI.Verify.QuestScripts.Live/Fixtures/LuaBattlefieldClass.lua'
                local function frozen(f)
                    return tostring(type(f) == 'function' and debug.getinfo(f, 'S').source == file)
                end
                report(frozen(Battlefield.new) .. ' ' .. frozen(Battlefield.register) .. ' ' ..
                    frozen(BattlefieldMission.new) .. ' ' .. frozen(BattlefieldQuest.new))"));
        Check("c3 finale F2: ... the two Lua fixtures are contents of that class, from their files",
            $"true true {BfFixtureLuaFile} {BalgaFixtureLuaFile} 0",
            Lua($@"
                local a, b = xi.battlefield.contents[{BfFixtureId}], xi.battlefield.contents[{BalgaFixtureId}]
                report(tostring(getmetatable(a) == Battlefield) .. ' ' .. tostring(getmetatable(b) == Battlefield) ..
                    ' ' .. tostring(a.filename) .. ' ' .. tostring(b.filename))") + $" {scripts.LoadErrors}");
    }
}
