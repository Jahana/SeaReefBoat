// Riding on the Clouds (Log ID 3, Quest ID 131), a line-for-line port of scripts/quests/jeuno/LB04_Riding_on_the_clouds.lua
// (quest rework B3b). Maat : !pos 8 3 118 243. At level cap 65 (MAX_LEVEL 70 or more) Maat offers 88 from level
// 61: the talk draws the four nations' NPC indexes (npcSandoria, npcBastok, npcWindurst, npcOtherlands: math.randomInt(0,
// 7) each, in that order) and sends them with 180; option 1 begins, any other option sets the four back to 0. Accepted:
// a Kindred's Seal traded alone to the NPC its nation's var names (8 per nation: the var's index in the Lua file's order)
// sets that var to 8, takes the seal and gives that var's stone. The stones follow the order Maat names the four NPCs in
// (88's and 89's params: San d'Oria, Bastok, Windurst, Otherlands) in key item order: Smiling (466), Scowling (467),
// Somber (468), Spirited (469). Retail, retailtap-20261205-094434: Hilda (Port Bastok) gave the Scowling Stone at
// 10:26:14, Sobane (Southern San d'Oria) the Smiling at 10:28:16, Boizo-Naizo (Windurst Woods) the Somber at 10:30:23,
// Mathilde (Selbina) the Spirited at 10:39:21; the Lua swapped each pair (San d'Oria Scowling, Bastok Smiling, Windurst
// Spirited, Otherlands Somber). Maat: 90 with the four stones (YOUR_LEVEL_LIMIT_IS_NOW_70, completed, Cloud Breaker,
// the stones taken, level cap 70), else the reminder 89 with the four vars and 180. Retail (same capture, 10:40:37)
// sends the level limit line first, as Maat's 0x036 without his name in mode 6 (the Lua: the char's messageSpecial,
// after the rest); the reward is a title only, so the completion it now precedes cannot fail.
// Kept Lua quirks: every NPC trade handler returns nil, also when it gives the stone (the NPC's own onTrade then runs
// on the same trade, the lookup's fallback); a var already 8 (stone given) answers no NPC of that nation; the stone is
// given again when a GM sets the var back (npcUtil.giveKeyItem on a held key item).
using XI.Quests;
using XI.Quests.Authoring;

namespace XI.QuestContent.Jeuno
{
    public sealed class RidingOnTheClouds : QuestScript
    {
        public RidingOnTheClouds() : base(QuestLog.Jeuno, "RIDING_ON_THE_CLOUDS") { }

        // the require name of the Lua file this quest replaces: its slot in the containers list
        public override string LegacyPath => "scripts/quests/jeuno/LB04_Riding_on_the_clouds";

        // handleSandoriaTrade / handleBastokTrade / handleWindurstTrade / handleOtherlandsTrade
        static void HandleTrade(IQuestContext q, string varName, int keyItem)
        {
            if (q.Trade.HasExactly(Item.KindredsSeal))
            {
                q.Quest.SetVar(varName, 8);
                q.Trade.Confirm();
                q.Player.GiveKeyItem(keyItem);
            }
        }

        // Maat's order, the stones' (retail: see the header)
        static void HandleSandoriaTrade(IQuestContext q) => HandleTrade(q, "npcSandoria", KeyItem.SmilingStone);
        static void HandleBastokTrade(IQuestContext q) => HandleTrade(q, "npcBastok", KeyItem.ScowlingStone);
        static void HandleWindurstTrade(IQuestContext q) => HandleTrade(q, "npcWindurst", KeyItem.SomberStone);
        static void HandleOtherlandsTrade(IQuestContext q) => HandleTrade(q, "npcOtherlands", KeyItem.SpiritedStone);

