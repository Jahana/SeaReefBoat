// Quest rework C5 CO5 (campaign-ops-core): the Campaign Ops unlock predicates (design 5.2), pure. An op row carries a
// list of predicates (AND); a char may take the op when every one holds. The two inputs a predicate reads are
//   controllerOf(region): who holds a region now -- a CampaignController (an allied nation 1/2/3, or Beastmen)
//   serverWideClears(opId): the nation's all-time clears of an op, server-wide (Q12 (a), ruled)
// relative to the op's own nation. The region groups come from the fixed campaign_map layout (design section 1, 5.2):
//   local fields   San d'Oria 1-4, Bastok 8-11, Windurst 15-18
//   stronghold     San d'Oria 5,  Bastok 12,   Windurst 19
//   Northlands fields 21-22; Northlands (all but the Throne Room r25) 21-24.
// Nothing here reads state directly: the host passes the two providers, so the fake checks drive every branch.
using System;
using System.Collections.Generic;
using System.Linq;

namespace XI.QuestContent.Campaign
{
    // who controls a region. Allied nations match CampaignNation; Beastmen is every non-allied holder (the 0x071 owner
    // model is army+1, which the host maps down to these four buckets for the predicates).
    public enum CampaignController { Beastmen = 0, SanDoria = 1, Bastok = 2, Windurst = 3 }

    // an op belongs to a nation; its predicates are relative to that nation.
    public enum CampaignNation { SanDoria = 1, Bastok = 2, Windurst = 3 }

    public enum CampaignUnlockKind
    {
        // always available (tier I of a series with no gate)
        Always,
        // serverWideClears(RefOp) >= Count (Count defaults to UnlockClears; "<previous tier> x16")
        ClearsAtLeast,
        // the nation controls at least one of its local fields ("controls a field zone" = a local field [A])
        NationControlsLocalField,
        // the beastmen control at least one of the nation's local fields
        BeastmenControlLocalField,
        // the nation controls at least one Northlands field (21-22)
        NationControlsNorthlandsField,
        // the beastmen control at least one Northlands field
        BeastmenControlNorthlandsField,
        // the nation controls its stronghold (5/12/19)
        AlliesControlStronghold,
        // the beastmen control the nation's stronghold
        BeastmenControlStronghold,
        // the allied side controls a specific region (e.g. Castle Zvahl Baileys r23)
        AlliesControlRegion,
        // the allied side controls every Northlands region but the Throne Room (21-24)
        AlliesControlNorthlandsButThrone,
    }

    public readonly record struct CampaignUnlock(
        CampaignUnlockKind Kind,
        string RefOp = null,   // ClearsAtLeast: the op whose clears gate this one (an OpKey in the table)
        int Count = 0,         // ClearsAtLeast: clears needed (0 -> UnlockClears)
        int Region = -1)       // AlliesControlRegion: the campaign_map region id
    {
        public static CampaignUnlock Always() => new(CampaignUnlockKind.Always);
        public static CampaignUnlock Clears(string refOp, int count = 0) =>
            new(CampaignUnlockKind.ClearsAtLeast, RefOp: refOp, Count: count);
        public static CampaignUnlock NationField() => new(CampaignUnlockKind.NationControlsLocalField);
        public static CampaignUnlock BeastmenField() => new(CampaignUnlockKind.BeastmenControlLocalField);
        public static CampaignUnlock NationNorthField() => new(CampaignUnlockKind.NationControlsNorthlandsField);
        public static CampaignUnlock BeastmenNorthField() => new(CampaignUnlockKind.BeastmenControlNorthlandsField);
        public static CampaignUnlock AlliesStronghold() => new(CampaignUnlockKind.AlliesControlStronghold);
        public static CampaignUnlock BeastmenStronghold() => new(CampaignUnlockKind.BeastmenControlStronghold);
        public static CampaignUnlock AlliesRegion(int region) =>
            new(CampaignUnlockKind.AlliesControlRegion, Region: region);
        public static CampaignUnlock AlliesNorthlands() => new(CampaignUnlockKind.AlliesControlNorthlandsButThrone);
    }

