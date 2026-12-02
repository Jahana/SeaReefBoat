-----------------------------------
-- Area: Southern SandOria [S]
--  NPC: Alfred
-- Type: Campaign Evaluation Official (medal seal / evaluation)
-- !pos 94.723 0.999 -58.734 80
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    xi.campaign.evalOnTrigger(player, npc)
end

entity.onEventFinish = function(player, csid, option, npc)
    xi.campaign.evalOnEventFinish(player, csid, option, npc)
end

return entity
