-----------------------------------
-- Campaign Operations Global (supply ops)
-- The ops NPC / Quartermaster supply-op functions
--   (xi.campaignops.opsOnTrigger / opsOnEventFinish / qmOnTrade / qmOnTrigger / qmOnEventFinish)
-- run in C#: src/XI.QuestContent/Campaign/CampaignOpsPort.cs
-- The thin per-NPC stubs (Rasdinice, Emhi_Tchaoryo, Quartermaster) forward to these globals.
-----------------------------------
xi = xi or {}
xi.campaignops = {}

return xi.campaignops