        protected override void Build(QuestScriptBuilder b)
        {
            b.Reward(new QuestReward { Title = Title.CloudBreaker });

            // Section: Quest available.
            b.State(QuestStatus.Available, when: q =>
                    q.Player.MainLevel >= 61 &&
                    q.Player.LevelCap == 65 &&
                    q.Settings.MainNumber("MAX_LEVEL") >= 70)
                .Npc(Zone.RuludeGardens, Npc.RuludeGardens.Maat).OnTrigger(q =>
                {
                    q.Quest.SetVar("npcSandoria", q.Player.RandomInt(0, 7));
                    q.Quest.SetVar("npcBastok", q.Player.RandomInt(0, 7));
                    q.Quest.SetVar("npcWindurst", q.Player.RandomInt(0, 7));
                    q.Quest.SetVar("npcOtherlands", q.Player.RandomInt(0, 7));
                    return QuestReply.ProgressEvent(88,
                        q.Quest.Var("npcSandoria"),
                        q.Quest.Var("npcBastok"),
                        q.Quest.Var("npcWindurst"),
                        q.Quest.Var("npcOtherlands"),
                        180);
                })
                .OnEventFinish(Zone.RuludeGardens, 88, q =>
                {
                    if (q.Option == 1) // Accept quest option.
                    {
                        q.Quest.Begin();
                    }
                    else
                    {
                        q.Quest.SetVar("npcSandoria", 0);
                        q.Quest.SetVar("npcBastok", 0);
                        q.Quest.SetVar("npcWindurst", 0);
                        q.Quest.SetVar("npcOtherlands", 0);
                    }
                });

            // Section: Quest accepted.
            b.State(QuestStatus.Accepted)
                .Npc(Zone.RuludeGardens, Npc.RuludeGardens.Maat).OnTrigger(q =>
                {
                    if (q.Player.HasKeyItem(KeyItem.SmilingStone) &&
                        q.Player.HasKeyItem(KeyItem.ScowlingStone) &&
                        q.Player.HasKeyItem(KeyItem.SomberStone) &&
                        q.Player.HasKeyItem(KeyItem.SpiritedStone))
                    {
                        return QuestReply.ProgressEvent(90); // Finish Quest "Riding on the Clouds"
                    }
                    else
                    {
                        return QuestReply.Event(89,
                            q.Quest.Var("npcSandoria"),
                            q.Quest.Var("npcBastok"),
                            q.Quest.Var("npcWindurst"),
                            q.Quest.Var("npcOtherlands"),
                            180); // NPC reminder.
                    }
                })
                .OnEventFinish(Zone.RuludeGardens, 90, q =>
                {
                    q.Text.MessageText(Text.RuludeGardens.YOUR_LEVEL_LIMIT_IS_NOW_70, false, 6); // retail: see the header
                    // retail: the cap rises before the completion, so the quest's Level Cap Increase record pays its exp at the new
                    // cap (retailtap-20261129-132023: a BST 60 at 18799 / 18800 rose to 61 on 707's 300). Complete cannot refuse here
                    // (the reward holds no item)
                    q.Player.SetLevelCap(70);
                    if (q.Quest.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.ScowlingStone);
                        q.Player.DelKeyItem(KeyItem.SmilingStone);
                        q.Player.DelKeyItem(KeyItem.SomberStone);
                        q.Player.DelKeyItem(KeyItem.SpiritedStone);
                    }
                })

                // Sandoria zones and NPCs
                .Npc(Zone.SouthernSanDoria, Npc.SouthernSanDoria.Raminel).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 0)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.SouthernSanDoria, Npc.SouthernSanDoria.Sobane).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 1)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.NorthernSanDoria, Npc.NorthernSanDoria.Taurette).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 2)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.NorthernSanDoria, Npc.NorthernSanDoria.Maloquedil).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 3)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.PortSanDoria, Npc.PortSanDoria.Sheridan).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 4)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.PortSanDoria, Npc.PortSanDoria.Fontoumant).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 5)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.PortSanDoria, Npc.PortSanDoria.Brifalien).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 6)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.PortSanDoria, Npc.PortSanDoria.Rugiette).OnTrade(q =>
                {
                    if (q.Quest.Var("npcSandoria") == 7)
                    {
                        HandleSandoriaTrade(q);
                    }
                    return null;
                })

                // Bastok zones and NPCs
                .Npc(Zone.BastokMines, Npc.BastokMines.Babenn).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 0)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.BastokMarkets, Npc.BastokMarkets.Gwill).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 1)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.BastokMarkets, Npc.BastokMarkets.Brygid).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 2)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.PortBastok, Npc.PortBastok.Kaede).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 3)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.PortBastok, Npc.PortBastok.Hilda).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 4)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Metalworks, Npc.Metalworks.Naji).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 5)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Metalworks, Npc.Metalworks.Raibaht).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 6)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Metalworks, Npc.Metalworks.Lucius).OnTrade(q =>
                {
                    if (q.Quest.Var("npcBastok") == 7)
                    {
                        HandleBastokTrade(q);
                    }
                    return null;
                })

                // Windurst zones and NPCs
                .Npc(Zone.WindurstWaters, Npc.WindurstWaters.KokoLihzeh).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 0)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.WindurstWaters, Npc.WindurstWaters.NaikoPaneiko).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 1)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.WindurstWaters, Npc.WindurstWaters.Kerutoto).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 2)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.WindurstWalls, Npc.WindurstWalls.KoruMoru).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 3)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.PortWindurst, Npc.PortWindurst.Shanruru).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 4)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.WindurstWoods, Npc.WindurstWoods.BoizoNaizo).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 5)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.WindurstWoods, Npc.WindurstWoods.SolaJaab).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 6)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.HeavensTower, Npc.HeavensTower.Kupipi).OnTrade(q =>
                {
                    if (q.Quest.Var("npcWindurst") == 7)
                    {
                        HandleWindurstTrade(q);
                    }
                    return null;
                })

                // Otherlands (Selbina and Mhaura) zones and NPCs
                .Npc(Zone.Selbina, Npc.Selbina.Mathilde).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 0)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Selbina, Npc.Selbina.Vobo).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 1)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Selbina, Npc.Selbina.Melyon).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 2)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Selbina, Npc.Selbina.Gabwaleid).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 3)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Mhaura, Npc.Mhaura.Celestina).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 4)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Mhaura, Npc.Mhaura.Ekokoko).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 5)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Mhaura, Npc.Mhaura.BihoroGuhoro).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 6)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                })
                .Npc(Zone.Mhaura, Npc.Mhaura.JikkaAbukka).OnTrade(q =>
                {
                    if (q.Quest.Var("npcOtherlands") == 7)
                    {
                        HandleOtherlandsTrade(q);
                    }
                    return null;
                });
        }
    }
}
