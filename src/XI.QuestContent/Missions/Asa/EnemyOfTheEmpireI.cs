// Enemy of the Empire I (A Shantotto Ascension Mission 5, Log ID 11, Mission ID 4), a line-for-line port of
// scripts/missions/asa/05_Enemy_Of_The_Empire_I.lua (quest rework C3 A3). Andrause !pos 22.72 -5.13 18.51 252. Its one
// section (the ASA mission this one or later), Andrause in Norg, the mobs the vars MobOne, MobTwo and MobThree (1..23
// in MobList, 99 once its plate is traded), the plates traded the var Plates:
//   trigger: with the Black Book 240 (an event); no mobs chosen: three of the 23 picked (utils.uniqueRandomTable),
//   kept, and 237; else 238 with the plates still wanted (3, 2, 1 for 0, 1, 2 traded; nothing for more);
//   trade: no mobs chosen nothing; a trade that tradeMatches a Soul Plate whose signature is a listed mob counts the
//   plate (Found, Plates, and 99 on the mob it is), 241; a plate of another mob 242;
//   237's update: option 4 the Soultrapper, Blank Soul Plate and 2477; 1 the three names; 6 0, the two items and the
//   gil; 5 AndrauseBuy;
//   238's update: option 6 the names still wanted, then with the pick-up time past 0, the two items and the gil; 4
//   the two items; 5 AndrauseBuy;
//   241's update: the found mob's name and the ones still wanted, after updateEvent(0, n);
//   237's finish: bought (AndrauseBuy 1) with more than 800 gil, 800 gil taken, the Soultrapper given when not held,
//   then npcUtil.giveItem of { SOULTRAPPER, 12 }, AndrauseBuy 0 and the pick-up time (JstMidnight); bought with less
//   than 800 AndrauseBuy 0;
//   238's finish: as 237's, but the Soultrapper (with ITEM_OBTAINED) and twelve Blank Soul Plates (with YOU_OBTAIN)
//   added with player:addItem;
//   241's finish: the trade taken, and with three plates the mission completed (the Black Book, Enemy of the Empire
//   II next).
// Kept as the Lua has it: the trade passes tradeMatches a flat { SOUL_PLATE, 1 }, which raises on its first entry
// (q.Trade.MatchesFlat), so a trade with mobs chosen never gets past it: 241 and 242 are never played, and 241's
// update and finish never reached. 237's finish gives npcUtil.giveItem the flat { SOULTRAPPER, 12 } (meant as a
// Soultrapper and item 12, not twelve plates; the Soultrapper is held by then, so the call fails at it and gives
// nothing); exactly 800 gil takes neither arm, so AndrauseBuy stays 1; 238's names read
// MobList[99] (nil, and a raise) when the vars do not match the plates traded; the section's check is the mission
// this one or later, so a later ASA mission keeps every handler (240 with the Black Book).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class EnemyOfTheEmpireI : MissionScript
    {
        public EnemyOfTheEmpireI() : base(XI.Quests.MissionLog.ASA, "ENEMY_OF_THE_EMPIRE_I") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/05_Enemy_Of_The_Empire_I";

        // the Lua's mobList: { name, signature }, 1-based there ([n - 1] here)
        private static readonly (string Name, string Signature)[] MobList = new (string Name, string Signature)[]
        {
            ("Bigclaw", "Bigclaw"),
            ("Brook Sahagin", "BrookSahagin"),
            ("Riparian Sahagin", "RiparianSahagin"),
            ("Rivulet Sahagin", "RivuletSahagin"),
            ("Royal Leech", "RoyalLeech"),
            ("Undead Bats", "UndeadBats"),
            ("Grotto Pugil", "GrottoPugil"),
            ("Sea Bonze", "SeaBonze"),
            ("Blubber Eyes", "BlubberEyes"),
            ("Bog Sahagin", "BogSahagin"),
            ("Marsh Sahagin", "MarshSahagin"),
            ("Rock Crab", "RockCrab"),
            ("Razorjaw Pugil", "RazorjawPugil"),
            ("Sahagin Parasite", "SahaginParasite"),
            ("Swamp Sahagin", "SwampSahagin"),
            ("Devil Manta", "DevilManta"),
            ("Dire Bat", "DireBat"),
            ("Lagoon Sahagin", "LagoonSahagin"),
            ("Delta Sahagin", "DeltaSahagin"),
            ("Coastal Sahagin", "CoastalSahagin"),
            ("Mousse", "Mousse"),
            ("Robber Crab", "RobberCrab"),
            ("Shore Sahagin", "ShoreSahagin"),
        };

        // mobList[n][1]: a mob's name; an n with no entry (99, 0) raises, as the Lua's index of nil does
        private static string Name(int n) =>
            n >= 1 && n <= MobList.Length ? MobList[n - 1].Name
                : throw new System.InvalidOperationException($"attempt to index a nil value (mobList[{n}])");

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.BlackBook,
                NextLog = XI.Quests.MissionLog.ASA,
                NextMission = Mission.Asa.EnemyOfTheEmpireIi,
            });

            b.State(current: null, when: q =>
                    q.Player.CurrentMission(MissionLog.Asa) >= Mission.Asa.EnemyOfTheEmpireI)
                .Npc(Zone.Norg, Npc.Norg.Andrause)
                .OnTrade(q =>
                {
                    int mobOne = q.Mission.Var("MobOne");
                    if (mobOne == 0)
                    {
                        return null;
                    }

                    // Trading Soul Plates (the Lua's flat table: tradeMatches raises on it)
                    if (!q.Trade.MatchesFlat(Item.SoulPlate, 1))
                    {
                        return null;
                    }

                    if (!q.Trade.SlotHasItem(0))
                    {
                        return null;
                    }

                    // item:getExData() answers a table for every item, so the Lua's `not plateData` never holds
                    string signature = q.Trade.ItemExDataString(0, "signature");

                    int mobTwo = q.Mission.Var("MobTwo");
                    int mobThree = q.Mission.Var("MobThree");
                    int platesTraded = q.Mission.Var("Plates");

                    // Check if traded Soulplate is one of the requested mobs
                    for (int value = 1; value <= MobList.Length; value++)
                    {
                        if (MobList[value - 1].Signature == signature)
                        {
                            q.Mission.SetVar("Found", value);
                            q.Mission.SetVar("Plates", platesTraded + 1);

                            // Assign 99 to traded mob's var to mark it as completed
                            if (value == mobOne)
                            {
                                q.Mission.SetVar("MobOne", 99);
                            }
                            else if (value == mobTwo)
                            {
                                q.Mission.SetVar("MobTwo", 99);
                            }
                            else if (value == mobThree)
                            {
                                q.Mission.SetVar("MobThree", 99);
                            }

                            return QuestReply.ProgressEvent(241);
                        }
                    }

                    // Wrong soulplate traded
                    return QuestReply.ProgressEvent(242);
                })
                .OnTrigger(q =>
                {
                    if (q.Player.HasKeyItem(KeyItem.BlackBook))
                    {
                        return QuestReply.Event(240);
                    }

                    // Select mobs for player to get pictures of
                    if (q.Mission.Var("MobOne") == 0)
                    {
                        // unpack of the three: 3 of 23 values, so the table always has them
                        int[] picked = q.Player.UniqueRandomTable(1, 23, 3);
                        int mobOne = picked[0];
                        int mobTwo = picked[1];
                        int mobThree = picked[2];

                        q.Mission.SetVar("MobOne", mobOne);
                        q.Mission.SetVar("MobTwo", mobTwo);
                        q.Mission.SetVar("MobThree", mobThree);

                        return QuestReply.ProgressEvent(237);
                    }

                    // Tell player what mobs are still needed
                    int platesTraded = q.Mission.Var("Plates");
                    if (platesTraded == 0)
                    {
                        return QuestReply.ProgressEvent(238, 3);
                    }
                    else if (platesTraded == 1)
                    {
                        return QuestReply.ProgressEvent(238, 2);
                    }
                    else if (platesTraded == 2)
                    {
                        return QuestReply.ProgressEvent(238, 1);
                    }

                    return null;
                })
                // Handle telling player what mobs to get pictures of and selling Soultrapper + Plates
                .OnEventUpdate(Zone.Norg, 237, q =>
                {
                    int mobOne = q.Mission.Var("MobOne");
                    int mobTwo = q.Mission.Var("MobTwo");
                    int mobThree = q.Mission.Var("MobThree");

                    if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(Item.Soultrapper, Item.BlankSoulPlate, 2477);
                    }
                    else if (q.Option == 1)
                    {
                        q.Player.UpdateEventString(Name(mobOne), Name(mobTwo), Name(mobThree), "", 49284, 524420, 0, 0,
                                                   0, 0, 0, 0);
                    }
                    else if (q.Option == 6)
                    {
                        // Param 0 = allowed to buy a camera, >0 = 'im out of stock'
                        // param 3 = x .:(You have x) (maybe number of blank plates?)
                        q.Player.UpdateEvent(0, Item.Soultrapper, Item.BlankSoulPlate, q.Player.Gil);
                    }
                    else if (q.Option == 5)
                    {
                        q.Mission.SetVar("AndrauseBuy", 1);
                    }
                })
                // Tell the player what mobs are still needed
                .OnEventUpdate(Zone.Norg, 238, q =>
                {
                    int mobOne = q.Mission.Var("MobOne");
                    int mobTwo = q.Mission.Var("MobTwo");
                    int mobThree = q.Mission.Var("MobThree");
                    bool pickupReady = q.Mission.Var("Soulplate") < q.Player.SystemTime;
                    int platesTraded = q.Mission.Var("Plates");

                    if (q.Option == 6)
                    {
                        if (platesTraded == 0)
                        {
                            q.Player.UpdateEventString(Name(mobOne), Name(mobTwo), Name(mobThree));
                        }
                        // 99 = Player completed trade
                        else if (platesTraded == 1)
                        {
                            if (mobOne == 99)
                            {
                                q.Player.UpdateEventString(Name(mobTwo), Name(mobThree));
                            }
                            else if (mobTwo == 99)
                            {
                                q.Player.UpdateEventString(Name(mobOne), Name(mobThree));
                            }
                            else if (mobThree == 99)
                            {
                                q.Player.UpdateEventString(Name(mobOne), Name(mobTwo));
                            }
                        }
                        else if (platesTraded == 2)
                        {
                            if (mobOne == 99 && mobTwo == 99)
                            {
                                q.Player.UpdateEventString(Name(mobThree));
                            }
                            else if (mobTwo == 99 && mobThree == 99)
                            {
                                q.Player.UpdateEventString(Name(mobOne));
                            }
                            else if (mobOne == 99 && mobThree == 99)
                            {
                                q.Player.UpdateEventString(Name(mobTwo));
                            }
                        }

                        if (pickupReady)
                        {
                            q.Player.UpdateEvent(0, Item.Soultrapper, Item.BlankSoulPlate, q.Player.Gil);
                        }
                    }
                    else if (q.Option == 4)
                    {
                        q.Player.UpdateEvent(Item.Soultrapper, Item.BlankSoulPlate);
                    }
                    else if (q.Option == 5)
                    {
                        q.Mission.SetVar("AndrauseBuy", 1);
                    }
                })
                // Player traded a soulplate correctly, tell them what mobs are still needed
                .OnEventUpdate(Zone.Norg, 241, q =>
                {
                    int mobOne = q.Mission.Var("MobOne");
                    int mobTwo = q.Mission.Var("MobTwo");
                    int mobThree = q.Mission.Var("MobThree");
                    int platesTraded = q.Mission.Var("Plates");
                    int foundMob = q.Mission.Var("Found");

                    if (platesTraded == 1)
                    {
                        // 99 = Player traded correct plate for requested mob
                        if (mobOne == 99)
                        {
                            q.Player.UpdateEvent(0, 3);
                            q.Player.UpdateEventString(Name(foundMob), Name(mobTwo), Name(mobThree));
                        }
                        else if (mobTwo == 99)
                        {
                            q.Player.UpdateEvent(0, 3);
                            q.Player.UpdateEventString(Name(foundMob), Name(mobOne), Name(mobThree));
                        }
                        else if (mobThree == 99)
                        {
                            q.Player.UpdateEvent(0, 3);
                            q.Player.UpdateEventString(Name(foundMob), Name(mobOne), Name(mobTwo));
                        }
                    }
                    else if (platesTraded == 2)
                    {
                        if (mobOne == 99 && mobTwo == 99)
                        {
                            q.Player.UpdateEvent(0, 2);
                            q.Player.UpdateEventString(Name(foundMob), Name(mobThree));
                        }
                        else if (mobTwo == 99 && mobThree == 99)
                        {
                            q.Player.UpdateEvent(0, 2);
                            q.Player.UpdateEventString(Name(foundMob), Name(mobOne));
                        }
                        else if (mobOne == 99 && mobThree == 99)
                        {
                            q.Player.UpdateEvent(0, 2);
                            q.Player.UpdateEventString(Name(foundMob), Name(mobTwo));
                        }
                    }
                    else if (platesTraded == 3)
                    {
                        q.Player.UpdateEvent(0, 1);
                        q.Player.UpdateEventString(Name(foundMob));
                    }
                })
                // Give player Soultrapper + Plates
                .OnEventFinish(Zone.Norg, 237, q =>
                {
                    if (q.Mission.Var("AndrauseBuy") == 1 && q.Player.Gil > 800)
                    {
                        q.Player.DelGil(800);
                        if (!q.Player.HasItem(Item.Soultrapper))
                        {
                            q.Player.GiveItem(Item.Soultrapper);
                        }

                        // the Lua's flat { SOULTRAPPER, 12 }
                        q.Player.GiveItemList(Item.Soultrapper, 12);
                        q.Mission.SetVar("AndrauseBuy", 0);
                        q.Mission.SetVar("Soulplate", q.Player.JstMidnight);
                    }
                    else if (q.Mission.Var("AndrauseBuy") == 1 && q.Player.Gil < 800)
                    {
                        q.Mission.SetVar("AndrauseBuy", 0);
                    }
                })
                // Give player Soultrapper + Plates
                .OnEventFinish(Zone.Norg, 238, q =>
                {
                    if (q.Mission.Var("AndrauseBuy") == 1 && q.Player.Gil > 800)
                    {
                        q.Player.DelGil(800);
                        if (!q.Player.HasItem(Item.Soultrapper))
                        {
                            q.Player.AddItem(Item.Soultrapper);
                            q.Text.Special(Text.Norg.ITEM_OBTAINED, Item.Soultrapper); // Soultrapper
                        }

                        q.Player.AddItem(Item.BlankSoulPlate, 12);
                        q.Text.Special(Text.Norg.YOU_OBTAIN, Item.BlankSoulPlate, 12); // Soul Plates
                        q.Mission.SetVar("AndrauseBuy", 0);
                        q.Mission.SetVar("Soulplate", q.Player.JstMidnight);
                    }
                    else if (q.Mission.Var("AndrauseBuy") == 1 && q.Player.Gil < 800)
                    {
                        q.Mission.SetVar("AndrauseBuy", 0);
                    }
                })
                // Player finished all three plates, give them the KI and complete mission
                .OnEventFinish(Zone.Norg, 241, q =>
                {
                    q.Trade.Complete();

                    if (q.Mission.Var("Plates") == 3)
                    {
                        q.Mission.Complete();
                    }
                });
        }
    }
}
