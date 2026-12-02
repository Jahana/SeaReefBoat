-----------------------------------
-- Area: Windurst Waters [S]
--  NPC: Emhi Tchaoryo
-- Type: Campaign Operations NPC (offers supply ops, takes op reports)
-- Thin forwarder: logic in src/XI.QuestContent/Campaign/CampaignOpsPort.cs (quest rework C5 CO6)
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    xi.campaignops.opsOnTrigger(player, npc)
end

entity.onEventFinish = function(player, csid, option, npc)
    xi.campaignops.opsOnEventFinish(player, csid, option, npc)
end

return entity
