xi = xi or {}

---@enum xi.roeTrigger
xi.roeTrigger =
{
    DEFEAT_MOB           = 1,  -- Player kills a Mob (Counts for mobs killed by partymembers)
    USE_WEAPONSKILL      = 2,  -- Player Weapon skill used
    LOOT_ITEM            = 3,  -- Player successfully loots an item
    SUCCESSFUL_SYNTHESIS = 4,  -- Player synth success
    TAKE_DAMAGE          = 5,  -- Player takes Damage
    DEAL_DAMAGE          = 6,  -- Player deals Damage
    GAIN_EXPERIENCE      = 7,  -- Player gains EXP
    HEAL_ALLY            = 8,  -- Player heals self/ally with spell
    BUFF_ALLY            = 9,  -- Player buffs ally
    ACHIEVE_LEVEL        = 10, -- Player levelup
    COMPLETE_QUEST       = 11, -- Player completes quest
    COMPLETE_MISSION     = 12, -- Player completes mission
    HELM_SUCCESS         = 13, -- Player has a successful harvesting event
    CHOCOBO_DIG_SUCCESS  = 14, -- Player successfully chocobo digs
    UNITY_CHAT           = 15, -- Player uses Unity Chat
    MAGIC_BURST          = 16, -- Player performs a Magic Burst
    HEAL_UNITY_ALLY      = 17, -- Player heals someone in their party/alliance with the same Unity
    TRIGGER_NPC          = 18, -- Player talk to RoE - TODO: Make this generic and utilize for other NPCs
    SUCCESSFUL_FISH      = 19, -- Player reels in a fish (fishing); fired by CatchFish in ZoneHost.Fishing.cs (fish only, not item catches)
    CATCH_FISHING_ITEM   = 20, -- Player reels in a non-fish item (fishing); fired by CatchItem in ZoneHost.Fishing.cs (item catches only, the "rusted objects" record 1004)
    GOBBIE_SPECIAL_DIAL  = 21, -- Player spins the Gobbie Mystery Box's special dial, with tally points or an SP Gobbie Key (C# only, record 3779)
    CHOCOBO_RACE_SPECTATE = 22, -- A race's cutscene starts for a player in the Chocobo Circuit grandstand (C# only, record 3782)
}
