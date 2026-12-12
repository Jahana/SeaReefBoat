// The Allied Sigil NPCs of scripts/globals/campaign.lua on C# (quest rework C5 K1): the note reward tables
// (noteRewardItems), sigilNpcInfo, getSigilTimeStamp, getSigilRank, getSigilMenuOptions and the Lua globals
// xi.campaign.getMedalRank, sigilOnTrigger, sigilOnEventUpdate and sigilOnEventFinish, line by line. Their callers
// (Millard_IM, Miliart_TK, Mindala-Andola_CC; Fiaudie for the medal rank) do not change; the enums xi.campaign.control,
// union and army stay in campaign.lua (ruling D5). The Lua helpers it reads (npcUtil.giveItem,
// xi.extravaganza.campaignActive, VanadielTime, GetItemByID, GetItemLevelRequirementsByID) are called as the Lua calls
// them, through the context.
//
// Kept as the Lua has it:
//   - sigilOnEventUpdate answers only csid 13 (Bastok's and Windurst's menu). San d'Oria's menu is 110, so Miliart T.K.
//     never sends the update's canEquip: the client gets no answer to an item's look-up there.
//   - getMedalRank counts the medals from the Bronze Ribbon of Service up and stops at the first one missing, while
//     getSigilRank takes the highest one held: a char with only a later medal has rank 0 (the no-medal event) and a
//     sigil rank above 0.
//   - The sigil's bonus options are the selection's bits 1 to 4 (option bits 12 to 15): bit 0 (option bit 11) costs
//     nothing and is passed on in the power as it is.
//   - An item another nation's char buys costs 1.5 times its price (every adjusted price is a multiple of 1000, so the
//     price stays a whole number); a char with no allegiance (0) is another nation's.
//   - Too few notes ends the finish with nothing said; a full inventory is npcUtil.giveItem's message only, the notes
//     kept.
//   - An option whose page or item is past the table indexes nil and raises, as the Lua's itemInfo[1] does.
//   - getMedalRank inside sigilOnTrigger and sigilOnEventFinish is called directly, not through the Lua global (no
//     script overrides it); the call still reports its label.
using System;
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Campaign
{
    public sealed class AlliedSigil : LuaGlobalPort
    {
        public const string Key = "campaign";
        public const string File = "scripts/globals/campaign.lua";

        // xi.effect.SIGIL, xi.effectFlag.INFLUENCE, utils.EVENT_CANCELLED_OPTION
        public const int EffectSigil = 268;
        public const int EffectFlagInfluence = 0x01000000;
        public const int EventCancelledOption = 1 << 30;
        public const string AlliedNotes = "allied_notes";

        // ---- quest rework C5 CO4 (the Allied Campaign the player sees: Arbiter, Allied Tags, medal evaluation) --------

        // xi.effect.ALLIED_TAGS (267), the status a Campaign Arbiter grants; the 0x036 messageSpecial 7110 "You are now
        // participating in the Allied Campaign." the grant sends [R: C5-capture-20261123 F6, L25875/L25916]
        public const int EffectAlliedTags = 267;
        public const int ArbiterTagsMessage = 7110;
        public const int RhapsodyInMauve = KeyItem.RhapsodyInMauve;  // 2889: shortens the evaluation cadence to 1 h [W]

        // the Campaign Arbiter cs 457 menu options [R F6]: 3 = New Allied Tags (grants 267); 111 = union registration (a
        // carry, CO4-design section 8); 0x40000000 = cancel. The Evaluation Official's events (Alfred cs 315 menu / 314
        // result [R F3]) both confirm on option 1
        public const int ArbiterOptionTags = 3;
        public const int ArbiterOptionUnion = 111;
        public const int EvalOptionEvaluate = 1;
        public const int EvalOptionConfirm = 1;

        // the quest-owned char vars (CharVar / SetCharVar: no new facet surface) that carry the medal state across
        // visits (CO4-design section 2). Epochs are Earth seconds (the facet's SystemTime), points the cumulative
        // progress toward the next medal rank the battle award increments
        public const string PointsVar = "[campaign]points";
        public const string SealEpochVar = "[campaign]sealEpoch";
        public const string EvalEpochVar = "[campaign]evalEpoch";

        // the CO4 arm labels (beside the sigil's above)
        public const string TriggerArbiter = "trigger:arbiter", FinishArbiterTags = "finish:arbiter:tags",
            FinishArbiterUnion = "finish:arbiter:union", FinishArbiterOther = "finish:arbiter:other",
            TriggerEval = "trigger:eval", FinishEvalPreview = "finish:eval:preview",
            FinishEvalMenuOther = "finish:eval:menu_other", FinishEvalResultOther = "finish:eval:result_other",
            FinishEvalTooSoon = "finish:eval:too_soon", FinishEvalPromote = "finish:eval:promote",
            FinishEvalHold = "finish:eval:hold", FinishEvalDemote = "finish:eval:demote";

        // the coverage labels of the arms
        public const string TriggerNoMedal = "trigger:no_medal", TriggerMenu = "trigger:menu",
            UpdateNone = "update:none", UpdateCanEquip0 = "update:canEquip:0", UpdateCanEquip1 = "update:canEquip:1",
            UpdateCanEquip2 = "update:canEquip:2", FinishNone = "finish:none", FinishOther = "finish:other",
            FinishSigil = "finish:sigil", FinishSigilBonus = "finish:sigil:bonus",
            FinishItemOtherNation = "finish:item:other_nation", FinishItemTooFew = "finish:item:too_few",
            FinishItemGiven = "finish:item:given", FinishItemFull = "finish:item:full";

        public override string CoverageKey => Key;
        public override string LuaFile => File;

        public override IReadOnlyList<LuaGlobalFunction> Functions { get; } = new[]
        {
            new LuaGlobalFunction("xi.campaign.getMedalRank", LuaGlobalShape.Player, c => GetMedalRank(c.Q)),
            new LuaGlobalFunction("xi.campaign.sigilOnTrigger", LuaGlobalShape.PlayerNpc, SigilOnTrigger),
            new LuaGlobalFunction("xi.campaign.sigilOnEventUpdate", LuaGlobalShape.PlayerCsidOptionNpc,
                SigilOnEventUpdate),
            new LuaGlobalFunction("xi.campaign.sigilOnEventFinish", LuaGlobalShape.PlayerCsidOptionNpc,
                SigilOnEventFinish),
            // quest rework C5 CO4: the Campaign Arbiter and the Evaluation Official, appended so the sigil functions keep
            // indices 0-3 (SelfTestK1 reads port.Functions[1]/[2])
            new LuaGlobalFunction("xi.campaign.arbiterOnTrigger", LuaGlobalShape.PlayerNpc, ArbiterOnTrigger),
            new LuaGlobalFunction("xi.campaign.arbiterOnEventFinish", LuaGlobalShape.PlayerCsidOptionNpc,
                ArbiterOnEventFinish),
            new LuaGlobalFunction("xi.campaign.evalOnTrigger", LuaGlobalShape.PlayerNpc, EvalOnTrigger),
            new LuaGlobalFunction("xi.campaign.evalOnEventFinish", LuaGlobalShape.PlayerCsidOptionNpc,
                EvalOnEventFinish),
        };

        public override IReadOnlyList<string> ArmLabels { get; } = new[]
        {
            TriggerNoMedal, TriggerMenu, UpdateNone, UpdateCanEquip0, UpdateCanEquip1, UpdateCanEquip2, FinishNone,
            FinishOther, FinishSigil, FinishSigilBonus, FinishItemOtherNation, FinishItemTooFew, FinishItemGiven,
            FinishItemFull,
            // quest rework C5 CO4
            TriggerArbiter, FinishArbiterTags, FinishArbiterUnion, FinishArbiterOther, TriggerEval, FinishEvalPreview,
            FinishEvalMenuOther, FinishEvalResultOther, FinishEvalTooSoon, FinishEvalPromote, FinishEvalHold,
            FinishEvalDemote,
        };

        // ---- the data ----------------------------------------------------------------------------------------------

        // { itemId, basePrice (allied notes), isAdjusted }
        public readonly record struct NoteReward(int Item, int Price, bool Adjusted);

        static NoteReward Note(int item, int price, bool adjusted) => new NoteReward(item, price, adjusted);
        static NoteReward[] Page(params NoteReward[] items) => items;
        static NoteReward[][] Pages(params NoteReward[][] pages) => pages;

        // noteRewardItems[zone][page][entry]: the option's second nibble is the page, its bits from 8 the entry
        public static readonly IReadOnlyDictionary<ushort, NoteReward[][]> NoteRewardItems =
            new Dictionary<ushort, NoteReward[][]>
        {
            [QuestContent.Zone.SouthernSanDoriaS] = Pages(
                // [0] Common
                Page(
                    Note(Item.SprintersShoes, 980, false),
                    Note(Item.ScrollOfInstantRetrace, 10, false),
                    Note(Item.IronRamJackCoat, 1000, true),
                    Note(Item.PilgrimTunica, 1000, true),
                    Note(Item.IronRamShield, 3000, true),
                    Note(Item.RecallRingJugner, 5000, false),
                    Note(Item.RecallRingPashhow, 5000, false),
                    Note(Item.RecallRingMeriphataud, 5000, false),
                    Note(Item.CipherOfValaineralsAlterEgo, 2000, false),
                    Note(Item.CipherOfAdelheidsAlterEgo, 2000, false)),
                // [1] Stars of Service
                Page(
                    Note(Item.IronRamChainmail, 10000, true),
                    Note(Item.IronRamMufflers, 7000, true),
                    Note(Item.IronRamSollerets, 7000, true),
                    Note(Item.IronRamHelm, 7000, true),
                    Note(Item.IronRamBreeches, 7000, true)),
                // [2] Emblems of Service
                Page(
                    Note(Item.IronRamHorn, 20000, true),
                    Note(Item.IronRamLance, 20000, true),
                    Note(Item.IronRamPick, 20000, true),
                    Note(Item.IronRamSallet, 40000, true),
                    Note(Item.IronRamDastanas, 40000, true)),
                // [3] Wings of Service
                Page(
                    Note(Item.IronRamGreaves, 50000, true),
                    Note(Item.IronRamHose, 50000, true)),
                // [4] Medals of Service
                Page(
                    Note(Item.PatronusRing, 30000, true),
                    Note(Item.FoxEarring, 30000, true),
                    Note(Item.TempleEarring, 30000, true),
                    Note(Item.CrimsonBelt, 30000, true),
                    Note(Item.RoseStrap, 30000, true),
                    Note(Item.IronRamHauberk, 75000, true),
                    Note(Item.RoyalGuardLivery, 10000, true),
                    Note(Item.AlliedRing, 15000, true)),
                // [5] Medals of Altana
                Page(
                    Note(Item.Griffinclaw, 100000, true),
                    Note(Item.RoyalKnightSigilRing, 50000, true))),
            [QuestContent.Zone.BastokMarketsS] = Pages(
                // [0] Common
                Page(
                    Note(Item.SprintersShoes, 980, false),
                    Note(Item.ScrollOfInstantRetrace, 10, false),
                    Note(Item.FourthDivisionTunica, 1000, true),
                    Note(Item.PilgrimTunica, 1000, true),
                    Note(Item.FourthDivisionGun, 3000, true),
                    Note(Item.RecallRingJugner, 5000, false),
                    Note(Item.RecallRingPashhow, 5000, false),
                    Note(Item.RecallRingMeriphataud, 5000, false),
                    Note(Item.CipherOfValaineralsAlterEgo, 2000, false),
                    Note(Item.CipherOfAdelheidsAlterEgo, 2000, false)),
                // [1] Stars of Service
                Page(
                    Note(Item.FourthDivisionCuirass, 10000, true),
                    Note(Item.FourthDivisionGauntlets, 7000, true),
                    Note(Item.FourthDivisionSabatons, 7000, true),
                    Note(Item.FourthDivisionArmet, 7000, true),
                    Note(Item.FourthDivisionCuisses, 7000, true)),
                // [2] Emblems of Service
                Page(
                    Note(Item.FourthDivisionToporok, 20000, true),
                    Note(Item.FourthDivisionMace, 20000, true),
                    Note(Item.FourthDivisionZaghnal, 20000, true),
                    Note(Item.FourthDivisionHaube, 40000, true),
                    Note(Item.FourthDivisionHentzes, 40000, true)),
                // [3] Wings of Service
                Page(
                    Note(Item.FourthDivisionSchuhs, 50000, true),
                    Note(Item.FourthDivisionSchoss, 50000, true)),
                // [4] Medals of Service
                Page(
                    Note(Item.ShieldCollar, 30000, true),
                    Note(Item.SturmsReport, 30000, true),
                    Note(Item.SoniasPlectrum, 30000, true),
                    Note(Item.BullNecklace, 30000, true),
                    Note(Item.ArrestorMantle, 30000, true),
                    Note(Item.FourthDivisionBrunne, 75000, true),
                    Note(Item.MythrilMusketeerLivery, 10000, true),
                    Note(Item.AlliedRing, 15000, true)),
                // [5] Medals of Altana
                Page(
                    Note(Item.LexTalionis, 100000, true),
                    Note(Item.FourthDivisionMantle, 50000, true))),
            [QuestContent.Zone.WindurstWatersS] = Pages(
                // [0] Common
                Page(
                    Note(Item.SprintersShoes, 980, false),
                    Note(Item.ScrollOfInstantRetrace, 10, false),
                    Note(Item.CobraUnitTunica, 1000, true),
                    Note(Item.PilgrimTunica, 1000, true),
                    Note(Item.CobraUnitClaymore, 3000, true),
                    Note(Item.RecallRingJugner, 5000, false),
                    Note(Item.RecallRingPashhow, 5000, false),
                    Note(Item.RecallRingMeriphataud, 5000, false),
                    Note(Item.CipherOfValaineralsAlterEgo, 2000, false),
                    Note(Item.CipherOfAdelheidsAlterEgo, 2000, false)),
                // [1] Stars of Service
                Page(
                    Note(Item.CobraUnitCoat, 10000, true),
                    Note(Item.CobraUnitCuffs, 7000, true),
                    Note(Item.CobraUnitPigaches, 7000, true),
                    Note(Item.CobraUnitHat, 7000, true),
                    Note(Item.CobraUnitSlops, 7000, true)),
                // [2] Emblems of Service
                Page(
                    Note(Item.CobraUnitBaghnakhs, 20000, true),
                    Note(Item.CobraUnitKnife, 20000, true),
                    Note(Item.CobraUnitBow, 20000, true),
                    Note(Item.CobraUnitCap, 40000, true),
                    Note(Item.CobraUnitMittens, 40000, true),
                    Note(Item.CobraUnitCloche, 40000, true),
                    Note(Item.CobraUnitGloves, 40000, true)),
                // [3] Wings of Service
                Page(
                    Note(Item.CobraUnitLeggings, 50000, true),
                    Note(Item.CobraUnitSubligar, 50000, true),
                    Note(Item.CobraUnitCrackows, 50000, true),
                    Note(Item.CobraUnitTrews, 50000, true)),
                // [4] Medals of Service
                Page(
                    Note(Item.CapricornianRope, 30000, true),
                    Note(Item.EarthyBelt, 30000, true),
                    Note(Item.CougarPendant, 30000, true),
                    Note(Item.CrocodileCollar, 30000, true),
                    Note(Item.AriesianGrip, 30000, true),
                    Note(Item.CobraUnitHarness, 75000, true),
                    Note(Item.CobraUnitRobe, 75000, true),
                    Note(Item.AlliedRing, 15000, true)),
                // [5] Medals of Altana
                Page(
                    Note(Item.Samudra, 100000, true),
                    Note(Item.MercenaryMajorCharm, 50000, true))),
        };

        // sigilNpcInfo[zone]: { baseEvent, nation (the allegiance of the NPC's side) }
        public static readonly IReadOnlyDictionary<ushort, (int BaseEvent, int Nation)> SigilNpcInfo =
            new Dictionary<ushort, (int BaseEvent, int Nation)>
        {
            [QuestContent.Zone.BastokMarketsS] = (13, 2),       // !pos -248.5 0 81.2 87
            [QuestContent.Zone.SouthernSanDoriaS] = (110, 1),   // !pos 107 1 -31 80
            [QuestContent.Zone.WindurstWatersS] = (13, 3),      // !pos -31.869 -6.009 226.793 94
        };

        // quest rework C5 CO4: the Campaign Arbiter by zone, { baseEvent, nation }. Only Meriphataud [S]'s Kearney (cs
        // 457) is captured [R F6]; every other zone's Arbiter event id needs its own capture (F1) and is a carry. The
        // nation is [A] (the arrival-point Arbiter serves the zone's allied side). NPC ids stay as the DB has them
        // (Kearney 17175307); they are not changed to a capture (memory: NPC ids keep the DB)
        public static readonly IReadOnlyDictionary<ushort, (int BaseEvent, int Nation)> ArbiterNpcInfo =
            new Dictionary<ushort, (int BaseEvent, int Nation)>
        {
            [QuestContent.Zone.MeriphataudMountainsS] = (457, 1),
        };

        // quest rework C5 CO4: the Campaign Evaluation Official by zone, { menuCsid, resultCsid, nation }. Alfred of
        // Southern San d'Oria [S] (cs 315 menu / 314 result) is captured [R F3]; others are a carry. NPC id 17105488
        // stays as the DB has it
        public static readonly IReadOnlyDictionary<ushort, (int MenuCsid, int ResultCsid, int Nation)> EvalOfficialInfo =
            new Dictionary<ushort, (int MenuCsid, int ResultCsid, int Nation)>
        {
            [QuestContent.Zone.SouthernSanDoriaS] = (315, 314, 1),
        };

        // ---- the local functions -----------------------------------------------------------------------------------

        // getSigilTimeStamp: the Vana'diel time in which the sigil will expire (VanadielTime() when none is on)
        public static double GetSigilTimeStamp(IQuestContext q)
        {
            double sigilTimestamp = q.Player.VanadielTime;
            double? remaining = q.Player.StatusEffectTimeRemaining(EffectSigil);

            if (remaining is double ms)
            {
                sigilTimestamp = sigilTimestamp + ms / 1000;
            }

            return sigilTimestamp;
        }

        // getSigilRank: 1 + the highest medal held, counted from the Bronze Ribbon of Service; 0 with none
        public static int GetSigilRank(IQuestContext q)
        {
            for (int keyItemId = KeyItem.MedalOfAltana; keyItemId >= KeyItem.BronzeRibbonOfService; keyItemId--)
            {
                if (q.Player.HasKeyItem(keyItemId))
                {
                    return 1 + keyItemId - KeyItem.BronzeRibbonOfService;
                }
            }

            return 0;
        }

        // getSigilMenuOptions: bit 0 medal expired, bit 1 no sigil active, bits 2 and 3 the extravaganza's ciphers
        public static int GetSigilMenuOptions(IQuestContext q)
        {
            int optionMask = q.Player.ExtravaganzaCampaignActive() * 4;

            if (!q.Player.HasStatusEffect(EffectSigil))
            {
                optionMask = optionMask | (1 << 1);
            }

            return optionMask;
        }

        // ---- the Lua globals ---------------------------------------------------------------------------------------

        // xi.campaign.getMedalRank(player): the medals held in a row from the Bronze Ribbon of Service
        public static int GetMedalRank(IQuestContext q)
        {
            int rank = 0;

            for (int keyItemId = KeyItem.BronzeRibbonOfService; keyItemId <= KeyItem.MedalOfAltana; keyItemId++)
            {
                if (q.Player.HasKeyItem(keyItemId))
                {
                    rank = rank + 1;
                }
                else
                {
                    break;
                }
            }

            return rank;
        }

        // the getMedalRank call of the other two, its label reported as the global's
        static int MedalRankOf(ILuaGlobalCall c)
        {
            c.Reached("getMedalRank");
            return GetMedalRank(c.Q);
        }

        // xi.campaign.sigilOnTrigger(player, npc)
        public static object SigilOnTrigger(ILuaGlobalCall c)
        {
            var q = c.Q;
            int baseEvent = SigilNpcInfo[q.Zone].BaseEvent;
            int freelanceMask = 0;

            if (MedalRankOf(c) == 0)
            {
                c.Reached(TriggerNoMedal);
                q.Player.StartEvent(baseEvent + 1);
            }
            else
            {
                c.Reached(TriggerMenu);
                q.Player.StartEventNumbers(baseEvent,
                    q.Player.CampaignAllegiance,
                    q.Player.Currency(AlliedNotes),
                    freelanceMask,
                    GetSigilMenuOptions(q),
                    GetSigilRank(q),
                    0,
                    GetSigilTimeStamp(q),
                    0);
            }

            return null;
        }

        // noteRewardItems[zone][page][entry], nil indexed (a raise) past the table
        static NoteReward ItemInfo(ushort zone, uint page, uint entry)
        {
            var pages = NoteRewardItems[zone];
            if (page >= pages.Length || entry >= pages[page].Length)
                throw new InvalidOperationException(
                    $"campaign: no note reward at page {page}, entry {entry} (attempt to index a nil value)");
            return pages[page][entry];
        }

        // xi.campaign.sigilOnEventUpdate(player, csid, option, npc): an item's look-up answers whether the char can
        // wear it
        public static object SigilOnEventUpdate(ILuaGlobalCall c)
        {
            var q = c.Q;
            uint option = unchecked((uint)q.Option);
            uint optionType = option & 0xF;

            if (
                q.Csid == 13 &&
                optionType == 2
            )
            {
                uint itemPage = (option >> 4) & 0xF;
                uint selectedItem = option >> 8;
                var itemInfo = ItemInfo(q.Zone, itemPage, selectedItem);
                int canEquip = 2;

                // canEquip: 0 the wrong job, 1 too low a level, 2 everything in order, 3 or more leaves the menu.
                // Items that are no equipment have a level of 0; the first canEquipItem looks at the job only, the
                // second at the job and the level, so the right message shows
                bool item = q.Player.ItemExists(itemInfo.Item);
                int itemReqLevel = q.Player.ItemLevelRequirement(itemInfo.Item);

                if (item && itemReqLevel > 0)
                {
                    if (!q.Player.CanEquipItem(itemInfo.Item, false))
                    {
                        canEquip = 0;
                    }
                    else if (!q.Player.CanEquipItem(itemInfo.Item, true))
                    {
                        canEquip = 1;
                    }
                }

                c.Reached(canEquip == 0 ? UpdateCanEquip0 : canEquip == 1 ? UpdateCanEquip1 : UpdateCanEquip2);
                q.Player.UpdateEvent(0, 0, 0, 0, 0, 0, 0, canEquip);
            }
            else
            {
                c.Reached(UpdateNone);
            }

            return null;
        }

        // xi.campaign.sigilOnEventFinish(player, csid, option, npc): the sigil (option type 1) or an item (type 2)
        public static object SigilOnEventFinish(ILuaGlobalCall c)
        {
            var q = c.Q;
            ushort zoneId = q.Zone;
            uint option = unchecked((uint)q.Option);

            if (
                option != EventCancelledOption &&
                q.Csid == SigilNpcInfo[zoneId].BaseEvent
            )
            {
                uint optionType = option & 0xF;

                if (optionType == 1)
                {
                    // the selections are shifted by 11: 1, 4097, 8193, ...; 50 notes for each bonus option chosen
                    uint selectedEffects = option >> 11;
                    int bonusCost = 0;
                    for (int i = 1; i <= 4; i++)
                    {
                        if ((selectedEffects & (1u << i)) != 0)
                        {
                            bonusCost = bonusCost + 50;
                        }
                    }

                    // 3 hours and 15 minutes per medal; the regen and refresh trigger at 35 %, its least
                    int duration = 10800 + ((15 * MedalRankOf(c)) * 60);
                    int subPower = 35;

                    c.Reached(FinishSigil);
                    q.Player.DelStatusEffectsByFlag(EffectFlagInfluence, true);
                    q.Player.AddStatusEffectWithSubPower(EffectSigil, unchecked((int)selectedEffects), duration,
                        subPower);
                    q.Text.Special(new ZoneText(zoneId, "ALLIED_SIGIL"));

                    if (bonusCost > 0)
                    {
                        c.Reached(FinishSigilBonus);
                        q.Player.DelCurrency(AlliedNotes, bonusCost);
                    }
                }
                else if (optionType == 2)
                {
                    uint itemPage = (option >> 4) & 0xF;
                    uint selectedItem = option >> 8;
                    var itemInfo = ItemInfo(zoneId, itemPage, selectedItem);
                    double itemPrice = itemInfo.Price;

                    if (
                        itemInfo.Adjusted &&
                        q.Player.CampaignAllegiance != SigilNpcInfo[zoneId].Nation
                    )
                    {
                        c.Reached(FinishItemOtherNation);
                        itemPrice = itemPrice * 1.5;
                    }

                    if (q.Player.Currency(AlliedNotes) < itemPrice)
                    {
                        c.Reached(FinishItemTooFew);
                        return null;
                    }

                    if (q.Player.GiveItem(itemInfo.Item))
                    {
                        c.Reached(FinishItemGiven);
                        q.Player.DelCurrency(AlliedNotes, (int)itemPrice);
                    }
                    else
                    {
                        c.Reached(FinishItemFull);
                    }
                }
                else
                {
                    c.Reached(FinishOther);
                }
            }
            else
            {
                c.Reached(FinishNone);
            }

            return null;
        }

        // ---- quest rework C5 CO4: the Campaign Arbiter and the Evaluation Official --------------------------------

        // the Allied Campaign tunables, from the host's facet (XI.Zone fills it from CampaignSettings); a host with no
        // such facet (a bare seam) falls back to the retail defaults, which are the same numbers
        static CampaignAlliedParams Params(ILuaGlobalCall c)
        {
            try { return c.Facet<IAlliedCampaignParams>().Params; }
            catch (Exception) { return CampaignAlliedParams.Defaults; }
        }

        // xi.campaign.arbiterOnTrigger(player, npc): the Arbiter menu for the NPC's zone. num [R F6, cs 457]: num0 the
        // allegiance, bit 0x10 of num1 set when the char has Allied Tags, num2 the Allied Notes. num1's low bits read 4
        // for the rank-5 capture char (the exact meaning -- a union rank? rank-1? -- is undecoded, a carry); the port
        // reports the medal rank there, so the menu has a rank to show
        public static object ArbiterOnTrigger(ILuaGlobalCall c)
        {
            var q = c.Q;
            int baseEvent = ArbiterNpcInfo[q.Zone].BaseEvent;
            int num1 = MedalRankOf(c) | (q.Player.HasStatusEffect(EffectAlliedTags) ? 0x10 : 0);

            c.Reached(TriggerArbiter);
            q.Player.StartEventNumbers(baseEvent,
                q.Player.CampaignAllegiance, num1, q.Player.Currency(AlliedNotes), 0, 0, 0, 0, 0);
            return null;
        }

        // xi.campaign.arbiterOnEventFinish(player, csid, option, npc): option 3 grants Allied Tags (effect 267 + msg
        // 7110) [R F6]; selecting it again while tagged re-grants. Cancel does nothing. Union registration (option 111)
        // is a booked no-op (CO4-design section 8)
        public static object ArbiterOnEventFinish(ILuaGlobalCall c)
        {
            var q = c.Q;
            uint option = unchecked((uint)q.Option);

            if (option == EventCancelledOption || q.Csid != ArbiterNpcInfo[q.Zone].BaseEvent)
            {
                c.Reached(FinishNone);
            }
            else if (option == ArbiterOptionTags)
            {
                c.Reached(FinishArbiterTags);
                q.Player.AddStatusEffect(EffectAlliedTags, 0, 0, 0);
                q.Text.Special(ArbiterTagsMessage);
            }
            else if (option == ArbiterOptionUnion)
            {
                // unions (register / resign / spoils coffer) are a carry: the qualification rule and coffer contents are
                // uncaptured [R F6]. The option is recognised so it does not fall through to "other"
                c.Reached(FinishArbiterUnion);
            }
            else
            {
                c.Reached(FinishArbiterOther);
            }

            return null;
        }

        // xi.campaign.evalOnTrigger(player, npc): the Evaluation Official's menu (Alfred cs 315 [R F3]). num2 is the
        // seal validity the renewal offers (30 days [R]), not the days left; the result event shows the days left
        public static object EvalOnTrigger(ILuaGlobalCall c)
        {
            var q = c.Q;
            var info = EvalOfficialInfo[q.Zone];
            var p = Params(c);

            c.Reached(TriggerEval);
            q.Player.StartEventNumbers(info.MenuCsid,
                q.Player.CampaignAllegiance, MedalRankOf(c), p.MedalValidDays, 1, 0, 0, 0, 1);
            return null;
        }

        // xi.campaign.evalOnEventFinish(player, csid, option, npc): the menu (315) opens the result preview (314),
        // whose num2 is the days left on the seal (DaysLeft, -1187 when expired [R F3]); confirming the result (314
        // option 1) runs the evaluation if the cadence has elapsed -- promote (a new medal + reset points), hold
        // (re-seal only, the captured "reset my seal") or demote (remove the top medal) -- and re-seals for
        // MedalValidDays. Alfred has no DefaultActions entry (dropped 2026-12-12), so the only 314 he plays is the
        // preview the menu opened
        public static object EvalOnEventFinish(ILuaGlobalCall c)
        {
            var q = c.Q;
            uint option = unchecked((uint)q.Option);
            var info = EvalOfficialInfo[q.Zone];
            var p = Params(c);

            if (option == EventCancelledOption)
            {
                c.Reached(FinishNone);
                return null;
            }

            long now = q.Player.SystemTime;

            if (q.Csid == info.MenuCsid)
            {
                if (option == EvalOptionEvaluate)
                {
                    int daysLeft = CampaignMedalRules.DaysLeft(q.Player.CharVar(SealEpochVar), now);
                    c.Reached(FinishEvalPreview);
                    q.Player.StartEventNumbers(info.ResultCsid,
                        q.Player.CampaignAllegiance, MedalRankOf(c), daysLeft, 1, 0, 0, 0, 1);
                }
                else
                {
                    c.Reached(FinishEvalMenuOther);
                }

                return null;
            }

            if (q.Csid != info.ResultCsid || option != EvalOptionConfirm)
            {
                c.Reached(FinishEvalResultOther);
                return null;
            }

            // the result confirmed: gate on the evaluation cadence (120 Earth hours, or 1 h with Rhapsody in Mauve)
            if (!CampaignMedalRules.EvalDue(q.Player.CharVar(EvalEpochVar), now))
            {
                c.Reached(FinishEvalTooSoon);
                return null;
            }

            int rank = MedalRankOf(c);
            int points = q.Player.CharVar(PointsVar);
            bool hasRhapsody = q.Player.HasKeyItem(RhapsodyInMauve);

            switch (CampaignMedalRules.Evaluate(points, rank, p))
            {
                case CampaignEvalOutcome.Promote:
                    c.Reached(FinishEvalPromote);
                    q.Player.AddKeyItem(CampaignMedalRules.PromotedMedal(rank));
                    q.Player.SetCharVar(PointsVar, CampaignMedalRules.PointsAfterPromotion(points, rank, p));
                    break;
                case CampaignEvalOutcome.Demote:
                    c.Reached(FinishEvalDemote);
                    q.Player.DelKeyItem(CampaignMedalRules.DemotedMedal(rank));
                    break;
                default:
                    c.Reached(FinishEvalHold);
                    break;
            }

            q.Player.SetCharVar(SealEpochVar, (int)CampaignMedalRules.SealExpiry(now, p.MedalValidDays));
            q.Player.SetCharVar(EvalEpochVar, (int)CampaignMedalRules.NextEvalEpoch(now, hasRhapsody, p));
            return null;
        }
    }
}
