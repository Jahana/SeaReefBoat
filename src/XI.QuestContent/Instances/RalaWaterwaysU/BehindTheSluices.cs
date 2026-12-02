// Behind the Sluices, the instance (Rala Waterways [U], instance 25900, !instance 25900), a line-for-line port of
// scripts/zones/Rala_Waterways_U/instances/behind_the_sluices.lua (quest rework C5 P1). The SoA mission Behind the
// Sluices (Missions/Soa/BehindTheSluices.cs) sends the char here; the Antiquated Sluice Gate's own script enters
// through xi.instance (Lua, instance.lua's lookup row 25900). registryRequirements: the Waterway Facility Crank and SoA
// status 2; entryRequirements: the crank. onInstanceCreated spawns Arciela and the five after her (ID.mob.ARCIELA_BTS +
// 0 to 5); onInstanceCreatedCallback is xi.instance's; afterInstanceRegister takes the crank (KEYITEM_LOST). Each
// second onInstanceTimeUpdate counts the dead enemies (every mob above Arciela's id) and completes the run at four,
// steps each enemy's custom weapon skill state (CUSTOM_WS_STATE: 0 a target and 1000 TP, 1 a random char given 1800
// enmity, 2 the ability used within 3 yalms; Mistdagger, ARCIELA_BTS + 2, gets HP_STANDBACK 0 on leaving state 0 and
// 100 on using the ability) and, once FIGHT_STARTED (the enemies' onMobEngage), has Arciela assist at random.
// onInstanceFailure (Arciela's death, Arciela.lua, or xi.instance.clearInstance) sends each char of the run to the gate
// in Rala Waterways;
// onInstanceComplete plays 1000 for each and sets status 3 for one on this mission at status 2.
// Kept as the Lua has it: the dead are counted mob by mob, so the run completes at the fourth dead enemy met and again
// at each later mob of the same loop, and again every second after (each a new onInstanceComplete: 1000 refused while
// open, the status set only once); onInstanceProgressUpdate is an empty function, a field the engine calls (no script
// of the zone sets progress); in state 2 a mob that lost its target calls checkDistance on nil, which the binding
// logs ("checkDistance : invalid inputs.") and answers 0 (lua_base_entity.cpp's ShowError, then 0.0f), so it uses its
// ability at distance 0 and goes back to state 0 (Mistdagger's standback 100).
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.RalaWaterwaysU
{
    public sealed class BehindTheSluices : InstanceScript
    {
        public BehindTheSluices() : base(25900, "Rala_Waterways_U", "behind_the_sluices") { }

        const int SoaLog = MissionLog.Soa;
        // xi.mobMod.HP_STANDBACK (scripts/enum/mob_mod.codegen.lua:63)
        public const int MobModHpStandback = 56;
        // xi.ally.ASSIST_RANDOM (scripts/globals/allyassist.lua:6)
        public const int AssistRandom = 2;
        // instanceObject.onInstanceFailure's setPos: the Antiquated Sluice Gate in Rala Waterways
        public const double FailX = -529.361, FailY = -7.000, FailZ = 59.988;
        public const int FailRot = 0;

        // ID.mob.ARCIELA_BTS (zones[xi.zone.RALA_WATERWAYS_U]); nil raises, as the Lua's arithmetic on it does
        static int ArcielaBts(IInstanceContext q) =>
            q.Engine.ZoneMobId(Zone.RalaWaterwaysU, "ARCIELA_BTS") ??
            throw new System.InvalidOperationException("ID.mob.ARCIELA_BTS is nil");

        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.HasKeyItem(KeyItem.WaterwayFacilityCrank) && q.Player.MissionStatus(SoaLog) == 2;

        // TODO in the Lua: past this mission
        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.HasKeyItem(KeyItem.WaterwayFacilityCrank);

        public override void OnInstanceCreated(IInstanceContext q)
        {
            for (int i = 0; i <= 5; i++)
            {
                q.Engine.SpawnMob(ArcielaBts(q) + i, q.Instance);
            }
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            q.Player.MessageSpecial(q.Text.Id(Text.RalaWaterwaysU.KEYITEM_LOST), KeyItem.WaterwayFacilityCrank);
            q.Player.DelKeyItem(KeyItem.WaterwayFacilityCrank);
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed)
        {
            // Custom MobSkill logic for enemies
            int enemiesDefeated = 0;

            var chars = q.Instance.Chars();
            var mobs = q.Instance.Mobs();

            foreach (var mob in mobs)
            {
                // Mobs
                if (mob.Id > ArcielaBts(q))
                {
                    if (mob.IsDead)
                    {
                        enemiesDefeated = enemiesDefeated + 1;
                    }

                    if (enemiesDefeated == 4)
                    {
                        q.Instance.Complete();
                    }

                    int mistDaggerId = ArcielaBts(q) + 2;

                    uint wsState = mob.LocalVar("CUSTOM_WS_STATE");
                    switch (wsState)
                    {
                        // Normal mode
                        case 0:
                        {
                            // NOTE: Regular WSs might get through during low HP
                            var target = mob.GetTarget();
                            if (target != null && mob.TP >= 1000)
                            {
                                // Turn off Mistdaggers STANDBACK
                                if (mob.Id == mistDaggerId)
                                {
                                    mob.SetMobMod(MobModHpStandback, 0);
                                }

                                mob.SetLocalVar("CUSTOM_WS_STATE", 1);
                            }

                            break;
                        }

                        // Set new target
                        case 1:
                        {
                            var newTarget = q.Engine.RandomEntry(chars);
                            if (newTarget != null)
                            {
                                mob.AddEnmity(newTarget, 0, 1800); // Same VE as Provoke
                                mob.UpdateTarget();
                                mob.SetLocalVar("CUSTOM_WS_STATE", 2);
                            }

                            break;
                        }

                        // Get in range and try to WS that target
                        case 2:
                        {
                            var target = mob.GetTarget();
                            if (mob.CheckDistance(target) < 3)
                            {
                                mob.UseMobAbility();
                                mob.SetLocalVar("CUSTOM_WS_STATE", 0);

                                // Reset Mistdaggers STANDBACK
                                if (mob.Id == mistDaggerId)
                                {
                                    mob.SetMobMod(MobModHpStandback, 100);
                                }
                            }

                            break;
                        }
                    }
                }
                else // Arciela
                {
                    if (q.Instance.LocalVar("FIGHT_STARTED") == 1)
                    {
                        q.Engine.StartAssist(mob, AssistRandom);
                    }
                }
            }
        }

        public override void OnInstanceFailure(IInstanceContext q)
        {
            foreach (var v in q.Instance.Chars())
            {
                v.SetPos(FailX, FailY, FailZ, FailRot, Zone.RalaWaterways);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            foreach (var v in q.Instance.Chars())
            {
                v.StartEvent(1000);

                bool onThisMission = v.CurrentMission(SoaLog) == Mission.Soa.BehindTheSluices;
                bool onThisFight = v.MissionStatus(SoaLog) == 2;
                if (onThisMission && onThisFight)
                {
                    v.SetMissionStatus(SoaLog, 3);
                }
            }
        }
    }
}
