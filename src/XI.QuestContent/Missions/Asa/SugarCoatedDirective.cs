// Sugar-Coated Directive (A Shantotto Ascension Mission 4, Log ID 11, Mission ID 3), a line-for-line port of
// scripts/missions/asa/04_Sugar-Coated_Directive.lua (quest rework C3 A4). Trodden Snow !pos -19.7 -17.3 104.4 126.
// Reward: Enemy of the Empire I next. Section 1 (the mission current) and section 2 (a later ASA mission current) hold
// the same handler at each of the six Cloisters' entrances (FP_Entrance in the Cloister of Flames, IP_Entrance in
// Frost, WP_Entrance in Gales and in Tides, LP_Entrance in Storms, EP_Entrance in Tremors): with the cloister's
// Domina's seal and the seal's mission var (Ifrit, Shiva, Garuda, Leviathan, Ramuh, Titan) at 0, the var is set to 1
// and the zone's POWER_STYMIES (the seal) answers (a message); else, with the seal and battlefieldWin the cloister's
// Sugar-Coated Directive fight, 2 (progress); else nothing. Section 1 also has Qufim Island's Trodden Snow: with three
// or more of the six counterseals, 45 (progress); 45's finish counts them again, gives 3000, 10000, 30000 or 50000 gil
// for 3, 4, 5 or 6 (npcUtil.giveCurrency), takes the six seals and the six counterseals, and completes the mission.
// Kept as the Lua has it: each entrance's 2 finish (take the seal, the zone's ATTACH_SEAL, give the cloister's
// counterseal) sits in the NPC's table (['FP_Entrance'].onEventFinish), which the interaction lookup never reaches (it
// finds a finish by its csid under the zone's onEventFinish key, interaction_lookup.lua:521-522), so 2 finishes with
// nothing: the seal stays, no counterseal is given, and the counterseals Trodden Snow counts come from no script. The
// six dead finishes are not ported (as UnlistedQualities' Bheem): a zone-wide OnEventFinish would run them. Section 2's
// first arm needs no GM: a char with ASA 15 current gets the six Domina's seals from Port Jeuno's Squintrox Dryeyes
// (event 323, option 103, the Bird Key's prerequisites: Squintrox_Dryeyes.lua:504-505), and 45's finish cleared the
// vars (Mission:complete's cleanup), so the entrance sets the var and plays POWER_STYMIES. The second arm needs
// battlefieldWin, which BattlefieldMission sets only while the mission is current (GM-only). Both are ported as they
// are.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class SugarCoatedDirective : MissionScript
    {
        public SugarCoatedDirective() : base(XI.Quests.MissionLog.ASA, "SUGAR_COATED_DIRECTIVE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/04_Sugar-Coated_Directive";

        // the six counterseals, in the Lua's order
        private static readonly int[] Counterseals = new[]
        {
            KeyItem.AmberCounterseal,
            KeyItem.AzureCounterseal,
            KeyItem.CeruleanCounterseal,
            KeyItem.EmeraldCounterseal,
            KeyItem.ScarletCounterseal,
            KeyItem.VioletCounterseal,
        };

        // 45's gil: the counterseals held and the gil they give, in the Lua's order
        private static readonly (int Seals, int Gil)[] GilRewards = new (int Seals, int Gil)[]
        {
            (3, 3000),
            (4, 10000),
            (5, 30000),
            (6, 50000),
        };

        // the key items 45's finish takes, in the Lua's order
        private static readonly int[] CleanUpKeyItems = new[]
        {
            KeyItem.DominasScarletSeal,
            KeyItem.DominasCeruleanSeal,
            KeyItem.DominasEmeraldSeal,
            KeyItem.DominasAmberSeal,
            KeyItem.DominasVioletSeal,
            KeyItem.DominasAzureSeal,
            KeyItem.ScarletCounterseal,
            KeyItem.CeruleanCounterseal,
            KeyItem.EmeraldCounterseal,
            KeyItem.AmberCounterseal,
            KeyItem.VioletCounterseal,
            KeyItem.AzureCounterseal,
        };

        // the counterseals the char holds
        static int CompletedSeals(IQuestContext q)
        {
            int completedSeals = 0;
            foreach (int ki in Counterseals)
            {
                if (q.Player.HasKeyItem(ki))
                {
                    completedSeals = completedSeals + 1;
                }
            }

            return completedSeals;
        }

        // an entrance's onTrigger: with the seal and its var at 0, the var set to 1 and POWER_STYMIES; with the seal
        // and this cloister's fight won, 2; else nothing
        static QuestReply EntranceTrigger(IQuestContext q, int seal, string avatar, int battlefield, ZoneText stymies)
        {
            if (q.Player.HasKeyItem(seal) &&
                q.Mission.Var(avatar) == 0)
            {
                q.Mission.SetVar(avatar, 1);
                return QuestReply.MessageSpecial(stymies, seal);
            }
            else if (q.Player.HasKeyItem(seal) &&
                     q.Player.LocalVar("battlefieldWin") == battlefield)
            {
                return QuestReply.ProgressEvent(2);
            }

            return null;
        }

        // the six entrances' handlers, as both sections hold them
        static QuestNpcBuilder Entrances(QuestStateBuilder s) =>
            s.Npc(Zone.CloisterOfFlames, Npc.CloisterOfFlames.FPEntrance)
                .OnTrigger(q => EntranceTrigger(q, KeyItem.DominasScarletSeal, "Ifrit",
                                                Battlefield.SugarCoatedDirectiveCloisterOfFlames,
                                                Text.CloisterOfFlames.POWER_STYMIES))
             .Npc(Zone.CloisterOfFrost, Npc.CloisterOfFrost.IPEntrance)
                .OnTrigger(q => EntranceTrigger(q, KeyItem.DominasAzureSeal, "Shiva",
                                                Battlefield.SugarCoatedDirectiveCloisterOfFrost,
                                                Text.CloisterOfFrost.POWER_STYMIES))
             .Npc(Zone.CloisterOfGales, Npc.CloisterOfGales.WPEntrance)
                .OnTrigger(q => EntranceTrigger(q, KeyItem.DominasEmeraldSeal, "Garuda",
                                                Battlefield.SugarCoatedDirectiveCloisterOfGales,
                                                Text.CloisterOfGales.POWER_STYMIES))
             .Npc(Zone.CloisterOfStorms, Npc.CloisterOfStorms.LPEntrance)
                .OnTrigger(q => EntranceTrigger(q, KeyItem.DominasVioletSeal, "Ramuh",
                                                Battlefield.SugarCoatedDirectiveCloisterOfStorms,
                                                Text.CloisterOfStorms.POWER_STYMIES))
             .Npc(Zone.CloisterOfTides, Npc.CloisterOfTides.WPEntrance)
                .OnTrigger(q => EntranceTrigger(q, KeyItem.DominasCeruleanSeal, "Leviathan",
                                                Battlefield.SugarCoatedDirectiveCloisterOfTides,
                                                Text.CloisterOfTides.POWER_STYMIES))
             .Npc(Zone.CloisterOfTremors, Npc.CloisterOfTremors.EPEntrance)
                .OnTrigger(q => EntranceTrigger(q, KeyItem.DominasAmberSeal, "Titan",
                                                Battlefield.SugarCoatedDirectiveCloisterOfTremors,
                                                Text.CloisterOfTremors.POWER_STYMIES));

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.ASA,
                NextMission = Mission.Asa.EnemyOfTheEmpireI,
            });

            Entrances(b.State(current: true))
                .Npc(Zone.QufimIsland, Npc.QufimIsland.TroddenSnow)
                .OnTrigger(q =>
                {
                    // ASA 4 CS: Triggers With At Least 3 Counterseals.
                    if (CompletedSeals(q) >= 3)
                    {
                        return QuestReply.ProgressEvent(45);
                    }

                    return null;
                })
                .OnEventFinish(Zone.QufimIsland, 45, q =>
                {
                    int completedSeals = CompletedSeals(q);

                    // Calculate Reward
                    foreach (var v in GilRewards)
                    {
                        if (completedSeals == v.Seals)
                        {
                            q.Player.GiveCurrency("gil", v.Gil);
                        }
                    }

                    // Clean Up Remaining Key Items
                    foreach (int v in CleanUpKeyItems)
                    {
                        q.Player.DelKeyItem(v);
                    }

                    q.Mission.Complete();
                });

            Entrances(b.State(current: null, when: q =>
                q.Player.CurrentMission(MissionLog.Asa) > Mission.Asa.SugarCoatedDirective));
        }
    }
}
