-----------------------------------
-- Area: Southern San d'Oria [S]
--  NPC: Quartermaster
-- Type: Campaign supply-op fulfilment (orders and hands out the materiel)
-- Thin forwarder: logic in src/XI.QuestContent/Campaign/CampaignOpsPort.cs (quest rework C5 CO6)
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    xi.campaignops.qmOnTrigger(player, npc)
end

entity.onEventFinish = function(player, csid, option, npc)
    xi.campaignops.qmOnEventFinish(player, csid, option, npc)
end

return entity
