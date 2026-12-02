-----------------------------------
-- Battlefield Functions
-----------------------------------
require('scripts/globals/pathfind')
-----------------------------------
xi = xi or {}

local maxAreas =
{
    {
        Max   = 8,
        Zones =
        {
            xi.zone.TEMENOS,
        },
    },

    {
        Max   = 6,
        Zones =
        {
            xi.zone.APOLLYON,
        },
    },

    {
        Max   = 1,
        Zones =
        {
            xi.zone.DYNAMIS_VALKURM,
            xi.zone.DYNAMIS_BUBURIMU,
            xi.zone.DYNAMIS_QUFIM,
            xi.zone.DYNAMIS_TAVNAZIA,
            xi.zone.DYNAMIS_BEAUCEDINE,
            xi.zone.DYNAMIS_XARCABARD,
            xi.zone.DYNAMIS_SAN_DORIA,
            xi.zone.DYNAMIS_BASTOK,
            xi.zone.DYNAMIS_WINDURST,
            xi.zone.DYNAMIS_JEUNO,
            xi.zone.RIVERNE_SITE_B01,
            xi.zone.GHELSBA_OUTPOST,
            xi.zone.THE_GARDEN_OF_RUHMET
        },
    },
}

xi.loot = xi.loot or {}

xi.loot.weight =
{
    EXTREMELY_LOW  = 2,
    VERY_LOW       = 10,
    LOW            = 30,
    NORMAL         = 50,
    HIGH           = 70,
    VERY_HIGH      = 100,
    EXTREMELY_HIGH = 140,
}

xi.battlefield = xi.battlefield or {}
xi.battlefield.contents = xi.battlefield.contents or {}
xi.battlefield.contentsByZone = xi.battlefield.contentsByZone or {}

-- Battlefields the zone can hold at once, which is also how many arenas its entry event asks for
function xi.battlefield.getMaxAreas(zoneId)
    for _, battlefield in pairs(maxAreas) do
        for _, zoneid in pairs(battlefield.Zones) do
            if zoneId == zoneid then
                return battlefield.Max
            end
        end
    end

    return 3
end

function onBattlefieldHandlerInitialize(zone)
    return xi.battlefield.getMaxAreas(zone:getID())
end

xi.battlefield.status =
{
    OPEN     = 0,
    LOCKED   = 1,
    WON      = 2,
    LOST     = 3,
}

xi.battlefield.returnCode =
{
    WAIT              = 1,
    CUTSCENE          = 2,
    INCREMENT_REQUEST = 3,
    LOCKED            = 4,
    REQS_NOT_MET      = 5,
    BATTLEFIELD_FULL  = 6,
}

xi.battlefield.leaveCode =
{
    EXIT   = 1,
    WON    = 2,
    WARPDC = 3,
    LOST   = 4
}

