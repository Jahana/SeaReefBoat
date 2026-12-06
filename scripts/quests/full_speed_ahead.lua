-----------------------------------
-- Full Speed Ahead! Helper
-----------------------------------
local batalliaID = zones[xi.zone.BATALLIA_DOWNS]
-----------------------------------

--[[
Debugging:
Start: !setplayervar <name> [QUEST]FullSpeedAhead 1
       !zone { Batallia Downs }

Reset Quest: !delquest 3 179

CharVar: [QUEST]FullSpeedAhead == ...
1 : Starting minigame on Normal Mode
2 : Starting minigame on Easy Mode
3 : Minigame active/playable
4 : Minigame complete, time to hand in

FULL_SPEED_AHEAD effect power:
0 : Normal Mode
1 : Easy Mode
]]--

xi = xi or {}
xi.full_speed_ahead = xi.full_speed_ahead or {}

-- Tuned to retail capture retailtap-20261205-094434 (one Normal Mode race, 10:18-10:22: the 0x075 packets):
-- - the objective updates every second; its duration field is 601
-- - Pep grows 4 every 3 seconds (shown 0, 1, 2, 4, 5, 6, 8, ...) and stops at 100; it is kept in thirds
-- - Motivation drains from about 0.5/s early to 2.5/s late in a race. A least-squares fit over the race gives
--   0.82 + 0.0073 * Pep per second; the rest of the variation (terrain? race time?) is not modelled. It is kept in
--   hundredths.
-- - food gives +30 Motivation; a cheer gives Pep / 2 and empties Pep (as before)
-- Easy Mode (effect power 1) keeps its old bonus: +1 Motivation and +1 Pep every 3 seconds.
xi.full_speed_ahead.duration              = 601
xi.full_speed_ahead.tick_seconds          = 1
xi.full_speed_ahead.motivation_decay      = 82   -- hundredths of a point per tick
xi.full_speed_ahead.motivation_decay_pep  = 0.73 -- hundredths per tick per point of Pep
xi.full_speed_ahead.motivation_food_bonus = 30
xi.full_speed_ahead.pep_growth            = 4    -- thirds of a point per tick
xi.full_speed_ahead.pep_max               = 100

local function getMotivation(player)
    return math.floor(player:getLocalVar('FSA_Motivation') / 100)
end

local function setMotivation(player, points)
    player:setLocalVar('FSA_Motivation', utils.clamp(points * 100, 0, 10000))
end

-- adds points to the kept hundredths (the fraction stays), capped at 100; returns the Motivation shown
local function addMotivation(player, points)
    player:setLocalVar('FSA_Motivation', utils.clamp(player:getLocalVar('FSA_Motivation') + points * 100, 0, 10000))
    return getMotivation(player)
end

local function getPep(player)
    return math.floor(player:getLocalVar('FSA_Pep') / 3)
end

xi.full_speed_ahead.onEffectGain = function(player, effect)
    player:setLocalVar('FSA_Time', GetSystemTime() + xi.full_speed_ahead.duration)
    setMotivation(player, 100)
    player:setLocalVar('FSA_Pep', 0)
    player:setLocalVar('FSA_Food', 0xFF)
    player:setLocalVar('FSA_FoodCount', 0)
    -- NOTE: This used to be mount id 1: QUEST_RAPTOR, but it appears to have changed
    player:addStatusEffect(xi.effect.MOUNTED, { power = xi.mount.RAPTOR, origin = player, tick = 3 })
    player:setCharVar('[QUEST]FullSpeedAhead', 3)
end

xi.full_speed_ahead.onEffectLose = function(player, effect)
    player:delStatusEffectSilent(xi.effect.MOUNTED)
    player:countdown(0)
    player:enableEntities({})

    -- If in Batallia Downs and didn't get the completion flag (failed/dismounted)
    if
        player:getZoneID() == xi.zone.BATALLIA_DOWNS and
        player:getCharVar('[QUEST]FullSpeedAhead') ~= 4
    then
        player:startEvent(26, 0, effect:getPower())
    end
end

