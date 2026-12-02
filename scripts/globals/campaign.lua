-----------------------------------
-- Campaign Global
-- The Allied Sigil functions (xi.campaign.getMedalRank, sigilOnTrigger, sigilOnEventUpdate, sigilOnEventFinish)
-- and the note reward tables run in C#: src/XI.QuestContent/Campaign/AlliedSigil.cs
-----------------------------------
xi = xi or {}
xi.campaign = {}

xi.campaign.control =
{
    SANDORIA = 2,
    BASTOK   = 4,
    WINDURST = 6,
    BEASTMEN = 8,
}

xi.campaign.union =
{
    ADDER  = 1,
    BISON  = 2,
    COYOTE = 3,
    DHOLE  = 4,
    ELAND  = 5,
}

xi.campaign.army =
{
    SANDORIA = 0,
    BASTOK   = 1,
    WINDURST = 2,
    ORCISH   = 3,
    QUADAV   = 4,
    YAGUDO   = 5,
    KINDRED  = 6,
}