xi.battlefield.id =
{
    RANK_2_MISSION_1                           = 0,   -- Converted
    TAILS_OF_WOE                               = 1,   -- Converted
    DISMEMBERMENT_BRIGADE                      = 2,   -- Converted
    THE_SECRET_WEAPON                          = 3,   -- Converted
    HOSTILE_HERBIVORES                         = 4,   -- Converted
    SHATTERING_STARS_WAR                       = 5,   -- Converted
    SHATTERING_STARS_BLM                       = 6,   -- Converted
    SHATTERING_STARS_RNG                       = 7,   -- Converted
    CARAPACE_COMBATANTS                        = 8,   -- Converted
    SHOOTING_FISH                              = 9,   -- Experimental
    DROPPING_LIKE_FLIES                        = 10,  -- Converted
    HORNS_OF_WAR                               = 11,  -- Experimental
    UNDER_OBSERVATION                          = 12,  -- Converted
    EYE_OF_THE_TIGER                           = 13,  -- Converted
    SHOTS_IN_THE_DARK                          = 14,  -- Experimental
    DOUBLE_DRAGONIAN                           = 15,  -- Converted
    TODAYS_HOROSCOPE                           = 16,  -- Experimental
    CONTAMINATED_COLOSSEUM                     = 17,  -- Converted
    KINDERGARTEN_CAP                           = 18,
    LAST_ORC_SHUNNED_HERO                      = 19,
    BEYOND_INFINITY_HORLAIS_PEAK               = 20,  -- Converted
    AMAN_TROVE_MARS_HORLAIS_PEAK               = 24,  -- Incomplete
    AMAN_TROVE_VENUS_HORLAIS_PEAK              = 25,  -- Incomplete
    SAVE_THE_CHILDREN                          = 32,  -- Converted
    HOLY_CREST                                 = 33,  -- Converted
    WINGS_OF_FURY                              = 34,  -- Converted
    PETRIFYING_PAIR                            = 35,  -- Converted
    TOADAL_RECALL                              = 36,  -- Converted
    MIRROR_MIRROR                              = 37,
    RANK_2_MISSION_2                           = 64,  -- Converted
    WORMS_TURN                                 = 65,  -- Converted
    GRIMSHELL_SHOCKTROOPERS                    = 66,  -- Converted
    ON_MY_WAY                                  = 67,  -- Converted
    THIEF_IN_NORG                              = 68,  -- Converted
    THREE_TWO_ONE                              = 69,  -- Converted
    SHATTERING_STARS_RDM                       = 70,  -- Converted
    SHATTERING_STARS_THF                       = 71,  -- Converted
    SHATTERING_STARS_BST                       = 72,  -- Converted
    BIRDS_OF_A_FEATHER                         = 73,  -- Converted
    CRUSTACEAN_CONUNDRUM                       = 74,  -- Experimental
    GROVE_GUARDIANS                            = 75,  -- Converted
    HILLS_ARE_ALIVE                            = 76,  -- Experimental
    ROYAL_JELLY                                = 77,  -- Converted
    FINAL_BOUT                                 = 78,  -- Experimental
    UP_IN_ARMS                                 = 79,  -- Converted
    COPYCAT                                    = 80,
    OPERATION_DESERT_SWARM                     = 81,  -- Experimental
    PREHISTORIC_PIGEONS                        = 82,  -- Experimental
    PALBOROUGH_PROJECT                         = 83,
    SHELL_SHOCKED                              = 84,
    BEYOND_INFINITY_WAUGHROON_SHRINE           = 85,  -- Converted
    RANK_2_MISSION                             = 96,  -- Converted
    STEAMED_SPROUTS                            = 97,  -- Converted
    DIVINE_PUNISHERS                           = 98,  -- Converted
    SAINTLY_INVITATION                         = 99,  -- Converted
    TREASURE_AND_TRIBULATIONS                  = 100, -- Converted
    SHATTERING_STARS_MNK                       = 101, -- Converted
    SHATTERING_STARS_WHM                       = 102, -- Converted
    SHATTERING_STARS_SMN                       = 103, -- Converted
    CREEPING_DOOM                              = 104, -- Converted
    CHARMING_TRIO                              = 105, -- Converted
    HAREM_SCAREM                               = 106, -- Converted
    EARLY_BIRD_CATCHES_THE_WYRM                = 107, -- Experimental
    ROYAL_SUCCESSION                           = 108, -- Converted
    RAPID_RAPTORS                              = 109, -- Converted
    WILD_WILD_WHISKERS                         = 110, -- Converted
    SEASONS_GREETINGS                          = 111, -- Experimental
    ROYALE_RAMBLE                              = 112,
    MOA_CONSTRICTORS                           = 113,
    V_FORMATION                                = 114,
    AVIAN_APOSTATES                            = 115,
    BEYOND_INFINITY_BALGAS_DAIS                = 116, -- Converted
    TEMPLE_OF_UGGALEPIH                        = 128, -- Converted
    JUNGLE_BOOGYMEN                            = 129, -- Converted
    AMPHIBIAN_ASSAULT                          = 130, -- Converted
    PROJECT_SHANTOTTOFICATION                  = 131,
    WHOM_WILT_THOU_CALL                        = 132,
    SHADOW_LORD_BATTLE                         = 160,
    WHERE_TWO_PATHS_CONVERGE                   = 161,
    KINDRED_SPIRITS                            = 162, -- Experimental
    SURVIVAL_OF_THE_WISEST                     = 163,
    SMASH_A_MALEVOLENT_MENACE                  = 164, -- Experimental
    THROUGH_THE_QUICKSAND_CAVES                = 192, -- Converted
    LEGION_XI_COMITATENSIS                     = 193, -- Converted
    SHATTERING_STARS_SAM                       = 194, -- Converted
    SHATTERING_STARS_NIN                       = 195, -- Converted
    SHATTERING_STARS_DRG                       = 196, -- Converted
    CACTUAR_SUAVE                              = 197,
    EYE_OF_THE_STORM                           = 198, -- Converted
    SCARLET_KING                               = 199,
    CAT_BURGLAR_BARES_FANGS                    = 200, -- Experimental
    DRAGON_SCALES                              = 201,
    MOONLIT_PATH                               = 224, -- Converted
    MOON_READING                               = 225, -- Converted
    WAKING_THE_BEAST_FULLMOON                  = 226,
    BATTARU_ROYALE                             = 227,
    RETURN_TO_DELKFUTTS_TOWER                  = 256,
    INDOMITABLE_TRIUMVIRATE_VS3                = 257,
    DAUNTLESS_DUO_VS2                          = 258,
    SOLITARY_DEMOLISHER_VS1                    = 259,
    HEROINES_COMBAT                            = 260,
    MERCENARY_CAMP                             = 261,
    ODE_OF_LIFE_BESTOWING                      = 262,
    ARK_ANGELS_1                               = 288, -- Converted
    ARK_ANGELS_2                               = 289, -- Converted
    ARK_ANGELS_3                               = 290, -- Converted
    ARK_ANGELS_4                               = 291, -- Converted
    ARK_ANGELS_5                               = 292, -- Converted
    DIVINE_MIGHT                               = 293, -- Converted
    CELESTIAL_NEXUS                            = 320, -- Converted
    FIAT_LUX                                   = 352,
    DARKNESS_DESCENDS                          = 353,
    BONDS_OF_MYTHRIL                           = 354,
    MAIDEN_OF_THE_DUSK                         = 385,
    TRIAL_BY_WIND                              = 416, -- Converted
    CARBUNCLE_DEBACLE_CLOISTER_OF_GALES        = 417, -- Converted
    TRIAL_SIZE_TRIAL_BY_WIND                   = 418, -- Converted
    WAKING_THE_BEAST_CLOISTER_OF_GALES         = 419,
    SUGAR_COATED_DIRECTIVE_CLOISTER_OF_GALES   = 420, -- Converted
    TRIAL_BY_LIGHTNING                         = 448, -- Converted
    CARBUNCLE_DEBACLE_CLOISTER_OF_STORMS       = 449, -- Converted
    TRIAL_SIZE_TRIAL_BY_LIGHTNING              = 450, -- Converted
    WAKING_THE_BEAST_CLOISTER_OF_STORMS        = 451,
    SUGAR_COATED_DIRECTIVE_CLOISTER_OF_STORMS  = 452, -- Converted
    TRIAL_BY_ICE                               = 480, -- Converted
    CLASS_REUNION                              = 481, -- Converted
    TRIAL_SIZE_TRIAL_BY_ICE                    = 482, -- Converted
    WAKING_THE_BEAST_CLOISTER_OF_FROST         = 483,
    SUGAR_COATED_DIRECTIVE_CLOISTER_OF_FROST   = 484, -- Converted
    RANK_5_MISSION                             = 512, -- Converted
    COME_INTO_MY_PARLOR                        = 513,
    E_VASE_IVE_ACTION                          = 514,
    INFERNAL_SWARM                             = 515,
    HEIR_TO_THE_LIGHT                          = 516, -- Converted
    SHATTERING_STARS_PLD                       = 517, -- Converted
    SHATTERING_STARS_DRK                       = 518, -- Converted
    SHATTERING_STARS_BRD                       = 519, -- Converted
    DEMOLITION_SQUAD                           = 520, -- Converted
    DIE_BY_THE_SWORD                           = 521, -- Converted
    LET_SLEEPING_DOGS_DIE                      = 522, -- Converted
    BROTHERS_D_AURPHE                          = 523, -- Converted
    UNDYING_PROMISE                            = 524, -- Converted
    FACTORY_REJECTS                            = 525, -- Converted
    IDOL_THOUGHTS                              = 526, -- Converted
    AWFUL_AUTOPSY                              = 527, -- Converted
    CELERY                                     = 528, -- Experimental
    MIRROR_IMAGES                              = 529,
    FURIOUS_FINALE                             = 530,
    CLASH_OF_THE_COMRADES                      = 531,
    THOSE_WHO_LURK_IN_SHADOWS                  = 532, -- Experimental
    BEYOND_INFINITY                            = 533, -- Converted
    TRIAL_BY_FIRE                              = 544, -- Converted
    TRIAL_SIZE_TRIAL_BY_FIRE                   = 545, -- Converted
    WAKING_THE_BEAST_CLOISTER_OF_FLAMES        = 546,
    SUGAR_COATED_DIRECTIVE_CLOISTER_OF_FLAMES  = 547, -- Converted
    TRIAL_BY_EARTH                             = 576, -- Converted
    PUPPET_MASTER                              = 577, -- Converted
    TRIAL_SIZE_TRIAL_BY_EARTH                  = 578, -- Converted
    WAKING_THE_BEAST_CLOISTER_OF_TREMORS       = 579,
    SUGAR_COATED_DIRECTIVE_CLOISTER_OF_TREMORS = 580, -- Converted
    TRIAL_BY_WATER                             = 608, -- Converted
    TRIAL_SIZE_TRIAL_BY_WATER                  = 609, -- Converted
    WAKING_THE_BEAST_CLOISTER_OF_TIDES         = 610,
    SUGAR_COATED_DIRECTIVE_CLOISTER_OF_TIDES   = 611, -- Converted
    FLAMES_FOR_THE_DEAD                        = 640, -- Converted
    FOLLOW_THE_WHITE_RABBIT                    = 641,
    WHEN_HELL_FREEZES_OVER                     = 642,
    BROTHERS                                   = 643, -- Converted
    HOLY_COW                                   = 644, -- Converted
    HEAD_WIND                                  = 672, -- Converted
    LIKE_THE_WIND                              = 673, -- Experimental
    SHEEP_IN_ANTLIONS_CLOTHING                 = 674, -- Converted
    SHELL_WE_DANCE                             = 675, -- Experimental
    TOTENTANZ                                  = 676,
    TANGO_WITH_A_TRACKER                       = 677,
    REQUIEM_OF_SIN                             = 678,
    ANTAGONISTIC_AMBUSCADE                     = 679,
    DARKNESS_NAMED                             = 704, -- Converted
    TEST_YOUR_MITE                             = 705,
    WAKING_DREAMS                              = 706, -- Converted
    CENTURY_OF_HARDSHIP                        = 736, -- Converted
    RETURN_TO_THE_DEPTHS                       = 737,
    BIONIC_BUG                                 = 738,
    PULLING_THE_STRINGS                        = 739,
    AUTOMATON_ASSAULT                          = 740,
    MOBLINE_COMEDY                             = 741,
    ANCIENT_FLAMES_BECKON_SPIRE_OF_HOLLA       = 768, -- Converted
    SIMULANT                                   = 769, -- Experimental
    EMPTY_HOPES                                = 770,
    ANCIENT_FLAMES_BECKON_SPIRE_OF_DEM         = 800, -- Converted
    YOU_ARE_WHAT_YOU_EAT                       = 801, -- Experimental
    EMPTY_DREAMS                               = 802,
    ANCIENT_FLAMES_BECKON_SPIRE_OF_MEA         = 832, -- Converted
    PLAYING_HOST                               = 833, -- Experimental
    EMPTY_DESIRES                              = 834,
    DESIRES_OF_EMPTINESS                       = 864, -- Converted
    PULLING_THE_PLUG                           = 865,
    EMPTY_ASPIRATIONS                          = 866,
    STORMS_OF_FATE                             = 896, -- Converted
    WYRMKING_DESCENDS                          = 897,
    OURYU_COMETH                               = 928,
    ANCIENT_VOWS                               = 960, -- Converted
    SAVAGE                                     = 961,
    FIRE_IN_THE_SKY                            = 962, -- Experimental
    BAD_SEED                                   = 963,
    BUGARD_IN_THE_CLOUDS                       = 964,
    BELOVED_OF_THE_ATLANTES                    = 965,
    UNINVITED_GUESTS                           = 966,  -- Experimental
    NEST_OF_NIGHTMARES                         = 967,
    ONE_TO_BE_FEARED                           = 992,  -- Converted
    WARRIORS_PATH                              = 993,  -- Converted
    WHEN_ANGELS_FALL                           = 1024, -- Converted
    DAWN                                       = 1056, -- Converted
    APOCALYPSE_NIGH                            = 1057, -- Converted
    CALL_TO_ARMS                               = 1088,
    COMPLIMENTS_TO_THE_CHEF                    = 1089,
    PUPPETMASTER_BLUES                         = 1090,
    BREAKING_THE_BONDS_OF_FATE                 = 1091,
    LEGACY_OF_THE_LOST                         = 1092, -- Converted
    TOUGH_NUT_TO_CRACK                         = 1120,
    HAPPY_CASTER                               = 1121,
    OMENS                                      = 1122, -- Converted
    ACHIEVING_TRUE_POWER                       = 1123,
    SHIELD_OF_DIPLOMACY                        = 1124, -- Converted
    MAKING_A_MOCKERY                           = 1152,
    SHADOWS_OF_THE_MIND                        = 1153,
    BEAST_WITHIN                               = 1154,
    MOMENT_OF_TRUTH                            = 1155,
    PUPPET_IN_PERIL                            = 1156, -- Converted
    RIDER_COMETH                               = 1184,
    NW_APOLLYON                                = 1290, -- Converted
    SW_APOLLYON                                = 1291, -- Converted
    NE_APOLLYON                                = 1292, -- Converted
    SE_APOLLYON                                = 1293, -- Converted
    CS_APOLLYON                                = 1294, -- Converted
    CS_APOLLYON_II                             = 1295, -- Converted
    CENTRAL_APOLLYON                           = 1296, -- Converted
    CENTRAL_APOLLYON_II                        = 1297, -- Converted
    TEMENOS_WESTERN_TOWER                      = 1298, -- Converted
    TEMENOS_NORTHERN_TOWER                     = 1299, -- Converted
    TEMENOS_EASTERN_TOWER                      = 1300, -- Converted
    CENTRAL_TEMENOS_BASEMENT                   = 1301, -- Converted
    CENTRAL_TEMENOS_BASEMENT_II                = 1302, -- Converted
    CENTRAL_TEMENOS_1ST_FLOOR                  = 1303, -- Converted
    CENTRAL_TEMENOS_2ND_FLOOR                  = 1304, -- Converted
    CENTRAL_TEMENOS_3RD_FLOOR                  = 1305, -- Converted
    CENTRAL_TEMENOS_4TH_FLOOR                  = 1306, -- Converted
    CENTRAL_TEMENOS_4TH_FLOOR_II               = 1307, -- Converted
    PURPLE_THE_NEW_BLACK                       = 2721, -- Converted
}