xi.full_speed_ahead.tick = function(player, effect)
    -- TODO: slow mount speed under 50% motivation
    -- TODO: motivation drains faster when climbing steep hills, red exclamation mark and sweat animation
    -- Motivation drains by the Pep held now; the update shows Pep before this tick's growth (retail: 0, 0, 1, 2, 4)
    local power = effect:getPower()
    local pep   = getPep(player)
    local drain = xi.full_speed_ahead.motivation_decay + math.floor(xi.full_speed_ahead.motivation_decay_pep * pep)
    player:setLocalVar('FSA_Motivation', utils.clamp(player:getLocalVar('FSA_Motivation') - drain + power * 33, 0, 10000))
    player:setLocalVar('FSA_Pep', math.min(player:getLocalVar('FSA_Pep') + xi.full_speed_ahead.pep_growth + power, xi.full_speed_ahead.pep_max * 3))

    local timeLeft   = player:getLocalVar('FSA_Time') - GetSystemTime()
    local motivation = getMotivation(player)
    local foodByte   = player:getLocalVar('FSA_Food')
    -- local food_count = player:getLocalVar('FSA_FoodCount')

    local foodData = {}
    for i = 0, 7 do
        if bit.band(foodByte, bit.lshift(1, i)) > 0 then
            table.insert(foodData, batalliaID.npc.BLUE_BEAM_BASE + i)
            table.insert(foodData, batalliaID.npc.RAPTOR_FOOD_BASE + i)
        end
    end

    if
        motivation <= 0 or
        timeLeft <= 0 or
        not player:hasStatusEffect(xi.effect.MOUNTED)
    then
        player:delStatusEffectSilent(xi.effect.FULL_SPEED_AHEAD)
    else
        local objective = {
            countdown = timeLeft,
            bars = {
                [1] = {
                    title = 'Motivation',
                    value = motivation
                },
                [2] = {
                    title = 'Pep',
                    value = pep
                }
            }
        }
        player:objectiveUtility(objective)
        player:enableEntities(foodData)
    end
end

xi.full_speed_ahead.onTriggerAreaEnter = function(player, index)
    local foodByte   = player:getLocalVar('FSA_Food')
    local foodCount  = player:getLocalVar('FSA_FoodCount')

    if index == 9 and foodCount >= 5 then -- Syrillia
        player:startEvent(24) -- End CS and teleport
    elseif bit.band(foodByte, bit.lshift(1, index - 1)) > 0 then
        local newFoodByte = foodByte - bit.lshift(1, index - 1)
        player:setLocalVar('FSA_Food', newFoodByte)
        player:setLocalVar('FSA_FoodCount', foodCount + 1)

        local newFoodCount  = player:getLocalVar('FSA_FoodCount')
        addMotivation(player, xi.full_speed_ahead.motivation_food_bonus)

        -- Hearts
        player:independentAnimation(player, 251, 4)

        player:messageSpecial(batalliaID.text.RAPTOR_OVERCOME_MUNCHIES, newFoodCount, 5)

        if newFoodCount == 5 then
            player:messageSpecial(batalliaID.text.MEET_SYRILLIA)
        end
    end
end

xi.full_speed_ahead.onCheer = function(player)
    local timeLeft   = player:getLocalVar('FSA_Time') - GetSystemTime()
    local newMotivation = addMotivation(player, getPep(player) / 2)

    local objective = {
        countdown = timeLeft,
        bars = {
            [1] = {
                title = 'Motivation',
                value = newMotivation
            },
            [2] = {
                title = 'Pep',
                value = 0
            }
        }
    }

    player:setLocalVar('FSA_Pep', 0)

    player:messageSpecial(batalliaID.text.RAPTOR_SECOND_WIND)

    -- Music Notes
    player:independentAnimation(player, 252, 4)

    player:objectiveUtility(objective)
end

xi.full_speed_ahead.completeGame = function(player)
    player:setCharVar('[QUEST]FullSpeedAhead', 4)
    player:delStatusEffectSilent(xi.effect.FULL_SPEED_AHEAD)
    player:setPos(-100, 0, 180, 43, 244)
end

xi.fsa = xi.full_speed_ahead

return xi.full_speed_ahead -- NOTE: This return does nothing apart from silence the hot-reloader
