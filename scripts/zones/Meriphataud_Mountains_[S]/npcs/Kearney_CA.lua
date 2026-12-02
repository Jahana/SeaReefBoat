-----------------------------------
-- Area: Meriphataud Mountains [S]
--  NPC: Kearney, C.A.
-- Type: Campaign Arbiter (Allied Tags + the Allied menu)
-- !pos -445.812 23.742 605.904 97
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    xi.campaign.arbiterOnTrigger(player, npc)
end

entity.onEventFinish = function(player, csid, option, npc)
    xi.campaign.arbiterOnEventFinish(player, csid, option, npc)
end

return entity
