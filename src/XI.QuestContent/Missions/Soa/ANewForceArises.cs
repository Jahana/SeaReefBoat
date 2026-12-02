// A New Force Arises (Seekers of Adoulin Mission 4-3-2, Log ID 12, Mission ID 85), a line-for-line port of
// scripts/missions/soa/4_3_2_A_New_Force_Arises.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Alpine
// Trail !pos -13.479 -1.047 488.863 267, Effigy of Sealing 1 !pos -496 -178 336 274, Effigy of Sealing 2 !pos -424
// -178 -376 274, _7mw !pos 197 58 -20 274. The scales are the Sunkissed, Moontouched and Starblessed Scales; the count
// is how many of them the char holds. Its one section (current):
// - the Celennia Memorial Library's zone-in plays 6 when the count is 1 or 2 and the Option var's bit 0 is clear; 6's
//   finish sets bit 0;
// - Kamihr Drifts' Alpine Trail plays a progressEvent 55 when the count is 1 or 2 and bit 1 is clear, else a
//   progressEvent 56 (267, 80, 6, 3, 0, 1, 5, 0) when it is 3, else answers nothing; 55's and 56's finishes on option
//   1 send the char to Mount Kamihr (setPos 306.42 -0.051 -24.974, rotation 199);
// - Mount Kamihr's zone-in plays 4 when the count is not 3, else 5; 4's update on option 1 sends updateEvent(8, 23,
//   1756, 0, 0, 1, 0, 0), 5's updateEvent(282, 2935914, 1756, 0, 0, 1, 0, 0); 4's finish sets bit 1 and sends the char
//   to Kamihr Drifts (setPos -8.495 0.454 487.467, rotation 12); 5's finish takes each scale with Mount Kamihr's
//   LOST_KEYITEM, completes the mission (the World Tree Sapling, The Sacred Sapling next) and sends the char to
//   Kamihr Drifts the same way;
// - Western Adoulin's Levil plays 165 (an event);
// - Outer Ra'Kaznar's _7mw, Effigy of Sealing 1 and Effigy of Sealing 2 each play a progressEvent (51, 52, 53) while
//   the char lacks their scale (Sunkissed, Moontouched, Starblessed), else answer nothing; each finish gives its scale
//   (npcUtil.giveKeyItem) and sends Outer Ra'Kaznar's HAVE_FOUND_SCALES with the count, then SOOTHING_SIGH_FALLS when
//   the count is 3.
// Kept as the Lua has it: Mount Kamihr's zone-in plays at any Status, on every zone-in while the mission is current;
// 5's finish sends LOST_KEYITEM for each scale whether held or not, and does not read the completion's answer; the
// finishes but 55's and 56's act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ANewForceArises : MissionScript
    {
        public ANewForceArises() : base(XI.Quests.MissionLog.SoA, "A_NEW_FORCE_ARISES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_2_A_New_Force_Arises";

        private static readonly int[] ScaleKeyItems =
        {
            KeyItem.SunkissedScale,
            KeyItem.MoontouchedScale,
            KeyItem.StarblessedScale,
        };

        // getNumScales: how many of the three scales the char holds
        private static int GetNumScales(IQuestContext q)
        {
            int numScales = 0;

            foreach (int keyItem in ScaleKeyItems)
            {
                if (q.Player.HasKeyItem(keyItem))
                {
                    numScales = numScales + 1;
                }
            }

            return numScales;
        }

        // scaleMessage: HAVE_FOUND_SCALES with the count, then SOOTHING_SIGH_FALLS when it is 3
        private static void ScaleMessage(IQuestContext q)
        {
            int numScales = GetNumScales(q);

            q.Text.Special(Text.OuterRakaznar.HAVE_FOUND_SCALES, numScales);

            if (numScales == 3)
            {
                q.Text.Special(Text.OuterRakaznar.SOOTHING_SIGH_FALLS);
            }
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.WorldTreeSapling,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheSacredSapling,
            });

            b.State(current: true)
                .OnZoneIn(Zone.CelenniaMemorialLibrary, q =>
                {
                    int numScales = GetNumScales(q);

                    if (numScales > 0 &&
                        numScales < 3 &&
                        !q.Mission.IsVarBitsSet("Option", 0))
                    {
                        return QuestReply.Event(6);
                    }

                    return null;
                })
                .OnEventFinish(Zone.CelenniaMemorialLibrary, 6, q =>
                {
                    q.Mission.SetVarBit("Option", 0);
                })
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.AlpineTrail).OnTrigger(q =>
                {
                    int numScales = GetNumScales(q);

                    if (numScales > 0 &&
                        numScales < 3 &&
                        !q.Mission.IsVarBitsSet("Option", 1))
                    {
                        return QuestReply.ProgressEvent(55);
                    }
                    else if (numScales == 3)
                    {
                        return QuestReply.ProgressEvent(56, 267, 80, 6, 3, 0, 1, 5, 0);
                    }

                    return null;
                })
                .OnEventFinish(Zone.KamihrDrifts, 55, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetPos(306.42, -0.051, -24.974, 199, Zone.MountKamihr);
                    }
                })
                .OnEventFinish(Zone.KamihrDrifts, 56, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetPos(306.42, -0.051, -24.974, 199, Zone.MountKamihr);
                    }
                })
                .OnZoneIn(Zone.MountKamihr, q =>
                {
                    int numScales = GetNumScales(q);

                    if (numScales != 3)
                    {
                        return QuestReply.Event(4);
                    }
                    else
                    {
                        return QuestReply.Event(5);
                    }
                })
                .OnEventUpdate(Zone.MountKamihr, 4, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(8, 23, 1756, 0, 0, 1, 0, 0);
                    }
                })
                .OnEventUpdate(Zone.MountKamihr, 5, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(282, 2935914, 1756, 0, 0, 1, 0, 0);
                    }
                })
                .OnEventFinish(Zone.MountKamihr, 4, q =>
                {
                    q.Mission.SetVarBit("Option", 1);
                    q.Player.SetPos(-8.495, 0.454, 487.467, 12, Zone.KamihrDrifts);
                })
                .OnEventFinish(Zone.MountKamihr, 5, q =>
                {
                    foreach (int keyItem in ScaleKeyItems)
                    {
                        q.Player.DelKeyItem(keyItem);
                        q.Text.Special(Text.MountKamihr.LOST_KEYITEM, keyItem);
                    }

                    q.Mission.Complete();
                    q.Player.SetPos(-8.495, 0.454, 487.467, 12, Zone.KamihrDrifts);
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(165))
                .Npc(Zone.OuterRakaznar, Npc.OuterRakaznar._7mw).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.SunkissedScale))
                    {
                        return QuestReply.ProgressEvent(51, 274, 300, 200, 100,
                            unchecked((int)(uint.MaxValue - 307959)), 234, 582330, 8);
                    }

                    return null;
                })
                .Npc(Zone.OuterRakaznar, Npc.OuterRakaznar.EffigyofSealing1).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.MoontouchedScale))
                    {
                        return QuestReply.ProgressEvent(52, 274, 300, 200, 100, 239663, 663, 250000, 0);
                    }

                    return null;
                })
                .Npc(Zone.OuterRakaznar, Npc.OuterRakaznar.EffigyofSealing2).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.StarblessedScale))
                    {
                        return QuestReply.ProgressEvent(53, 274, 300, 200, 100, 289440, 1681, 568030, 0);
                    }

                    return null;
                })
                .OnEventFinish(Zone.OuterRakaznar, 51, q =>
                {
                    q.Player.GiveKeyItem(KeyItem.SunkissedScale);
                    ScaleMessage(q);
                })
                .OnEventFinish(Zone.OuterRakaznar, 52, q =>
                {
                    q.Player.GiveKeyItem(KeyItem.MoontouchedScale);
                    ScaleMessage(q);
                })
                .OnEventFinish(Zone.OuterRakaznar, 53, q =>
                {
                    q.Player.GiveKeyItem(KeyItem.StarblessedScale);
                    ScaleMessage(q);
                });
        }
    }
}
