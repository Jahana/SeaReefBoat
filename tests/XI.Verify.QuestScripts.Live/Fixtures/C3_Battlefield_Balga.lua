-----------------------------------
-- quest rework C3 B0 (PR3; tests/XI.Verify.QuestScripts.Live/C2Battlefields.cs, C3Testimony.cs): a test-only Lua
-- battlefield on a constant no Lua file and no C# battlefield names (V_FORMATION, Balga's Dais), so no lane's port
-- moves it. QuestScripts.Live lists it as scripts/battlefields/Balgas_Dais/QSL_Fixture: in upper case it sorts before
-- every lower-case file name, so it is the zone's first content and keeps the zone's events and BC_Entrance's hooks
-- beside the C# Rank 2 Mission. Shattering Stars (MNK)'s fields (its entryRequirement and Maat's group left out), the
-- Monk's Testimony the testimony module wears, on an index no other content of the zone has
-- Since C3 Finale F2 its Battlefield:new is the class frozen in Fixtures/LuaBattlefieldClass.lua, which this suite's
-- worlds run after scripts/globals (scripts/globals/battlefield.lua holds no class)
-----------------------------------
local balgasID = zones[xi.zone.BALGAS_DAIS]
-----------------------------------

local content = Battlefield:new({
    zoneId         = xi.zone.BALGAS_DAIS,
    battlefieldId  = xi.battlefield.id.V_FORMATION,
    maxPlayers     = 1,
    levelCap       = xi.settings.main.MAX_LEVEL,
    allowSubjob    = false,
    cleanupDebuffs = true,
    timeLimit      = utils.minutes(10),
    index          = 18,
    entryNpc       = 'BC_Entrance',
    exitNpc        = 'Burning_Circle',
    requiredItems  =
    {
        xi.item.MONKS_TESTIMONY,
        wearMessage = balgasID.text.TESTIMONY_WEARS,
        wornMessage = balgasID.text.TESTIMONY_IS_TORN,
    },
})

return content:register()
