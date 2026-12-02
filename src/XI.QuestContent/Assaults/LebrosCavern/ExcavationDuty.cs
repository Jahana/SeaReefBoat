// Assault: Excavation Duty (Lebros Cavern, instance 6300), a line-for-line port of
// scripts/assaults/Lebros_Cavern/excavation_duty.lua (quest rework C5 A1). Objective: destroy the 5 Brittle Rocks.
// Mount Zhayolm's Runic Seal (_1p3.lua) enters through xi.assault.onRunicTrigger (Lua), which finds this content in
// xi.assault.contentsByZone (its table, ZoneHost.AssaultScripts) when the char has the orders, the assault current,
// assaultEntered and AssaultFailed 0 and level 50; it is also row 6300 of xi.instance.lookup (instance.lua), but
// onRunicTrigger takes it first, and falls to that row (registryRequirements) only when the content does not qualify.
// Every hook is InstanceAssault's (AssaultScript): onInstanceCreated spawns ID.mob.VOLCANIC_BOMB + 0 to 26 (the bombs
// and the ten Brittle Rocks, five targetable ones and their silent twins: each targetable rock's death opens its door,
// despawns its twin and adds 1 progress: Brittle_Rock.lua), which completes the run at 5.
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults.LebrosCavern
{
    public sealed class ExcavationDuty : AssaultScript
    {
        // xi.assault.mission.EXCAVATION_DUTY, xi.assault.instance.EXCAVATION_DUTY,
        // xi.assault.assaultArea.LEBROS_CAVERN (scripts/enum/assault.lua)
        public const int AssaultId = 21;
        public const int Instance = 6300;
        public const int Area = 2;

        public ExcavationDuty() : base(Content)
        {
        }

        public static readonly AssaultData Content = new AssaultData
        {
            ZoneId = Zone.LebrosCavern,
            ZoneFolder = "Lebros_Cavern",
            InstanceName = "excavation_duty",
            AssaultId = AssaultId,
            InstanceId = Instance,
            AssaultArea = Area,
            RequiredOrders = KeyItem.LebrosAssaultOrders,

            RuneOfReleasePos = (49.999, -40.837, 96.999, 0),
            AncientBoxPos = (50.000, -40.070, 99.999, 0),
            ReleasePos = (5, 10),

            SuggestedLevel = 50,
            BasePoints = 1100,
            RequiredProgress = 5,

            Entrance = new AssaultEntrance(Instance, new[] { 203, 21, -4, 0, 50, 0, 1 }, (203, 4), (208, 0)),

            Mobs = new[]
            {
                new AssaultGroup(Mob.LebrosCavern.VOLCANIC_BOMB, 26),
            },

            // TODO (the Lua's): more data on loot. Box is 9/20 on current data.
            AppraisalReward = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.UnappraisedBox, 3000 },
                    { Item.UnappraisedEarring, 7000 },
                },
            },

            BonusLoot = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.Remedy, 9000 },
                    { Item.None, 1000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.Remedy, 2000 },
                    { Item.None, 8000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 4000 },
                    { Item.None, 6000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 2000 },
                    { Item.None, 8000 },
                },
            },
        };
    }
}
