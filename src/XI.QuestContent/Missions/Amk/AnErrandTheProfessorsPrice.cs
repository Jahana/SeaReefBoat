// An Errand! The Professor's Price (A Moogle Kupo d'Etat Mission 6, Log ID 10, Mission ID 5), a line-for-line port of
// scripts/missions/amk/06_An_Errand_The_Professors_Price.lua (quest rework C3 A2). qm1 !pos 420 -10 745 194;
// Shantotto !pos 122 -2 112 239. Three sections:
// - AMK current at this mission or later, status 0, no Ripe Starfruit: Shantotto plays 508; Outer Horutoto Ruins' qm1,
//   with any one of the four Cardian orbs, plays 100, else IF_HAD_ORBS with the four orbs; 100's finish on option 1
//   starts the Cardians' fight (beginCardianFight): each orb held is taken and lifts its mod's immunity (0), each
//   missing one keeps it (-10000); four orbs taken: five Custom Cardians, three: ten, else fifteen, from
//   CUSTOM_CARDIAN_OFFSET; xi.confrontation.start pops them at qm1 with a 35 yalm limit, then each spawned Cardian
//   gets the four mods. When the confrontation is won, onWin runs for each of its chars: the first Cardian (if it
//   exists) speaks INITIATING_TRANSMISSION to the char (messageText), then the Ripe Starfruit and the Peach Coral Key.
// - current at this mission or later, status 0, the Ripe Starfruit, no zone needed: Shantotto plays 507 (0, the gil,
//   0 with 5000 gil or more, else 1); its finish on option 0 sets needToZone, on option 1 takes 5000 gil and the
//   starfruit and sets status 1; qm1 answers CANNOT_ENTER_BATTLEFIELD with the starfruit, at priority 1000.
// - this mission current, status 1: Shantotto plays 509; Upper Jeuno's Inconspicuous Door plays 10182 with the AMK 7
//   digging zone's cutscene (xi.amk.helpers.getDiggingZone, which rolls and saves the zone when none is set, and
//   digSites[zone].eventID); its finish completes the mission (Shock! Arrant Abuse of Authority next).
// Kept as the Lua has it: the first two sections hold for any later AMK mission too (>=), so a char at AMK 7 or later
// with status 0 can fight and pay again (and the pay sets that mission's status 1); the pay takes 5000 gil whatever
// the char holds (delGil fails and logs with less, the starfruit and the status go on); option 1 with one or two orbs
// spawns fifteen; the mods are set on each Cardian by id after the pop, a missing mob skipped; the onWin closure's
// first Cardian is CUSTOM_CARDIAN_OFFSET; 10182's finish reads no option and ignores mission:complete's answer; the
// Lua's "Test and make sure this works" TODO on the orb table.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class AnErrandTheProfessorsPrice : MissionScript
    {
        public AnErrandTheProfessorsPrice() : base(XI.Quests.MissionLog.AMK, "AN_ERRAND_THE_PROFESSORS_PRICE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/06_An_Errand_The_Professors_Price";

        // TODO: Test and make sure this works
        // keyItem, mod (immune value 0, vulnerable value -10000)
        static readonly (int KeyItem, string Mod)[] OrbKeyItems =
        {
            (KeyItem.OrbOfSwords, "SLASH_SDT"),
            (KeyItem.OrbOfCups, "IMPACT_SDT"),
            (KeyItem.OrbOfBatons, "PIERCE_SDT"),
            (KeyItem.OrbOfCoins, "UDMGMAGIC"),
        };

        // beginCardianFight(player, npc): the orbs counted and taken, the Cardians popped, their mods set
        static void BeginCardianFight(IQuestContext q, QuestCallback onWin)
        {
            int numToSpawn = 15;

            var modsToAdd = new System.Collections.Generic.List<(string Mod, int Value)>();

            // Count KI's so we know how many Cardians to spawn
            int removedKIs = 0;
            foreach (var (keyItemId, immunity) in OrbKeyItems)
            {
                if (q.Player.HasKeyItem(keyItemId))
                {
                    modsToAdd.Add((immunity, 0));

                    q.Player.DelKeyItem(keyItemId);
                    removedKIs = removedKIs + 1;
                }
                else
                {
                    modsToAdd.Add((immunity, -10000));
                }
            }

            if (removedKIs == 3)
            {
                numToSpawn = 10;
            }
            else if (removedKIs == 4)
            {
                numToSpawn = 5;
            }

            var cardianIds = new System.Collections.Generic.List<int>();
            int first = q.Player.MobIdOf(Mob.OuterHorutotoRuins.CUSTOM_CARDIAN_OFFSET);
            for (int cardianId = first; cardianId <= first + numToSpawn - 1; cardianId++)
            {
                cardianIds.Add(cardianId);
            }

            // Spawn mobs and start battle; confrontation gives warning down the stairs, 35 yalms away from starting npc
            q.Player.ConfrontationStart(cardianIds, onWin, 35);

            // Apply mods
            foreach (int mobId in cardianIds)
            {
                q.Player.MobSetModsById(mobId, modsToAdd.ToArray());
            }
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.ShockArrantAbuseOfAuthority,
            });

            // params.onWin(wPlayer): send individually to each confrontation member
            var onWin = b.Callback("onWin", q =>
            {
                q.Player.MessageTextFromMob(Zone.OuterHorutotoRuins, Mob.OuterHorutotoRuins.CUSTOM_CARDIAN_OFFSET,
                                            Text.OuterHorutotoRuins.INITIATING_TRANSMISSION);

                q.Player.GiveKeyItem(KeyItem.RipeStarfruit);
                q.Player.GiveKeyItem(KeyItem.PeachCoralKey);
            });

            // Go get the Starfruit
            b.State(current: null, status: 0, when: q =>
                    q.Player.CurrentMission(MissionLog.Amk) >= Mission.Amk.AnErrandTheProfessorsPrice &&
                    !q.Player.HasKeyItem(KeyItem.RipeStarfruit))
                .Npc(Zone.WindurstWalls, Npc.WindurstWalls.Shantotto)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(508);
                })
                .Npc(Zone.OuterHorutotoRuins, Npc.OuterHorutotoRuins.qm1)
                // Only need one KI orb to start fight
                .OnTrigger(q =>
                {
                    if (
                        q.Player.HasKeyItem(KeyItem.OrbOfSwords) ||
                        q.Player.HasKeyItem(KeyItem.OrbOfCups) ||
                        q.Player.HasKeyItem(KeyItem.OrbOfBatons) ||
                        q.Player.HasKeyItem(KeyItem.OrbOfCoins))
                    {
                        // Prompt to start the fight
                        return QuestReply.ProgressEvent(100);
                    }
                    else
                    {
                        // Remind that orbs are needed
                        return QuestReply.MessageSpecial(Text.OuterHorutotoRuins.IF_HAD_ORBS, KeyItem.OrbOfSwords,
                                                         KeyItem.OrbOfCups, KeyItem.OrbOfBatons, KeyItem.OrbOfCoins);
                    }
                })
                .OnEventFinish(Zone.OuterHorutotoRuins, 100, q =>
                {
                    // Violence was chosen, start fight
                    if (q.Option == 1)
                    {
                        BeginCardianFight(q, onWin);
                    }
                });

            // Got the Starfruit
            b.State(current: null, status: 0, when: q =>
                    q.Player.CurrentMission(MissionLog.Amk) >= Mission.Amk.AnErrandTheProfessorsPrice &&
                    q.Player.HasKeyItem(KeyItem.RipeStarfruit) &&
                    !q.Player.NeedToZone)
                .Npc(Zone.WindurstWalls, Npc.WindurstWalls.Shantotto)
                .OnTrigger(q =>
                {
                    int hasGil = q.Player.Gil >= 5000 ? 0 : 1;
                    return QuestReply.ProgressEvent(507, 0, q.Player.Gil, hasGil);
                })
                .OnEventFinish(Zone.WindurstWalls, 507, q =>
                {
                    if (q.Option == 0) // Dont Pay
                    {
                        q.Player.SetNeedToZone(true);
                    }
                    else if (q.Option == 1) // Pay
                    {
                        q.Player.DelGil(5000);
                        q.Player.DelKeyItem(KeyItem.RipeStarfruit);
                        q.Player.SetMissionStatus(MissionLog.Amk, 1);
                    }
                })
                .Npc(Zone.OuterHorutotoRuins, Npc.OuterHorutotoRuins.qm1)
                .OnTrigger(q =>
                {
                    return QuestReply.MessageSpecial(Text.OuterHorutotoRuins.CANNOT_ENTER_BATTLEFIELD,
                                                     KeyItem.RipeStarfruit).SetPriority(1000);
                });

            // Watch Shantotto uncurse the moogle and get digging instructions
            b.State(current: true, status: 1)
                .Npc(Zone.WindurstWalls, Npc.WindurstWalls.Shantotto)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(509);
                })
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    int diggingZone = q.Player.AmkDiggingZone();
                    int diggingZoneCsId = q.Player.AmkDigSiteEventId(diggingZone);
                    return QuestReply.ProgressEvent(10182, diggingZoneCsId);
                })
                .OnEventFinish(Zone.UpperJeuno, 10182, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
