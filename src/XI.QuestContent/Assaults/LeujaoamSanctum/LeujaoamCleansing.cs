// Assault: Leujaoam Cleansing (Leujaoam Sanctum, instance 6900), a line-for-line port of
// scripts/assaults/Leujaoam_Sanctum/leujaoam_cleansing.lua (quest rework C5 A1). Objective: defeat all 15 Leujaoam
// Worms. Caedarva Mire's Runic Seal (_272.lua) enters through xi.assault.onRunicTrigger (Lua), which finds this content
// in xi.assault.contentsByZone (its table, ZoneHost.AssaultScripts) when the char has the orders, the assault current,
// assaultEntered and AssaultFailed 0 and level 50; it is also row 6900 of xi.instance.lookup (instance.lua:123), but
// onRunicTrigger takes it first, and falls to that row (registryRequirements) only when the content does not qualify.
// Every hook is InstanceAssault's (AssaultScript): onInstanceCreated spawns ID.mob.LEUJAOAM_WORM + 0 to 14 (each
// worm's death adds 1 progress: Leujaoam_Worm.lua), which completes the run at 15.
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults.LeujaoamSanctum
{
    public sealed class LeujaoamCleansing : AssaultScript
    {
        // xi.assault.mission.LEUJAOAM_CLEANSING, xi.assault.instance.LEUJAOAM_CLEANSING,
        // xi.assault.assaultArea.LEUJAOAM_SANCTUM (scripts/enum/assault.lua)
        public const int AssaultId = 1;
        public const int Instance = 6900;
        public const int Area = 0;

        public LeujaoamCleansing() : base(Content)
        {
        }

        public static readonly AssaultData Content = new AssaultData
        {
            ZoneId = Zone.LeujaoamSanctum,
            ZoneFolder = "Leujaoam_Sanctum",
            InstanceName = "leujaoam_cleansing",
            AssaultId = AssaultId,
            InstanceId = Instance,
            AssaultArea = Area,
            RequiredOrders = KeyItem.LeujaoamAssaultOrders,

            RuneOfReleasePos = (476.000, 8.479, 40.000, 49),
            AncientBoxPos = (476.000, 8.479, 39.000, 49),
            ReleasePos = (8, 8),

            SuggestedLevel = 50,
            BasePoints = 1000,
            RequiredProgress = 15,

            Entrance = new AssaultEntrance(Instance, new[] { 140, 1, -4, 0, 50, 0, 1 }, (140, 4), (147, 0)),

            Mobs = new[]
            {
                new AssaultGroup(Mob.LeujaoamSanctum.LEUJAOAM_WORM, 14),
            },

            AppraisalReward = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.UnappraisedRing, 7000 },
                    { Item.UnappraisedBox, 3000 },
                },
            },

            BonusLoot = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.Remedy, 10000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 5000 },
                    { Item.Remedy, 5000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 1000 },
                    { Item.None, 9000 },
                },
            },
        };
    }
}
