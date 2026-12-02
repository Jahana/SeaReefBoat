-----------------------------------
-- Area: Southern San d'Oria [S]
--  NPC: Allied Ensign
-- Type: Campaign Operations instanced-ops NPC (sends a char who accepted an instanced op into its battlefield)
-- Thin forwarder: logic in src/XI.QuestContent/Campaign/CampaignOpsInstancedPort.cs (quest rework C5 CO7).
-- onEventFinish returns the instance_list id to start; the stub calls player:createInstance(id) -- the engine's
-- request queue (decision D6, the ambuscade pattern), not xi.instance.lookup.
-----------------------------------
---@type TNpcEntity
local entity = {}

entity.onTrigger = function(player, npc)
    xi.campaignopsinstanced.ensignOnTrigger(player, npc)
end

entity.onEventFinish = function(player, csid, option, npc)
    local instanceId = xi.campaignopsinstanced.ensignOnEventFinish(player, csid, option, npc)
    if instanceId and instanceId > 0 then
        player:createInstance(instanceId)
    end
end

return entity
