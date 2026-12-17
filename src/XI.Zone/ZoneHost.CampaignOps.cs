// Quest rework C5 CO6 (campaign-ops-supply): the live ICampaignOpsHost.
//
// This is the engine's state over one CharData: the credit store in two quest char vars, the all-time clears in
// char_campaign_ops (keyed by the op's mission-log id), the region control from the live campaign map, and the current
// op / completion flag in the CampaignLog (mission log 8). Each state change pushes the changed 0x056 page (at once, or
// inside an event's finish through SendPartialMissionLog at the release: PageNow) and persists via SaveMissionsList. The CO6 port (CampaignOpsPort) builds one of these per call
// through the LuaGlobalFacet seam and drives CampaignOps.Accept/Report/Abandon over it. QuestContent never depends on
// XI.Zone, so this lives behind ICampaignOpsHost.
using XI.QuestContent.Campaign;
using XI.Quests;

namespace XI.Zone
{
    public sealed partial class ZoneHost
    {
        private sealed class LiveCampaignOps : ICampaignOpsHost
        {
            private readonly ZoneHost host_;
            private readonly CharData c_;

            // the quest-owned char vars that carry the credit store across visits (CO6-design 5.1; no new facet surface).
            // The epoch is Earth seconds -- it fits an int var and reads back as unsigned, as CO4's sealEpoch does.
            public const string CreditsVar = "[campaign]opCredits";
            public const string CreditEpochVar = "[campaign]opCreditEpoch";
            private const int RhapsodyInMauveKi = 2889; // key item: shortens the credit period to 10 minutes

            public LiveCampaignOps(ZoneHost host, CharData c) { host_ = host; c_ = c; }

            // as player:addExp (a script's pay: no EXP rate, no conquest or prestige), its line a 0x029: retail's 371 at
            // the Quartermaster's trade, before the materiel's removal and cs 203 (retailtap-20261123-164506 17:34:22,
            // -20261125-124956 12:56:51 / 13:10:31), in Everbloom Hollow (cs 10000: -20261123-164506 17:41:27) and at a
            // field op's battle win (after msg 7636: -20261124-190752 19:38:13). A level it brings keeps its
            // LEVEL_UP line, as the C++ (no level-up from a campaign pay captured)
            public void PayExp(int exp) =>
                host_.AddExperiencePoints(true, c_, c_, (uint)exp, MobTooWeak, false, true, basicLine: true);

            public CampaignOpsParams Params => host_.Campaign.OpsParams();

            // the caller only reaches the ops NPC when enlisted; an unenlisted char defaults San d'Oria so the switch is
            // total (the port's own nation guard refuses the interaction before the engine ever runs).
            public CampaignNation Nation => c_.CampaignAllegiance switch
            {
                2 => CampaignNation.Bastok,
                3 => CampaignNation.Windurst,
                _ => CampaignNation.SanDoria,
            };

            public int CharLevel => c_.MLvl;
            public long NowUnix => host_.UnixNow();
            public bool HasRhapsody => HasKeyItem(c_, RhapsodyInMauveKi);

            public int StoredCredits => host_.CharVar(c_, CreditsVar);
            // read the stored epoch unsigned so a value past 2038 stays positive
            public long StoredCreditEpoch => (uint)host_.CharVar(c_, CreditEpochVar);
            public void SetCredits(int credits, long epoch)
            {
                host_.SetCharVar(c_, CreditsVar, credits, 0);
                host_.SetCharVar(c_, CreditEpochVar, unchecked((int)epoch), 0);
            }

            public CampaignController ControllerOf(int region)
            {
                foreach (var r in host_.CampaignState.Regions)
                    if (r.Id == region)
                        return r.Owner switch
                        {
                            1 => CampaignController.SanDoria,
                            2 => CampaignController.Bastok,
                            3 => CampaignController.Windurst,
                            _ => CampaignController.Beastmen,
                        };
                return CampaignController.Beastmen;
            }

            // char_campaign_ops is keyed by the op's mission-log id; an op whose id is undecoded (<= 0) has no rows and
            // reads 0, so nothing is offerable until its id is decoded (ICampaignOpsHost contract).
            private static int IdOf(string opKey)
            {
                var op = CampaignOpTable.ByKey(opKey);
                return op != null && op.Id > 0 ? op.Id : 0;
            }
            public int ServerWideClears(string opKey)
            {
                int id = IdOf(opKey);
                return id > 0 ? CampaignOpsStore.ServerWideClears(host_.db_, id) : 0;
            }
            public int CharClears(string opKey)
            {
                int id = IdOf(opKey);
                return id > 0 ? CampaignOpsStore.CharClears(host_.db_, c_.Id, id) : 0;
            }
            public void AddCharClear(string opKey)
            {
                int id = IdOf(opKey);
                if (id > 0) CampaignOpsStore.AddClear(host_.db_, c_.Id, id);
            }

            public int CurrentOp => c_.CampaignCurrent;

            // a campaign page goes at once unless an event's finish is running, where it waits for the release as the
            // other log pages: retail's abandon sends 0x052, 0x055, then its 0x80 (retailtap-20261123-164506 16:46:07).
            // A change made as an event starts goes right after the event's 0x034: the report's 0x80 and 0x30 at its
            // cs 310 (6 of 6: retailtap-20261123-164506 17:34:32 / 17:43:11, -20261124-190752 19:39:47,
            // -20261125-124956 12:57:01 / 13:10:41 / 13:39:02), a lost op's close (cs 309) its 0x80 (13:16:36). The
            // accept's 0x80 goes after the offer event's update (13:12:02: the accept made at the update, mode 1, its
            // 0x052, then the 0x80, then the client's finish); ours accepts at the finish -- TODO CO6 (8).
            private bool PageNow => !host_.finishOpen_;

            public void SetCurrentOp(int opId)
            {
                c_.SetCampaignCurrent(opId);
                if (PageNow) host_.EmitMissionLog(c_, MissionLogCampaign, false); // the current-op page (port 0x80)
                else host_.SendPartialMissionLog(c_, MissionLogCampaign, false);
                host_.SaveMissionsList(c_);
            }
            public bool OpCompleted(int opId) => opId >= 0 && opId < 512 && c_.CampaignComplete(opId);
            // the op's completion half (0x30 for ops 0-255, 0x38 above), at every report: retail sent the 0x30 at a
            // repeat clear too (op 82 again at retailtap-20261125-124956 12:57:01, op 22 at -20261124-190752 19:39:47)
            // and never the other half (the six reports are all ops under 256: the 0x38 for one above is [A]). Inside a
            // finish (no caller now: the report is made as cs 310 starts) both halves wait for the release, as before.
            public void SetOpCompleted(int opId)
            {
                if (opId < 0 || opId >= 512) return;
                if (!c_.CampaignComplete(opId))
                {
                    c_.SetCampaignComplete(opId, true);
                    host_.SaveMissionsList(c_);
                }
                if (PageNow) host_.PushTo(c_, GameOkPackets.CampaignComplete(c_, opId / 256));
                else host_.SendPartialMissionLog(c_, MissionLogCampaign, true);
            }
        }
    }
}