    public static class CampaignRegionGroups
    {
        // the nation's four local field regions
        public static IReadOnlyList<int> LocalFields(CampaignNation nation) => nation switch
        {
            CampaignNation.SanDoria => new[] { 1, 2, 3, 4 },
            CampaignNation.Bastok => new[] { 8, 9, 10, 11 },
            CampaignNation.Windurst => new[] { 15, 16, 17, 18 },
            _ => Array.Empty<int>(),
        };

        // the nation's stronghold region
        public static int Stronghold(CampaignNation nation) => nation switch
        {
            CampaignNation.SanDoria => 5,
            CampaignNation.Bastok => 12,
            CampaignNation.Windurst => 19,
            _ => -1,
        };

        public static readonly IReadOnlyList<int> NorthlandsFields = new[] { 21, 22 };
        // every Northlands region but the Throne Room (r25): Beaucedine 21, Xarcabard 22, Baileys 23, Keep 24
        public static readonly IReadOnlyList<int> NorthlandsButThrone = new[] { 21, 22, 23, 24 };

        // the allied nation that controls a region, as CampaignController; Beastmen for a non-allied holder
        public static bool IsAllied(CampaignController c) => c != CampaignController.Beastmen;
    }

    public static class CampaignOpUnlock
    {
        // whether a single predicate holds for the op's nation.
        public static bool Holds(
            CampaignUnlock u,
            CampaignNation nation,
            CampaignOpsParams p,
            Func<int, CampaignController> controllerOf,
            Func<string, int> serverWideClears)
        {
            CampaignController NationCtl() => (CampaignController)(int)nation;
            bool nationHolds(int r) => controllerOf(r) == NationCtl();
            bool beastmenHold(int r) => controllerOf(r) == CampaignController.Beastmen;
            bool alliedHold(int r) => CampaignRegionGroups.IsAllied(controllerOf(r));

            switch (u.Kind)
            {
                case CampaignUnlockKind.Always:
                    return true;
                case CampaignUnlockKind.ClearsAtLeast:
                {
                    int need = u.Count > 0 ? u.Count : p.UnlockClears;
                    return serverWideClears(u.RefOp) >= need;
                }
                case CampaignUnlockKind.NationControlsLocalField:
                    return CampaignRegionGroups.LocalFields(nation).Any(nationHolds);
                case CampaignUnlockKind.BeastmenControlLocalField:
                    return CampaignRegionGroups.LocalFields(nation).Any(beastmenHold);
                case CampaignUnlockKind.NationControlsNorthlandsField:
                    return CampaignRegionGroups.NorthlandsFields.Any(nationHolds);
                case CampaignUnlockKind.BeastmenControlNorthlandsField:
                    return CampaignRegionGroups.NorthlandsFields.Any(beastmenHold);
                case CampaignUnlockKind.AlliesControlStronghold:
                    return nationHolds(CampaignRegionGroups.Stronghold(nation));
                case CampaignUnlockKind.BeastmenControlStronghold:
                    return beastmenHold(CampaignRegionGroups.Stronghold(nation));
                case CampaignUnlockKind.AlliesControlRegion:
                    return alliedHold(u.Region);
                case CampaignUnlockKind.AlliesControlNorthlandsButThrone:
                    return CampaignRegionGroups.NorthlandsButThrone.All(alliedHold);
                default:
                    return false;
            }
        }

        // whether every predicate of the op holds (AND). An empty list unlocks (tier I with no gate).
        public static bool Unlocked(
            IReadOnlyList<CampaignUnlock> unlock,
            CampaignNation nation,
            CampaignOpsParams p,
            Func<int, CampaignController> controllerOf,
            Func<string, int> serverWideClears)
        {
            if (unlock == null || unlock.Count == 0) return true;
            return unlock.All(u => Holds(u, nation, p, controllerOf, serverWideClears));
        }
    }
}