xi.battlefield.itemUses =
{
    [xi.item.WARRIORS_TESTIMONY]      = 3,
    [xi.item.MONKS_TESTIMONY]         = 3,
    [xi.item.WHITE_MAGES_TESTIMONY]   = 3,
    [xi.item.BLACK_MAGES_TESTIMONY]   = 3,
    [xi.item.RED_MAGES_TESTIMONY]     = 3,
    [xi.item.THIEFS_TESTIMONY]        = 3,
    [xi.item.PALADINS_TESTIMONY]      = 3,
    [xi.item.DARK_KNIGHTS_TESTIMONY]  = 3,
    [xi.item.BEASTMASTERS_TESTIMONY]  = 3,
    [xi.item.BARDS_TESTIMONY]         = 3,
    [xi.item.RANGERS_TESTIMONY]       = 3,
    [xi.item.SAMURAIS_TESTIMONY]      = 3,
    [xi.item.NINJAS_TESTIMONY]        = 3,
    [xi.item.DRAGOONS_TESTIMONY]      = 3,
    [xi.item.SUMMONERS_TESTIMONY]     = 3,
    [xi.item.BLUE_MAGES_TESTIMONY]    = 3,
    [xi.item.CORSAIRS_TESTIMONY]      = 3,
    [xi.item.PUPPETMASTERS_TESTIMONY] = 3,
}

