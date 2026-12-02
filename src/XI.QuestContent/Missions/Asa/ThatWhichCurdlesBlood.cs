// That Which Curdles Blood (A Shantotto Ascension Mission 3, Log ID 11, Mission ID 2), a line-for-line port of
// scripts/missions/asa/03_That_Which_Curdles_Blood.lua (quest rework C3 A3). Kuroido-Moido !pos -113.78 -3.25 105.40
// 240, Faulpie !pos -178.88 -1 9.89 230, Abd-al-Raziq !pos 126.7 2.0 -0.23 234, Trodden Snow !pos -19.7 -17.3 104.4
// 126. Its one section (the mission current), the kit being the mission's Option var (Burgeoning Dread's roll):
//   Kuroido-Moido (Port Windurst): with a kit of the four (poison, blindness, sleep, silence) 858 with the kit, Bast
//   Parchment, 0, Inferior Cocoon, the kit's potion and Earth Crystal; any other kit nothing (the NPC's own);
//   Faulpie (Southern San d'Oria): 944 with the kit, Fine Parchment, Parchment twice, Pumice Stone, Dark Crystal;
//   Abd-al-Raziq (Bastok Mines): 590 with the kit, Enchanted Ink, Black Ink, Dark Crystal, Magicked Blood, Dark
//   Crystal;
//   Trodden Snow (Qufim Island): a trade that tradeMatches the kit plays 44, whose finish completes the mission (the
//   six Domina's seals, Sugar-Coated Directive next) and, completed, takes the trade.
// Kept as the Lua has it: the trade passes tradeMatches a flat { kit, 1 }, which raises on its first entry
// (q.Trade.MatchesFlat), so the trade never plays 44 and 44's finish is never reached; 858, 944 and 590 are
// progressEvents whose finishes this mission does not read.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class ThatWhichCurdlesBlood : MissionScript
    {
        public ThatWhichCurdlesBlood() : base(XI.Quests.MissionLog.ASA, "THAT_WHICH_CURDLES_BLOOD") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/03_That_Which_Curdles_Blood";

        // the kits and their potions, in the Lua's ipairs order
        private static readonly (int Kit, int Potion)[] PotionInfo = new (int Kit, int Potion)[]
        {
            (Item.EnfeeblementKitOfPoison, Item.FlaskOfPoisonPotion),
            (Item.EnfeeblementKitOfBlindness, Item.FlaskOfBlindingPotion),
            (Item.EnfeeblementKitOfSleep, Item.FlaskOfSleepingPotion),
            (Item.EnfeeblementKitOfSilence, Item.FlaskOfSilencingPotion),
        };

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItems = new[]
                {
                    KeyItem.DominasScarletSeal,
                    KeyItem.DominasCeruleanSeal,
                    KeyItem.DominasEmeraldSeal,
                    KeyItem.DominasAmberSeal,
                    KeyItem.DominasVioletSeal,
                    KeyItem.DominasAzureSeal,
                },
                NextLog = XI.Quests.MissionLog.ASA,
                NextMission = Mission.Asa.SugarCoatedDirective,
            });

            b.State(current: true)
                .Npc(Zone.PortWindurst, Npc.PortWindurst.KuroidoMoido)
                .OnTrigger(q =>
                {
                    int kit = q.Mission.Var("Option");

                    foreach (var potionData in PotionInfo)
                    {
                        if (kit == potionData.Kit)
                        {
                            return QuestReply.ProgressEvent(858, kit, Item.SheetOfBastParchment, 0, Item.InferiorCocoon,
                                                            potionData.Potion, Item.EarthCrystal);
                        }
                    }

                    return null;
                })
                .Npc(Zone.SouthernSanDoria, Npc.SouthernSanDoria.Faulpie)
                .OnTrigger(q =>
                {
                    int kit = q.Mission.Var("Option");

                    return QuestReply.ProgressEvent(944, kit, Item.SheetOfFineParchment, Item.SheetOfParchment,
                                                    Item.SheetOfParchment, Item.PumiceStone, Item.DarkCrystal);
                })
                .Npc(Zone.BastokMines, Npc.BastokMines.AbdalRaziq)
                .OnTrigger(q =>
                {
                    int kit = q.Mission.Var("Option");

                    return QuestReply.ProgressEvent(590, kit, Item.JarOfEnchantedInk, Item.JarOfBlackInk,
                                                    Item.DarkCrystal, Item.VialOfMagickedBlood, Item.DarkCrystal);
                })
                .Npc(Zone.QufimIsland, Npc.QufimIsland.TroddenSnow)
                .OnTrade(q =>
                {
                    int asaKit = q.Mission.Var("Option");
                    // the Lua's flat table: tradeMatches raises on it
                    if (q.Trade.MatchesFlat(asaKit, 1))
                    {
                        return QuestReply.ProgressEvent(44);
                    }

                    return null;
                })
                .OnEventFinish(Zone.QufimIsland, 44, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Trade.Complete();
                    }
                });
        }
    }
}
