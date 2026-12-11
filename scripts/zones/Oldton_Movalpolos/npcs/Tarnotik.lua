-----------------------------------
-- Area: Oldton Movalpolos
--  NPC: Tarnotik
-- !pos 160.896 10.999 -55.659 11
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrade = function(player, npc, trade)
    if
        player:getCurrentMission(xi.mission.log_id.COP) >= xi.mission.id.cop.THREE_PATHS and
        npcUtil.tradeHas(trade, xi.item.SNOW_LILY)
    then
        -- RD1 M2 (ruling 2026-12-07, inferred: no capture): the lily shown taken before the cutscene; its finish
        -- warps, so it still confirms the trade at the end (takingTrade, ours)
        player:takingTrade(32)
        player:startCutscene(32)
    end
end

entity.onTrigger = function(player, npc)
    if math.randomInt(1, 100) <= 50 then -- TODO: this isn't retail at all.
        player:startEvent(30)
    else
        player:startEvent(31, { canSkip = true })
    end
end

entity.onEventFinish = function(player, csid, option, npc)
    if csid == 32 then
        player:confirmTrade()
        player:setPos(-116, -119, -620, 253, 13)
    end
end

return entity