Battlefield         = setmetatable({}, { __index = Container })
Battlefield.__index = Battlefield

---@diagnostic disable-next-line: duplicate-set-field
Battlefield.__eq    = function(m1, m2)
    return m1.id == m2.id
end

-- The Lua battlefield class is gone (quest rework C3 Finale F2): every battlefield is a C# BattlefieldScript
-- (src/XI.QuestContent/Battlefields), whose content is a Container proxy with C# hooks. Battlefield stays a bare
-- Container class, for the C# action builders (its event, progressEvent and progressOptionalCutscene are Container's)
-- and the base below. Its methods, BattlefieldMission and BattlefieldQuest went; their copy frozen at 5cf943ec, for
-- the test-only Lua battlefields of the Lua-beside-C# checks, is tests/XI.Verify.QuestScripts.Live/Fixtures/
-- LuaBattlefieldClass.lua. A C# comment's battlefield.lua:<line> past 388 is that file's line before F2.
-- A Lua battlefield written as Battlefield:new(...) fails here, the message naming its own line; and, as any container
-- file that fails to load, it stops every container of the world from loading (interaction_global.lua's
-- loadContainers indexes the nil that utils.prequire returns for it), as upstream and the C++ do
function Battlefield.new()
    error('Lua battlefields are gone; write a C# BattlefieldScript', 2)
