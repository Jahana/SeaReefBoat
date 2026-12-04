-----------------------------------
-- Area: Escha - Zi'Tah Island (288)
--  NPC: Undulating Confluence
-- !pos --344.275 1.659 -182.613 288
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    -- retail sends the zone id in num[0] (retailtap-20261121-184455 19:49:19: cs 4 num[0] = 288)
    player:startEvent(4, player:getZoneID())
end

entity.onEventFinish = function(player, csid, option, npc)
    if csid == 4 and option == 1 then
        xi.teleport.to(player, xi.teleport.id.QUFIM_CONFLUENCE)
    end
end

return entity
