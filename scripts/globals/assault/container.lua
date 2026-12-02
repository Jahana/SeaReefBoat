-----------------------------------
-- Assault Instance Functions
-----------------------------------
xi = xi or {}
xi.assault = xi.assault or {}
xi.assault.contents = xi.assault.contents or {}
xi.assault.contentsByZone = xi.assault.contentsByZone or {}
-----------------------------------
-- Lua assaults are retired (quest rework C5 X1). The InstanceAssault class and its per-instance hooks are gone; an
-- assault is now a C# AssaultScript (src/XI.QuestContent/Assaults), and ZoneHost.AssaultScripts registers each one
-- into xi.assault.contents[assaultID] and xi.assault.contentsByZone[zoneID] exactly as InstanceAssault:register() did.
-- The functions below stay Lua (ruling 2026-11-24, like instance.lua): the zone NPC and mob scripts call them by name
-- and the ILuaGlobalCall surface cannot express them. Writing a new Lua assault is an error.
-----------------------------------

InstanceAssault = {}

function InstanceAssault:new()
    error('Lua assaults are gone; write a C# AssaultScript (see src/XI.QuestContent/Assaults)')
end

-----------------------------------
-- Entry Prerequisites
-----------------------------------

xi.assault.checkRequirements = function(player, content)
    return player:hasKeyItem(content.requiredOrders) and
        player:getCurrentAssault() == content.assaultID and
        player:getCharVar('assaultEntered') == 0 and
        player:getCharVar('AssaultFailed') == 0 and
        player:getMainLvl() >= 50
end

xi.assault.hasOrders = function(player)
    for _, assaultOrders in pairs(xi.assault.assaultOrders) do
        if player:hasKeyItem(assaultOrders) then
            return true
        end
    end

    return false
end

-----------------------------------
-- Runic Portal Entry Flow
-----------------------------------

-- Search first for eligible assaults. If failed search instead for eligible instances
xi.assault.onRunicTrigger = function(player, npc, zone)
    local chosenAssault
    for _, eligibleAssault in ipairs(xi.assault.contentsByZone[zone] or {}) do
        if xi.assault.checkRequirements(player, eligibleAssault) then
            chosenAssault = eligibleAssault
            break
        end
    end

    if
        chosenAssault ~= nil and
        not player:hasKeyItem(xi.keyItem.ASSAULT_ARMBAND)
    then
        player:messageSpecial(zones[player:getZoneID()].text.MISSING_KEY_ITEM, xi.keyItem.ASSAULT_ARMBAND)
        return
    end

    if chosenAssault == nil then
        if not xi.instance.onTrigger(player, npc, zone) then
            player:messageSpecial(zones[player:getZoneID()].text.NOTHING_HAPPENS)
            return
        end
    else
        xi.instance.clearInstance(player)
        player:setLocalVar('INSTANCE_ID', chosenAssault.instanceID)
        player:startEvent(unpack(chosenAssault.entranceParams.entryEvent))
    end
end

xi.assault.onAssaultUpdate = function(player, csid, option, npc)
    local levelCap = xi.assault.levelCapByIndex[bit.band(option, 0x03)]
    local ID       = zones[player:getZoneID()]

    player:setLocalVar('AssaultCap', levelCap)

    if
        player:getGMLevel() == 0 and
        player:getPartySize() < xi.settings.main.ASSAULT_MINIMUM
    then
        player:messageSpecial(ID.text.MEMBER_TOO_FAR - 1, xi.settings.main.ASSAULT_MINIMUM)
        player:instanceEntry(npc, 1)
        return
    elseif player:checkSoloPartyAlliance() == 2 then
        player:messageText(player, ID.text.MEMBER_NO_REQS + 1, false)
        player:instanceEntry(npc, 1)
        return
    end

    xi.instance.onEventUpdate(player, csid, option, npc)
end

xi.assault.onEventFinish = function(player, csid, option, npc)
    local assaultInfo = xi.assault.contents[player:getCurrentAssault()]
    if assaultInfo then
        xi.instance.onEventFinish(player, csid, option, npc, assaultInfo.entranceParams.confirmEvent)
    else
        xi.instance.onEventFinish(player, csid, option, npc)
    end
end

-----------------------------------
-- Mob Level Scaling
-----------------------------------

xi.assault.adjustMobLevel = function(mob)
    local instance     = mob:getInstance()
    local levelCap     = instance:getLevelCap()
    local reducedLevel = 75 - levelCap

    if levelCap ~= 0 then
        mob:setMobLevel(mob:getMainLvl() - reducedLevel)
    end
end

-----------------------------------
-- Completion / Failure
-----------------------------------

local function awardCompletionPoints(player, instance)
    if not instance then
        return
    end

    local assaultID  = player:getCurrentAssault()
    local content    = xi.assault.contents[assaultID]
    local basePoints = content and content.basePoints
    if not basePoints then
        return
    end

    local chars               = instance:getChars()
    local playerPointMod      = math.max((#chars - 3) * 0.1, 0)
    local basePointsForMember = basePoints - (basePoints * playerPointMod) -- Base points before per-member bonuses
    local pointsArea          = xi.assault.missionToArea[assaultID]
    local zoneText            = zones[instance:getZone():getID()].text

    for _, member in pairs(chars) do
        if member:getLocalVar('AssaultPointsAwarded') == 0 then
            member:setLocalVar('AssaultPointsAwarded', 1)

            local points         = basePointsForMember
            local promotionBonus = 1

            -- Leader Bonus
            if member:getCharVar('Assault_Armband') == 1 then
                points = points * 1.1
            end

            -- First time completion bonus
            if not member:hasCompletedAssault(assaultID) then
                promotionBonus = 5
                points         = points * 1.5
            end

            if pointsArea then
                local assaultPointsEarned = math.floor(points)

                -- Players earn the displayed points, minus the 100 points already awarded on entry.
                member:addAssaultPoint(pointsArea, math.max(assaultPointsEarned - 100, 0))
                member:messageSpecial(zoneText.ASSAULT_POINTS_OBTAINED, assaultPointsEarned)
            end

            member:setVar('AssaultPromotion', member:getCharVar('AssaultPromotion') + promotionBonus)
            member:setVar('AssaultComplete', 1)

            member:setCharVar('assaultEntered', 0)
            member:setCharVar('Assault_Armband', 0)
            member:startEvent(102)
        end
    end

    -- Cleanup remaining mobs
    for _, mob in pairs(instance:getMobs()) do
        DespawnMob(mob:getID(), instance)
    end
end

local function exitToZone(player, exitZone)
    local instance = player:getInstance()
    if not instance then
        return
    end

    local chars = instance:getChars()
    for _, entity in pairs(chars) do
        entity:setPos(0, 0, 0, 0, exitZone)
    end
end

xi.assault.instanceOnEventFinish = function(player, csid, exitZone)
    if csid == 102 then
        exitToZone(player, exitZone)
    end
end

xi.assault.runeReleaseFinish = function(player, csid, option, npc, exitZone)
    if csid == 100 and option == 1 then
        awardCompletionPoints(player, player:getInstance())
    elseif csid == 102 and exitZone then
        exitToZone(player, exitZone)
    end
end
