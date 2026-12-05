-----------------------------------
-- Functions for Map Vendor NPCs
-----------------------------------
xi = xi or {}
xi.maps = xi.maps or {}

-- TODO: When WotG Map Vendors are implemented, use this table to
-- store additional data regarding map discounts in past areas.
local mapVendors =
{
    ['Ashu_Bolkhomo']   = 1006,
    ['Elesca']          = 567,
    ['Karine']          = 210,
    ['Lombaria']        = 500,
    ['Ludwig']          = 500,
    ['Mhoji_Roccoruh']  = 10000,
    ['Pehki_Machumaht'] = 10000,
    ['Promurouve']      = 10000,
    ['Rex']             = 115,
    ['Riyadahf']        = 563,
    ['Rusese']          = 10000,
    ['Violitte']        = 595,
}

-- Costs: retail's after its April 2026 update (capture retailtap-20261205-094434, Pehki Machumaht, 10:11-10:15: maps 3 to 71
-- bought one at a time, 66,150 gil in all; the LSB table charged 256,400). Maps 0 to 2 were owned before that capture: they
-- keep the old 200, as map 8 (200) and map 10 (600) did in it.
local mapInfo =
{
--   ID      Key Item                                  Cost
    [ 0] = { xi.keyItem.MAP_OF_THE_SAN_DORIA_AREA,           200 },
    [ 1] = { xi.keyItem.MAP_OF_THE_BASTOK_AREA,              200 },
    [ 2] = { xi.keyItem.MAP_OF_THE_WINDURST_AREA,            200 },
    [ 3] = { xi.keyItem.MAP_OF_THE_JEUNO_AREA,               500 },
    [ 4] = { xi.keyItem.MAP_OF_ORDELLES_CAVES,               500 },
    [ 5] = { xi.keyItem.MAP_OF_GHELSBA,                      500 },
    [ 6] = { xi.keyItem.MAP_OF_DAVOI,                        600 },
    [ 7] = { xi.keyItem.MAP_OF_CARPENTERS_LANDING,           600 },
    [ 8] = { xi.keyItem.MAP_OF_THE_ZERUHN_MINES,             200 },
    [ 9] = { xi.keyItem.MAP_OF_THE_PALBOROUGH_MINES,         500 },
    [10] = { xi.keyItem.MAP_OF_BEADEAUX,                     600 },
    [11] = { xi.keyItem.MAP_OF_GIDDEUS,                      500 },
    [12] = { xi.keyItem.MAP_OF_CASTLE_OZTROJA,               600 },
    [13] = { xi.keyItem.MAP_OF_THE_MAZE_OF_SHAKHRAMI,        500 },
    [14] = { xi.keyItem.MAP_OF_THE_LITELOR_REGION,           650 },
    [15] = { xi.keyItem.MAP_OF_BIBIKI_BAY,                   700 },
    [16] = { xi.keyItem.MAP_OF_QUFIM_ISLAND,                 600 },
    [17] = { xi.keyItem.MAP_OF_THE_ELDIEME_NECROPOLIS,       650 },
    [18] = { xi.keyItem.MAP_OF_THE_GARLAIGE_CITADEL,         650 },
    [19] = { xi.keyItem.MAP_OF_THE_ELSHIMO_REGIONS,          700 },
    [20] = { xi.keyItem.MAP_OF_THE_NORTHLANDS_AREA,          650 },
    [21] = { xi.keyItem.MAP_OF_KING_RANPERRES_TOMB,          500 },
    [22] = { xi.keyItem.MAP_OF_THE_DANGRUF_WADI,             500 },
    [23] = { xi.keyItem.MAP_OF_THE_HORUTOTO_RUINS,           500 },
    [24] = { xi.keyItem.MAP_OF_BOSTAUNIEUX_OUBLIETTE,        650 },
    [25] = { xi.keyItem.MAP_OF_THE_TORAIMARAI_CANAL,         650 },
    [26] = { xi.keyItem.MAP_OF_THE_GUSGEN_MINES,             500 },
    [27] = { xi.keyItem.MAP_OF_THE_CRAWLERS_NEST,            600 },
    [28] = { xi.keyItem.MAP_OF_THE_RANGUEMONT_PASS,          650 },
    [29] = { xi.keyItem.MAP_OF_DELKFUTTS_TOWER,              650 },
    [30] = { xi.keyItem.MAP_OF_FEIYIN,                       700 },
    [31] = { xi.keyItem.MAP_OF_CASTLE_ZVAHL,                 700 },
    [32] = { xi.keyItem.MAP_OF_THE_KUZOTZ_REGION,            700 },
    [33] = { xi.keyItem.MAP_OF_THE_RUAUN_GARDENS,            750 },
    [34] = { xi.keyItem.MAP_OF_NORG,                         700 },
    [35] = { xi.keyItem.MAP_OF_TEMPLE_OF_UGGALEPIH,          700 },
    [36] = { xi.keyItem.MAP_OF_THE_DEN_OF_RANCOR,            700 },
    [37] = { xi.keyItem.MAP_OF_THE_KORROLOKA_TUNNEL,         700 },
    [38] = { xi.keyItem.MAP_OF_THE_KUFTAL_TUNNEL,            700 },
    [39] = { xi.keyItem.MAP_OF_THE_BOYAHDA_TREE,             700 },
    [40] = { xi.keyItem.MAP_OF_VELUGANNON_PALACE,            750 },
    [41] = { xi.keyItem.MAP_OF_IFRITS_CAULDRON,              700 },
    [42] = { xi.keyItem.MAP_OF_THE_QUICKSAND_CAVES,          700 },
    [43] = { xi.keyItem.MAP_OF_SEA_SERPENT_GROTTO,           700 },
    [44] = { xi.keyItem.MAP_OF_THE_VOLLBOW_REGION,           700 },
    [45] = { xi.keyItem.MAP_OF_LABYRINTH_OF_ONZOZO,          700 },
    [46] = { xi.keyItem.MAP_OF_THE_ULEGUERAND_RANGE,         700 },
    [47] = { xi.keyItem.MAP_OF_THE_ATTOHWA_CHASM,            700 },
    [48] = { xi.keyItem.MAP_OF_PSOXJA,                       700 },
    [49] = { xi.keyItem.MAP_OF_OLDTON_MOVALPOLOS,            700 },
    [50] = { xi.keyItem.MAP_OF_NEWTON_MOVALPOLOS,            700 },
    [51] = { xi.keyItem.MAP_OF_TAVNAZIA,                     600 },
    [52] = { xi.keyItem.MAP_OF_THE_AQUEDUCTS,                700 },
    [53] = { xi.keyItem.MAP_OF_THE_SACRARIUM,                700 },
    [54] = { xi.keyItem.MAP_OF_CAPE_RIVERNE,                 700 },
    [55] = { xi.keyItem.MAP_OF_ALTAIEU,                      750 },
    [56] = { xi.keyItem.MAP_OF_HUXZOI,                       750 },
    [57] = { xi.keyItem.MAP_OF_RUHMET,                       750 },
    [58] = { xi.keyItem.MAP_OF_AL_ZAHBI,                     500 },
    [59] = { xi.keyItem.MAP_OF_NASHMAU,                      800 },
    [60] = { xi.keyItem.MAP_OF_WAJAOM_WOODLANDS,             800 },
    [61] = { xi.keyItem.MAP_OF_CAEDARVA_MIRE,                800 },
    [62] = { xi.keyItem.MAP_OF_MOUNT_ZHAYOLM,                800 },
    [63] = { xi.keyItem.MAP_OF_AYDEEWA_SUBTERRANE,           800 },
    [64] = { xi.keyItem.MAP_OF_MAMOOK,                       800 },
    [65] = { xi.keyItem.MAP_OF_HALVUNG,                      800 },
    [66] = { xi.keyItem.MAP_OF_ARRAPAGO_REEF,                800 },
    [67] = { xi.keyItem.MAP_OF_ALZADAAL_RUINS,               800 },
    [68] = { xi.keyItem.MAP_OF_BHAFLAU_THICKETS,             800 },
    [69] = { xi.keyItem.MAP_OF_VUNKERL_INLET,               7500 },
    [70] = { xi.keyItem.MAP_OF_GRAUBERG,                    7500 },
    [71] = { xi.keyItem.MAP_OF_FORT_KARUGO_NARUGO,          7500 },
}

