// Assault: Imperial Agent Rescue (Mamool Ja Training Grounds, instance 6600), a line-for-line port of
// scripts/assaults/Mamool_Ja_Training_Grounds/imperial_agent_rescue.lua (quest rework C5 A1). Objective: rescue the
// agent. TODO (the Lua's): gates should be untargetable. Bhaflau Thickets' Runic Seal enters through
// xi.assault.onRunicTrigger (Lua), which finds this content in xi.assault.contentsByZone (its table,
// ZoneHost.AssaultScripts) when the char has the orders, the assault current, assaultEntered and AssaultFailed 0 and
// level 50. The hooks are InstanceAssault's (AssaultScript) but onInstanceCreated: InstanceAssault's, then
// ID.mob.MAMOOL_JA_WARDER_WHM to ID.mob.DILAPIDATED_GATE + 2 spawned but the pets, Brujeel hidden behind one of the
// three Pot Hatches (math.randomInt). The content's two functions other scripts call through
// xi.assault.contents[IMPERIAL_AGENT_RESCUE] (the bridge's closures on the content table): onHatchTrigger (the hatches'
// _jul/_jum/_jun.lua: the hatch opened; Brujeel's hatch shows him, his lines on timers and, at 31 s, progress 1, which
// completes the run) and findGate (the Warders' mob scripts: the first live Dilapidated Gate within 10 the mob faces).
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults.MamoolJaTrainingGrounds
{
    public sealed class ImperialAgentRescue : AssaultScript
    {
        // xi.assault.mission.IMPERIAL_AGENT_RESCUE, xi.assault.instance.IMPERIAL_AGENT_RESCUE,
        // xi.assault.assaultArea.MAMOOL_JA_TRAINING_GROUNDS (scripts/enum/assault.lua)
        public const int AssaultId = 11;
        public const int Instance = 6600;
        public const int Area = 1;

        // xi.animation.NONE, xi.status.CUTSCENE_ONLY, xi.magic.spell.WARP (scripts/enum)
        public const int AnimationNone = 0;
        public const int StatusCutsceneOnly = 6;
        public const int SpellWarp = 261;

        private const int ZoneId = Zone.MamoolJaTrainingGrounds;

        public ImperialAgentRescue() : base(Content)
        {
        }

        public static readonly AssaultData Content = new AssaultData
        {
            ZoneId = ZoneId,
            ZoneFolder = "Mamool_Ja_Training_Grounds",
            InstanceName = "imperial_agent_rescue",
            AssaultId = AssaultId,
            InstanceId = Instance,
            AssaultArea = Area,
            RequiredOrders = KeyItem.MamoolJaAssaultOrders,

            RuneOfReleasePos = (220.000, 1.465, -504.999, 0),
            AncientBoxPos = (220.000, 1.619, -502.999, 0),
            ReleasePos = (9, 8),

            SuggestedLevel = 60,
            BasePoints = 1100,
            RequiredProgress = 1,

            Entrance = new AssaultEntrance(Instance, new[] { 505, 11, -4, 0, 60, 0, 1 }, (505, 4), (511, 0)),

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
                    { Item.HiPotionP2, 10000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionTank, 5000 },
                    { Item.None, 5000 },
                },
            },
        };

        // agentRooms: the hatch (an ID.npc key) and Brujeel's place behind it
        public static readonly IReadOnlyList<(string Hatch, double X, double Y, double Z, int Rot)> AgentRooms = new[]
        {
            ("_JUL", 183.865, 0.682, -583.247, 187),
            ("_JUM", 268.967, 0.884, -582.156, 124),
            ("_JUN", 219.108, -0.174, -414.769, 11),
        };

        public override void OnInstanceCreated(IInstanceContext q)
        {
            base.OnInstanceCreated(q);

            var e = q.Facet<IAssaultEngine>();
            var instance = q.Instance;
            int first = AssaultFramework.MobId(q, ZoneId, Mob.MamoolJaTrainingGrounds.MAMOOL_JA_WARDER_WHM);
            int gates = AssaultFramework.MobId(q, ZoneId, Mob.MamoolJaTrainingGrounds.DILAPIDATED_GATE);
            for (int mobId = first; mobId <= gates + 2; mobId++)
            {
                if (!AssaultFramework.HasMaster(e, mobId, instance))
                {
                    q.Engine.SpawnMob(mobId, instance);
                }
            }

            var chosenRoom = AgentRooms[e.RandomInt(1, AgentRooms.Count) - 1];
            var brujeel = AssaultFramework.NpcOrNil(e, ZoneId, "BRUJEEL", instance);

            if (brujeel == null)
            {
                return;
            }

            instance.SetLocalVar("brujeelHatch", AssaultFramework.NpcId(e, ZoneId, chosenRoom.Hatch));
            e.SetPos(brujeel, chosenRoom.X, chosenRoom.Y, chosenRoom.Z, chosenRoom.Rot);
            e.SetStatus(brujeel, AssaultFramework.StatusDisappear);
        }

        public override IReadOnlyList<string> ContentFunctions { get; } = new[] { "onHatchTrigger", "findGate" };

        // content.onHatchTrigger(player, npc)
        public override void OnHatchTrigger(IInstanceContext q)
        {
            var e = q.Facet<IAssaultEngine>();
            var npc = q.Npc;
            var instance = e.NpcInstance(npc);

            npc.SetAnimation(AssaultFramework.AnimationOpenDoor);
            e.SetUntargetable(npc, true);

            if (npc.Id != instance.LocalVar("brujeelHatch"))
            {
                return;
            }

            instance.SetLocalVar("brujeelHatch", 0);

            var brujeel = AssaultFramework.NpcOrNil(e, ZoneId, "BRUJEEL", instance);

            if (brujeel == null)
            {
                return;
            }

            e.EntityAnimationPacket(brujeel, "STATUS_VISIBLE");

            // ID.text.BRUJEEL_TEXT: read here, not when each timer runs (the zone's text table does not change)
            int text = AssaultFramework.Text(q, ZoneId, "BRUJEEL_TEXT");
            e.Timer(brujeel, 2000, Shown);
            e.Timer(brujeel, 7000, Line, text);
            e.Timer(brujeel, 8000, Still);
            e.Timer(brujeel, 10000, Line, text + 1);
            e.Timer(brujeel, 15000, Line, text + 2);
            e.Timer(brujeel, 18000, Line, text + 3);
            e.Timer(brujeel, 20000, Warp);
            e.Timer(brujeel, 24000, Line, text + 4);
            e.Timer(brujeel, 25000, Line, text + 5);
            e.Timer(brujeel, 31000, Rescued);
        }

        // Brujeel's timers (onHatchTrigger's functions), each with the timer's brujeelArg
        private static readonly AssaultTimer Shown = new AssaultTimer("shown",
            (t, brujeelArg, _) => t.SetStatus(brujeelArg, AssaultFramework.StatusNormal));
        private static readonly AssaultTimer Line = new AssaultTimer("line",
            (t, brujeelArg, textId) => t.MessageText(brujeelArg, brujeelArg, textId));
        private static readonly AssaultTimer Still = new AssaultTimer("still",
            (t, brujeelArg, _) => brujeelArg.SetAnimation(AnimationNone));
        private static readonly AssaultTimer Warp = new AssaultTimer("warp",
            (t, brujeelArg, _) => t.IndependentAnimation(brujeelArg, brujeelArg, SpellWarp, 0));
        private static readonly AssaultTimer Rescued = new AssaultTimer("rescued", (t, brujeelArg, _) =>
        {
            t.SetStatus(brujeelArg, StatusCutsceneOnly);
            // the Lua's captured instance: the hatch's, which is Brujeel's
            t.NpcInstance(brujeelArg).SetProgress(1);
        });

        public override IReadOnlyList<AssaultTimer> Timers { get; } = new[] { Shown, Line, Still, Warp, Rescued };

        // content.findGate(mob)
        public override IBattlefieldMob FindGate(IInstanceContext q, IBattlefieldMob mob)
        {
            var e = q.Facet<IAssaultEngine>();
            var instance = e.MobInstance(mob);
            int gates = AssaultFramework.MobId(q, ZoneId, Mob.MamoolJaTrainingGrounds.DILAPIDATED_GATE);

            for (int gateId = gates; gateId <= gates + 2; gateId++)
            {
                var gate = e.Mob(gateId, instance);

                if (gate != null &&
                    gate.IsAlive &&
                    mob.CheckDistance(gate) <= 10 &&
                    e.IsFacing(mob, gate))
                {
                    return gate;
                }
            }

            return null;
        }
    }
}