end

-- an old Lua battlefield of the two subclasses (BattlefieldMission:new, BattlefieldQuest:new) fails the same way; set
-- through _G so that no line starts with `BattlefieldQuest =` or `BattlefieldMission =` (the golden harness's class
-- check, Program.cs MissingBattlefieldClass), and with no __index that raises (the module loader walks these tables)
_G.BattlefieldMission = { new = Battlefield.new }
_G.BattlefieldQuest   = { new = Battlefield.new }

-- the base a module's override of onBattlefieldEnter gets as its super (modules/era/lua/globals/
-- testimony_single_use.lua): the C# framework's seam (CSharpQuests.moduleOverride) runs the C# hook in its place for
-- a C# content, so this body never runs there
---@diagnostic disable-next-line: duplicate-set-field
function Battlefield:onBattlefieldEnter(player, battlefield)
end

function xi.battlefield.getBattlefieldOptions(player, npc, trade)
    local result   = 0
    local contents = xi.battlefield.contentsByZone[player:getZoneID()]

    if contents == nil then
        return result
    end

    -- TODO: if the battlefield is at capacity, the 32000 event should not start, but instead
    -- a separate message is displayed on retail

    for _, content in ipairs(contents) do
        if
            content:checkRequirements(player, npc, true, trade) and
            not player:battlefieldAtCapacity(content.battlefieldId) and
            (xi.settings.map.BCNM_ENABLE_EXPERIMENTAL or not content.experimental)
        then
            result = utils.mask.setBit(result, content.index, true)
        end
    end

    return result
