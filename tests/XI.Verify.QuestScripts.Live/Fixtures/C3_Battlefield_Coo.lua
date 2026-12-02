-----------------------------------
-- quest rework C3 B0 (PR3; tests/XI.Verify.QuestScripts.Live/C2Battlefields.cs): a test-only Lua battlefield on a
-- constant no Lua file and no C# battlefield names (DRAGON_SCALES, Chamber of Oracles), so no lane's port moves it.
-- QuestScripts.Live lists it as scripts/battlefields/Chamber_of_Oracles/qsl_fixture: in lower case it sorts after
-- cactuar_suave (C#), so the zone's events and SC_Entrance's hooks stay Cactuar Suave's. Eye of the Storm's fields
-- (its mobs and loot left out) on an index no other content of the zone has
-- Since C3 Finale F2 its Battlefield:new is the class frozen in Fixtures/LuaBattlefieldClass.lua, which this suite's
-- worlds run after scripts/globals (scripts/globals/battlefield.lua holds no class)
-----------------------------------
local chamberOfOraclesID = zones[xi.zone.CHAMBER_OF_ORACLES]
-----------------------------------

local content = Battlefield:new({
    zoneId        = xi.zone.CHAMBER_OF_ORACLES,
    battlefieldId = xi.battlefield.id.DRAGON_SCALES,
    maxPlayers    = 6,
    timeLimit     = utils.minutes(30),
    index         = 9,
    entryNpc      = 'SC_Entrance',
    exitNpc       = 'Shimmering_Circle',
    requiredItems =
    {
        xi.item.LACHESIS_ORB,
        wearMessage = chamberOfOraclesID.text.A_CRACK_HAS_FORMED,
        wornMessage = chamberOfOraclesID.text.ORB_IS_CRACKED,
    },
})

return content:register()
