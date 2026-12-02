-- QuestScripts.Live c5 p1: a module override of a C# instance script's hook under scripts/zones (the zones twin of
-- Ilrusi Atoll's Extermination, C5Instances.cs). Its super must be the C# hook, on every run and after a later pass
require('modules/module_utils')
local m = Module:new('c5_p1_zones_super')
m:addOverride('xi.zones.Ilrusi_Atoll.instances.extermination.onEventFinish', function(player, csid, option, npc)
    -- the override's environment is its own table (applyOverride's setfenv): the count goes on _G
    _G.c5p1Wraps = (_G.c5p1Wraps or 0) + 1
    -- an override that became its own super (wrapped twice) would recurse: fail fast instead
    if _G.c5p1Wraps > 3 then
        error('c5 p1: the override is its own super')
    end
    return super(player, csid, option, npc)
end)
