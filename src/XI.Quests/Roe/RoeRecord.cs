using System;
using System.Collections.Generic;

namespace XI.Quests
{
    [Flags]
    public enum RoeFlags : byte
    {
        None = 0, Repeat = 1, Retro = 2, Unity = 4, Timed = 8, Daily = 16, Weekly = 32, Hidden = 64,
        // the (M) records (C# only, the C++ has none): reset on the month's reset day, offered in their rotation months
        Monthly = 128,
    }

    // the record's check: Master runs reqs; the others are the 16 records' own functions, one form each
    public enum RoeCheckForm : byte
    {
        Master, MainLevel, Sparks, ItemLevel, QuestEither, ProgressDmg, ProgressHeal, ProgressExp, FameLevel,
    }

    // a test's own check (XI.Verify.Roe.Live, XI.Verify.Capacity.Live): true when the record's check passes
    public delegate bool RoeCheck(IRoeFacts player, RoeParams p);

    // an element of reward.item: a number ({ id }) when Qty is null, a pair ({ { id, qty } }) otherwise.
    // Either gives Qty items (a number, one); the line that names it goes by that count, not the form: ROE_BONUS_ITEM
    // for one ({ id } or { { id, 1 } }), ROE_BONUS_ITEM_PLURAL past one
    public readonly struct RoeItem
    {
        public int Id { get; }
        public int? Qty { get; }

        private RoeItem(int id, int? qty)
        {
            Id = id;
            Qty = qty;
        }

        public static RoeItem Of(int id) => new RoeItem(id, null);
        public static RoeItem Of(int id, int qty) => new RoeItem(id, qty);
    }

    // the reqs table: each member's Lua key is in RoeRecordDump; null or false is a key the record does not have
    public sealed class RoeReqs
    {
        public int[] MobId { get; init; }
        public string[] MobName { get; init; }
        public bool MobXp { get; init; }
        public int[] MobSpecies { get; init; }
        public int[] MobFamily { get; init; }
        public int[] MobSystem { get; init; }
        // the Trust Ascension Slot records (1093/1094): the defeated mob's level must be at least this. Reads
        // IRoeMob.Level (the killed mob's MLvl)
        public int? MobLevel { get; init; }
        public int? DmgMin { get; init; }
        public int? DmgMax { get; init; }
        public int? AtkType { get; init; }
        public int? HealMin { get; init; }
        public int[] Zone { get; init; }
        public int[] ZoneNot { get; init; }
        public int[] ItemId { get; init; }
        public bool LevelSync { get; init; }
        public (int Job, int Level)? JobLvl { get; init; }
        public (int Log, int Id)? QuestComplete { get; init; }
        public (int Log, int Id)? MissionComplete { get; init; }
        public int? UnityLeader { get; init; }
        public int? SkillType { get; init; }
        public bool Monipulator { get; init; }
        // the fishing records (trigger SUCCESSFUL_FISH): the xi.region the catch must be in, and the rod that must be
        // equipped (Lu Shang's). region reads IRoeFacts.RegionId, rodID reads IRoeFacts.EquippedRod
        public int? Region { get; init; }
        public int? RodId { get; init; }
        // the small/big (1002/1003) and salt/fresh (1008/1009) catch records: the landed fish's size (big = not
        // FISHINGSIZETYPE_SMALL) and water_type (0 fresh, 1 salt), both per-catch on the SUCCESSFUL_FISH payload.
        // FishBig reads RoeParams.FishBig, FishWater reads RoeParams.FishWater (fishing_fish.water_type, as C++ loads it)
        public bool? FishBig { get; init; }
        public int? FishWater { get; init; }
        // the "Vanquish Multiple Enemies (UC)" records (3002/3011/3020/3029/3038/3047): the kill counts only while the
        // player's own Unity-leader (UC) trust is summoned. Reads IRoeFacts.UnityTrustActive (the live PTrusts list)
        public bool UnityTrust { get; init; }
        // the Trust Ascension Slot records (1093/1094): the player must have at least this many alter egos (summoned
        // trusts) in the party. Reads IRoeFacts.AlterEgoCount (the live PTrusts count)
        public int? AlterEgo { get; init; }
        // read by a check form, never by masterCheck, which has no such check and fails on them
        public int? MJobLvl { get; init; }
        public int? CollectSparks { get; init; }
        public int? HasItemLevel { get; init; }
    }

    public sealed class RoeReward
    {
        public IReadOnlyList<RoeItem> Item { get; init; }
        public int? KeyItem { get; init; }
        public int? Sparks { get; init; }
        public int? Exp { get; init; }
        public int? Accolades { get; init; }
        public int? Capacity { get; init; }
        // a one-time guild-points reward: (guild id, points). The fishing Region records (1023-1037) award
        // (Guild.Fishing, 2500). Applied by CompleteRecord via AddPoints to the guild's char_points column.
        public (int Guild, int Amount)? GuildPoints { get; init; }
        // deeds of heroism (char_points.deeds, the A.M.A.N. Validator's currency): the monthly records' 10 (C# only)
        public int? Deeds { get; init; }
    }

    public sealed class RoeRecord
    {
        public RoeRecord(int id) => Id = id;

        public int Id { get; }
        public int Trigger { get; init; }             // 0: none
        public int Goal { get; init; } = 1;
        public int Increment { get; init; } = 1;
        public int Notify { get; init; } = 1;
        public RoeFlags Flags { get; init; }
        // (C# only, the Lua and the C++ have none) completes at the completion of its Reqs.QuestComplete quest though not
        // in the char's active slots (30 taken + the timed one): retail's Level Cap Increase records, which the server
        // holds in a system slot of the 0x111 (slot 42), never taken by the player, and completes at the quest's finish
        // (706 / 707 / 708 in the captures). Not in RoeRecordDump: the dump is the Lua's records
        public bool Auto { get; init; }
        public RoeCheckForm Check { get; init; }
        // the two quests of RoeCheckForm.QuestEither: (log, id) each
        public (int Log, int First, int Second) EitherQuest { get; init; }
        // the fame area and the rank it must reach, for RoeCheckForm.FameLevel
        public (int Area, int Rank) FameReq { get; init; }
        public RoeReqs Reqs { get; init; } = new RoeReqs();
        public RoeReward Reward { get; init; } = new RoeReward();
        // test only: runs in place of Check
        public RoeCheck TestCheck { get; init; }
    }
}
