// Let Sleeping Dogs Die (Qu'Bia Arena, BCNM30, Sky Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/let_sleeping_dogs_die.lua (quest rework C3, B5). A plain Battlefield: index 10, 30
// minutes for 6, level cap 30, the Sky Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb
// refused (ORB_IS_CRACKED), Burning_Circle the exit. Capelthwaite, Freybug, Rongeur_Dos and Guytrash are the essential
// mobs, whose deaths open the armoury crate with the 8 loot groups below. onBattlefieldTick (after the base tick, until
// the battlefield's local var battlefieldWon is set): a dog dead 30 seconds or more (its deathTime, which its mob
// script sets at its death, against GetSystemTime) is despawned and its place kept in the battlefield's local vars
// (times 100, the signs apart), and the next tick spawns it there on another living dog's target; with no dog to bring
// back and all four dead, the four are despawned, battlefieldWon set and handleAllMonstersDefeated called. Kept as the
// Lua has it: when the four die with none to bring back, the essential group's allDeath has already called
// handleAllMonstersDefeated; the tick calls it a second time.
using System;
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class LetSleepingDogsDie : BattlefieldScript
    {
        public LetSleepingDogsDie() : base("LET_SLEEPING_DOGS_DIE") { }

        // ID.mob.CAPELTHWAITE
        const string Capelthwaite = Mob.QubiaArena.CAPELTHWAITE;

        // xi.behavior.NONE
        const int BehaviorNone = 0x00000000;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/let_sleeping_dogs_die";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.LetSleepingDogsDie,
            MaxPlayers = 6,
            LevelCap = 30,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 10,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.SkyOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            EssentialMobs = { new[] { "Capelthwaite", "Freybug", "Rongeur_Dos", "Guytrash" } },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 4000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.WolfHide, 10000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.SingersShield, 2500 },
                    { Item.WarlocksShield, 2500 },
                    { Item.MagiciansShield, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 2500 },
                    { Item.AshigaruMantle, 2500 },
                    { Item.WyvernMantle, 2500 },
                    { Item.KillerMantle, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 8000 },
                    { Item.ChunkOfIronOre, 200 },
                    { Item.ChunkOfSilverOre, 200 },
                    { Item.ChunkOfMythrilOre, 200 },
                    { Item.ChunkOfDarksteelOre, 200 },
                    { Item.IronIngot, 200 },
                    { Item.SteelIngot, 200 },
                    { Item.SilverIngot, 200 },
                    { Item.MythrilIngot, 200 },
                    { Item.ChestnutLog, 200 },
                    { Item.ElmLog, 200 },
                },
                new BattlefieldLootGroup
                {
                    { Item.RevivalTreeRoot, 2500 },
                    { Item.PetrifiedLog, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.ScrollOfAbsorbAgi, 912 },
                    { Item.ScrollOfAbsorbInt, 913 },
                    { Item.ScrollOfAbsorbVit, 912 },
                    { Item.ScrollOfMagicFinale, 913 },
                    { Item.ScrollOfErase, 450 },
                    { Item.ScrollOfUtsusemiNi, 450 },
                    { Item.ScrollOfDispel, 450 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 1000 },
                    { Item.MannequinHead, 3000 },
                    { Item.MannequinBody, 3000 },
                    { Item.MannequinHands, 3000 },
                },
            },
        };

        public override void OnBattlefieldTick(IBattlefieldContext q, int tick)
        {
            base.OnBattlefieldTick(q, tick);

            var battlefield = q.Battlefield;

            // If we have won, stop everything.
            if (battlefield.LocalVar("battlefieldWon") != 0)
            {
                return;
            }

            int baseId = q.Engine.ZoneMobId(Zone.QubiaArena, Capelthwaite).Value + (battlefield.Area - 1) * 5;
            int respawnOffset = (int)battlefield.LocalVar("respawnOffset");
            int deadCount = 0;

            // Check if any dogs are dead.
            if (respawnOffset == 0)
            {
                for (int i = 0; i <= 3; i++)
                {
                    int mobId = baseId + i;
                    var dog = q.Engine.MobById(mobId);
                    if (dog != null && !dog.IsAlive)
                    {
                        uint deathTime = dog.LocalVar("deathTime");
                        // After 30s queue respawn (a Lua number: the difference may go below 0).
                        if (deathTime > 0 && ((double)q.Engine.GetSystemTime() - deathTime) >= 30)
                        {
                            // Store position for respawn. We store them multiplied by 100 to avoid float issues.
                            double xPos = dog.XPos;
                            double yPos = dog.YPos;
                            double zPos = dog.ZPos;
                            int rPos = dog.RotPos;

                            battlefield.SetLocalVar("xPos", Math.Floor(Math.Abs(xPos) * 100));
                            battlefield.SetLocalVar("yPos", Math.Floor(Math.Abs(yPos) * 100));
                            battlefield.SetLocalVar("zPos", Math.Floor(Math.Abs(zPos) * 100));
                            battlefield.SetLocalVar("rPos", Math.Floor(rPos * 100.0));

                            battlefield.SetLocalVar("xPosSign", xPos < 0 ? 1 : 0);
                            battlefield.SetLocalVar("yPosSign", yPos < 0 ? 1 : 0);
                            battlefield.SetLocalVar("zPosSign", zPos < 0 ? 1 : 0);

                            battlefield.SetLocalVar("respawnOffset", i + 1);

                            // Despawn the dog.
                            dog.SetLocalVar("deathTime", 0);
                            dog.SetBehavior(BehaviorNone);
                            q.Engine.DespawnMob(mobId);
                            return;
                        }

                        if (deathTime > 0)
                        {
                            deadCount = deadCount + 1;
                        }
                    }
                }

                // If all four dogs are dead, cleanup and end the battle.
                if (deadCount == 4)
                {
                    for (int i = 0; i <= 3; i++)
                    {
                        int id = baseId + i;
                        var dog = q.Engine.MobById(id);
                        if (dog != null)
                        {
                            dog.SetBehavior(BehaviorNone);
                            q.Engine.DespawnMob(id);
                        }
                    }

                    battlefield.SetLocalVar("battlefieldWon", 1);
                    q.Framework.HandleAllMonstersDefeated(null);
                }

                return;
            }

            // Handle respawning dogs.
            int respawnId = baseId + respawnOffset - 1;
            var dogEntity = q.Engine.MobById(respawnId);

            if (dogEntity != null && !dogEntity.IsSpawned)
            {
                double x = battlefield.LocalVar("xPos") / 100 * (1 - 2 * battlefield.LocalVar("xPosSign"));
                double y = battlefield.LocalVar("yPos") / 100 * (1 - 2 * battlefield.LocalVar("yPosSign"));
                double z = battlefield.LocalVar("zPos") / 100 * (1 - 2 * battlefield.LocalVar("zPosSign"));
                double r = battlefield.LocalVar("rPos") / 100;

                // Spawn the dog, set its position and update enmity.
                q.Engine.SpawnMob(respawnId);
                dogEntity.SetPos(x, y, z, (int)r);

                // Check if any other dogs have a target and update the spawned dog to that target.
                for (int i = 0; i <= 3; i++)
                {
                    int otherDogId = baseId + i;
                    if (otherDogId != respawnId)
                    {
                        var otherDog = q.Engine.MobById(otherDogId);
                        if (otherDog != null && otherDog.IsAlive)
                        {
                            var target = otherDog.GetTarget();
                            if (target != null)
                            {
                                dogEntity.UpdateEnmity(target);
                                break;
                            }
                        }
                    }
                }

                // Reset Variables.
                battlefield.SetLocalVar("xPos", 0);
                battlefield.SetLocalVar("yPos", 0);
                battlefield.SetLocalVar("zPos", 0);
                battlefield.SetLocalVar("rPos", 0);
                battlefield.SetLocalVar("xPosSign", 0);
                battlefield.SetLocalVar("yPosSign", 0);
                battlefield.SetLocalVar("zPosSign", 0);
                battlefield.SetLocalVar("respawnOffset", 0);
            }
        }
    }
}
