-----------------------------------
-- xi.campaignopsinstanced: the campaign instanced-ops namespace (quest rework C5 CO7).
--
-- Defines no functions. XI.QuestContent's CampaignOpsInstancedPort (a LuaGlobalPort) supplies ensignOnTrigger and
-- ensignOnEventFinish at register time, exactly as xi.campaignops is supplied by CampaignOpsPort. The Allied Ensign's
-- thin per-NPC stub forwards here; all logic is C# (ruling C: "no Lua logic").
-----------------------------------
xi = xi or {}
xi.campaignopsinstanced = {}

return xi.campaignopsinstanced
