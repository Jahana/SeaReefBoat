-----------------------------------
-- quest rework C3 B5 (tests/XI.Verify.QuestGolden.Live/GateB2.cs): a test-only Lua battlefield that only the startup
-- gate's GateB2 fixture world loads, on a constant no Lua file and no C# battlefield names (MIRROR_IMAGES, Qu'Bia
-- Arena), so no lane's port moves it. The gate lists it as scripts/battlefields/QuBia_Arena/GateB2_First: in upper
-- case it sorts before every lower-case file name, so it is the zone's first content and its register pass sets up
-- BC_Entrance's hooks, as a Lua Awful Autopsy did until B5. No required items: no content of the zone is shadowed by
-- it, so a worn waiver of the zone holds for its Lua owner alone. Index 17 (Mirror Images' place in
-- ENTERING_THE_BATTLEFIELD_FOR), which no other content of the zone has
-- Since C3 Finale F2 its Battlefield:new is the class frozen in tests/XI.Verify.QuestScripts.Live/Fixtures/
-- LuaBattlefieldClass.lua, which the fixture world runs after scripts/globals (battlefield.lua holds no class)
-----------------------------------

local content = Battlefield:new({
    zoneId        = xi.zone.QUBIA_ARENA,
    battlefieldId = xi.battlefield.id.MIRROR_IMAGES,
    maxPlayers    = 6,
    timeLimit     = utils.minutes(30),
    index         = 17,
    entryNpc      = 'BC_Entrance',
    exitNpc       = 'Burning_Circle',
})

return content:register()
