-----------------------------------
-- Area: Southern San d'Oria [S]
--  NPC: Quartermaster
-- Type: Campaign supply-op fulfilment (orders the materiel, takes it in trade)
-- Thin forwarder: logic in src/XI.QuestContent/Campaign/CampaignOpsPort.cs (quest rework C5 CO6)
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrade = function(player, npc, trade)
    xi.campaignops.qmOnTrade(player, npc, trade)
end

entity.onTrigger = function(player, npc)
    xi.campaignops.qmOnTrigger(player, npc)
end

entity.onEventFinish = function(player, csid, option, npc)
    xi.campaignops.qmOnEventFinish(player, csid, option, npc)
end

return entity
