-----------------------------------
-- Area: Windurst Waters
--  NPC: Churano-Shurano
-- !pos -60.8 -11.2 98.9 238
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    if not player:hasKeyItem(xi.keyItem.MAGICKED_ASTROLABE) then
        local cost = 10000
        if player:getLocalVar('Astrolabe') == 0 then
            player:startEvent(1080, cost)
        else
            player:startEvent(1081, cost)
        end
    else
        player:startEvent(280)
    end
end

entity.onEventUpdate = function(player, csid, option, npc)
    if csid == 1080 or csid == 1081 then
        if option == 1 and player:getGil() >= 10000 and not player:hasKeyItem(xi.keyItem.MAGICKED_ASTROLABE) then
            -- retail takes the gil and gives the key item here, with the update (the gil packet follows it, the key
            -- item's after the update's release), and only names it at the finish (retailtap-20261120-185713
            -- 19:42:28, RD1 G4). Held already (a second option 1 in the same event): nothing taken twice
            player:updateEvent(xi.keyItem.MAGICKED_ASTROLABE)
            player:delGil(10000)
            player:addKeyItem(xi.keyItem.MAGICKED_ASTROLABE)
        else
            player:updateEvent(0)
        end
    end
end

entity.onEventFinish = function(player, csid, option, npc)
    if csid == 1080 and option ~= xi.keyItem.MAGICKED_ASTROLABE then
        player:setLocalVar('Astrolabe', 1)
    elseif
        (csid == 1080 or csid == 1081) and
        option == xi.keyItem.MAGICKED_ASTROLABE and
        player:hasKeyItem(xi.keyItem.MAGICKED_ASTROLABE)
    then
        player:messageSpecial(zones[xi.zone.WINDURST_WATERS].text.KEYITEM_OBTAINED, xi.keyItem.MAGICKED_ASTROLABE)
    end
end

return entity
