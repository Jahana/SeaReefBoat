-----------------------------------
-- Area: Batallia Downs [S]
--  NPC: Crypt Door
-- !pos 172.700 6.751 -411.508 84
-- Takes players into The Eldieme Necropolis [S]. Retail (retailtap-20261205-094434 10:06:42): cs 18 with no params,
-- update option 0, finish option 1, then the server moves the char to (420.044, -55.999, -119.777, rot 192) in zone 175
-- with no zone-line request.
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    player:startEvent(18)
end

entity.onEventFinish = function(player, csid, option, npc)
    if csid == 18 and option == 1 then
        player:setPos(420.044, -55.999, -119.777, 192, xi.zone.THE_ELDIEME_NECROPOLIS_S)
    end
end

return entity
