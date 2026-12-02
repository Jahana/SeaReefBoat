-- QuestScripts.Live c3 B2: a module whose condition is false: its override of a battlefield method is not in effect,
-- and the loader logs nothing for it
require('modules/module_utils')
local m = Module:new('c3_b2_battlefield_disabled', false)
m:addOverride('Battlefield.onEntryTrade', function(self, player, npc, trade, onUpdate)
    return super(self, player, npc, trade, onUpdate)
end)