end

function xi.battlefield.rejectLevelSyncedParty(player, npc)
    for _, member in pairs(player:getAlliance()) do
        if member:hasStatusEffect(xi.effect.LEVEL_SYNC) then
            local zoneId = player:getZoneID()
            local ID     = zones[zoneId]

            -- Your party is unable to participate because certain members' levels are restricted
            player:messageText(npc, ID.text.MEMBERS_LEVELS_ARE_RESTRICTED, false)

            return true
        end
    end

    return false
end

-- returns false if out of time
function xi.battlefield.SendTimePrompts(battlefield, players)
    local remainingTime  = battlefield:getRemainingTime()
    local lastTimeUpdate = battlefield:getLastTimeUpdate()
    local timeLimit      = battlefield:getTimeLimit()
    local message        = 0

    players = players or battlefield:getPlayers()

    if remainingTime < 600 and lastTimeUpdate > 600 and timeLimit > 600 then
        message = 600
    elseif remainingTime < 300 and lastTimeUpdate > 300 and timeLimit > 300 then
        message = 300
    elseif remainingTime < 60 and lastTimeUpdate > 60 and timeLimit > 60 then
        message = 60
    elseif remainingTime < 30 and lastTimeUpdate > 30 and timeLimit > 30 then
        message = 30
    elseif remainingTime < 10 and lastTimeUpdate > 10 and timeLimit > 10 then
        message = 10
    end

    if message ~= 0 then
        for i, player in pairs(players) do
            player:messageBasic(xi.msg.basic.TIME_LEFT, message)
        end

        battlefield:setLastTimeUpdate(message)
    end

    return remainingTime > 0
end
