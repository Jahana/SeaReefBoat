-----------------------------------
-- Seals and Crests trade (Shami/Shemo)
-----------------------------------
xi = xi or {}
xi.seals = xi.seals or {}

---@class sealItems
---@field [xi.item] { [integer]: integer, [integer]: integer }
xi.seals.sealItems =
{
    -- Trade Item ID              Seal ID, Retrieve Option
    [xi.item.BEASTMENS_SEAL       ] = { 0, 2 },
    [xi.item.KINDREDS_SEAL        ] = { 1, 1 },
    [xi.item.KINDREDS_CREST       ] = { 2, 3 },
    [xi.item.HIGH_KINDREDS_CREST  ] = { 3, 4 },
    [xi.item.SACRED_KINDREDS_CREST] = { 4, 5 },
}

---@nodiscard
---@param trade CTradeContainer
---@return table
local function getSealTradeOption(trade)
    local sealsInTrade = {}
    for itemID, sealData in pairs(xi.seals.sealItems) do
        if npcUtil.tradeHas(trade, itemID) then
            table.insert(sealsInTrade, { itemID, trade:getItemQty(itemID) })
        end
    end

    return sealsInTrade
end

-- Trading Seals/Crests
function xi.seals.onTrade(player, npc, trade, eventParams)
    local sealOptions = getSealTradeOption(trade)

    if next(sealOptions) then
        local confirmedSeals = {}
        for _, sealOption in ipairs(sealOptions) do
            local itemId = sealOption[1]
            local storedSeals = player:getSeals(xi.seals.sealItems[itemId][1])
            local itemCount   = sealOption[2]
            eventParams[xi.seals.sealItems[itemId][1] + 2] = bit.lshift(storedSeals + itemCount, 16)
            table.insert(confirmedSeals, { itemId, itemCount })
        end

        -- retail takes the seals before the event (RD1 M2: Shami cs 321, retailtap-20261127-124256 14:33:34): every
        -- seal confirmed first (tradeHas confirmed one of each), so the event shows them all taken; the confirmTrade
        -- below then takes them (takingTrade, ours)
        for _, sealData in ipairs(confirmedSeals) do
            trade:confirmItem(sealData[1], sealData[2])
        end

        player:takingTrade(eventParams[1])
        player:startEvent(unpack(eventParams))
        for _, sealData in ipairs(confirmedSeals) do
            local itemId = sealData[1]
            local sealId = xi.seals.sealItems[itemId][1]
            local sealCount = sealData[2]
            player:addSeals(sealCount, sealId)
        end

        player:confirmTrade()

        return true
    end

    return false
end
