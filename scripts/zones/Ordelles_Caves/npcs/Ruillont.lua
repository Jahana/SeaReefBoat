-----------------------------------
-- Area: Ordelles Caves
--  NPC: Ruillont
-- Involved in Mission: The Rescue Drill
-- !pos -70 1 607 193
-----------------------------------
local ID = zones[xi.zone.ORDELLES_CAVES]
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    -- Ruillont Default Actions vary based on Nation
    -- nil params (not 0s) to reach showName / turn: a line without params, a 0x036 mode 2 as retail's (RD1 M0)
    if player:getNation() == xi.nation.SANDORIA then
        player:showText(npc, ID.text.RUILLONT_INITIAL_DIALOG + 2, nil, nil, nil, nil, true, false)
    else
        player:showText(npc, ID.text.RUILLONT_INITIAL_DIALOG + 1, nil, nil, nil, nil, true, false)
    end
end

return entity
