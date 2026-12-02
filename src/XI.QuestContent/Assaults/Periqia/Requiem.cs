// Assault: Requiem (Periqia, instance 5602), a line-for-line port of scripts/assaults/Periqia/requiem.lua (quest
// rework C5 A1). Objective: destroy the undead. Caedarva Mire's Runic Seal (_273.lua) enters through
// xi.assault.onRunicTrigger (Lua), which finds this content in xi.assault.contentsByZone (its table,
// ZoneHost.AssaultScripts) when the char has the orders, the assault current, assaultEntered and AssaultFailed 0 and
// level 50; it is also row 5602 of xi.instance.lookup (instance.lua), but onRunicTrigger takes it first, and falls to
// that row (registryRequirements) only when the content does not qualify. The hooks are InstanceAssault's
// (AssaultScript) but onInstanceCreated: InstanceAssault's (the rune, the lockbox, the two wall NPCs opened, the
// lockbox's listener), then ID.mob.PUTRID_IMMORTAL_GUARD + 0 to 22 spawned but the pets (the Draugars' Wyverns, spawned
// by their masters), then five doors closed. Each undead's death adds 1 progress (its mob script), which completes the
// run at 18.
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults.Periqia
{
    public sealed class Requiem : AssaultScript
    {
        // xi.assault.mission.REQUIEM, xi.assault.instance.REQUIEM, xi.assault.assaultArea.PERIQIA
        // (scripts/enum/assault.lua)
        public const int AssaultId = 32;
        public const int Instance = 5602;
        public const int Area = 3;

        // xi.animation.CLOSE_DOOR (scripts/enum/animation.codegen.lua)
        public const int AnimationCloseDoor = 9;

        public Requiem() : base(Content)
        {
        }

        public static readonly AssaultData Content = new AssaultData
        {
            ZoneId = Zone.Periqia,
            ZoneFolder = "Periqia",
            InstanceName = "requiem",
            AssaultId = AssaultId,
            InstanceId = Instance,
            AssaultArea = Area,
            RequiredOrders = KeyItem.PeriqiaAssaultOrders,

            RuneOfReleasePos = (-490.000, -9.695, -329.000, 0),
            AncientBoxPos = (-490.000, -9.985, -326.000, 0),
            ReleasePos = (5, 9), // "Unlocking Rune of Release (F-9)"

            WallNpcs = new[] { "_JKH", "_JKI" },

            SuggestedLevel = 70,
            BasePoints = 1000,
            RequiredProgress = 18, // Every undead except the Draugar's Wyvern pets

            Entrance = new AssaultEntrance(Instance, new[] { 143, 32, -4, 0, 70, 0, 1 }, (143, 4), (147, 0)),

            AppraisalReward = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.UnappraisedBox, 4000 },
                    { Item.UnappraisedGloves, 2000 },
                    { Item.UnappraisedPolearm, 2000 },
                    { Item.UnappraisedAxe, 2000 },
                },
            },

            BonusLoot = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 5000 },
                    { Item.None, 5000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiEtherTank, 1000 },
                    { Item.None, 9000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiReraiser, 5000 },
                    { Item.None, 5000 },
                },
            },
        };

        public override void OnInstanceCreated(IInstanceContext q)
        {
            base.OnInstanceCreated(q);

            var e = q.Facet<IAssaultEngine>();
            var instance = q.Instance;
            int first = q.Engine.ZoneMobId(Zone.Periqia, Mob.Periqia.PUTRID_IMMORTAL_GUARD) ??
                        throw new System.InvalidOperationException("ID.mob.PUTRID_IMMORTAL_GUARD is nil");
            for (int mobId = first; mobId <= first + 22; mobId++)
            {
                // Any pets are skipped and spawned by their masters.
                if (!AssaultFramework.HasMaster(e, mobId, instance))
                {
                    q.Engine.SpawnMob(mobId, instance);
                }
            }

            foreach (string door in new[] { "_1KH", "_1KT", "_JK5", "_JK6", "_JK7" })
            {
                AssaultFramework.NpcOf(e, Zone.Periqia, door, instance).SetAnimation(AnimationCloseDoor);
            }
        }
    }
}