local function getMapEventParams(player)
    local paramTable = { 0, 0, 0 }

    for mapId = 0, #mapInfo do
        if player:hasKeyItem(mapInfo[mapId][1]) then
            local paramPos = math.floor(mapId / 32) + 1

            paramTable[paramPos] = bit.bor(paramTable[paramPos], bit.lshift(1, mapId))
        end
    end

    return paramTable
end

xi.maps.onTrigger = function(player, npc)
    local eventParams = getMapEventParams(player)

    player:startEvent(mapVendors[npc:getName()], eventParams[1], eventParams[2], eventParams[3])
end

xi.maps.onEventUpdate = function(player, csid, option, npc)
    local mapId = bit.rshift(option, 16)

    if csid ~= mapVendors[npc:getName()] then
        return
    end

    if
        mapId >= 0 and
        mapId <= #mapInfo and
        bit.band(option, 0xF) == 1
    then
        local mapCost = mapInfo[mapId][2]

        if mapCost <= player:getGil() then
            player:delGil(mapCost)
            npcUtil.giveKeyItem(player, mapInfo[mapId][1])
        else
            player:messageSpecial(zones[player:getZoneID()].text.NOT_HAVE_ENOUGH_GIL)
        end
    end

    player:updateEvent(unpack(getMapEventParams(player)))
end
