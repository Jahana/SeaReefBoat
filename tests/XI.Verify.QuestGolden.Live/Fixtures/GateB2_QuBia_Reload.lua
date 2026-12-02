-----------------------------------
-- quest rework C3 B5 (tests/XI.Verify.QuestGolden.Live/GateB2.cs): a test-only Lua battlefield that only the startup
-- gate's GateB2 fixture world loads, on a constant no Lua file and no C# battlefield names (FURIOUS_FINALE, Qu'Bia
-- Arena). The gate lists it as scripts/battlefields/QuBia_Arena/gate_b2_reload: in lower case it sorts among the
-- zone's other files, after GateB2_First, so it is a Lua content naming BC_Entrance that is not the zone's first, the
-- one the gate's !reloadbattlefield reloads (as Brothers D'Aurphe was until B5). Index 18 (A Furious Finale's place in
-- ENTERING_THE_BATTLEFIELD_FOR), which no other content of the zone has
-- Since C3 Finale F2 its Battlefield:new is the class frozen in tests/XI.Verify.QuestScripts.Live/Fixtures/
-- LuaBattlefieldClass.lua, which the fixture world runs after scripts/globals (battlefield.lua holds no class)
-----------------------------------

local content = Battlefield:new({
    zoneId        = xi.zone.QUBIA_ARENA,
    battlefieldId = xi.battlefield.id.FURIOUS_FINALE,
    maxPlayers    = 6,
    timeLimit     = utils.minutes(30),
    index         = 18,
    entryNpc      = 'BC_Entrance',
    exitNpc       = 'Burning_Circle',
})

return content:register()
