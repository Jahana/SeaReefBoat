// Yggdrasil Beckons (Seekers of Adoulin Mission 5-2, Log ID 12, Mission ID 112), a line-for-line port of
// scripts/missions/soa/5_2_0_Yggdrasil_Beckons.lua (quest rework C3 S8). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current), the mission's Status var a set of bits:
// - Western Adoulin's Levil plays an event 40 (256, 0, 256);
// - Cirdas Caverns' Wavering Flux plays a progressEvent 34 (270, 0, 20, 100, 0, 0, 0, 0) while bit 2 is unset, else
//   answers nothing; 34's finish sets bit 2. The Cirdas Caverns zone-in plays 36 once bit 3 is set and the char lacks
//   Dhokmak's Blood Sigil; 36's finish gives that sigil and completes the mission (Returning to the Trees next) when
//   the char holds Ashrakk's Blood Sigil. Cirdas Caverns [U]'s 1000 finish sets bit 3 and sends the char to Cirdas
//   Caverns (setPos 300 29.998 -79, rotation 64);
// - Yorcia Weald's Wavering Flux plays a progressEvent 3 (263, 0, 200, 100, 379558, 1978, 544958, 0) while bit 0 is
//   unset, else answers nothing; 3's finish sets bit 0. The Yorcia Weald zone-in plays 4 once bit 1 is set and the
//   char lacks Ashrakk's Blood Sigil; 4's finish gives that sigil and completes the mission when the char holds
//   Dhokmak's. Yorcia Weald [U]'s 1000 finish sets bit 1 and sends the char to Yorcia Weald (setPos 34 1.124 372,
//   rotation 0);
// - Leafallia's Aged Stump gives the Sky-Blue Pome unless the char holds it or Ashrakk's Blood Sigil, then the
//   Sun-Yellow Pome unless the char holds it or Dhokmak's Blood Sigil, and answers noAction.
// Kept as the Lua has it: no script starts either 1000 (Cirdas Caverns [U] and Yorcia Weald [U] have no instance or
// fight; the Lua's TODOs assume one); the finishes act on any option; the pomes are not taken (the Lua's notes leave
// that to an instance).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class YggdrasilBeckons : MissionScript
    {
        public YggdrasilBeckons() : base(XI.Quests.MissionLog.SoA, "YGGDRASIL_BECKONS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_2_0_Yggdrasil_Beckons";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ReturningToTheTrees,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(40, 256, 0, 256))
                .Npc(Zone.CirdasCaverns, Npc.CirdasCaverns.WaveringFlux).OnTrigger(q =>
                {
                    if (!q.Mission.IsVarBitsSet("Status", 2))
                    {
                        return QuestReply.ProgressEvent(34, 270, 0, 20, 100, 0, 0, 0, 0);
                    }

                    return null;
                })
                .OnZoneIn(Zone.CirdasCaverns, q =>
                {
                    if (q.Mission.IsVarBitsSet("Status", 3) &&
                        !q.Player.HasKeyItem(KeyItem.DhokmaksBloodSigil))
                    {
                        return QuestReply.Event(36);
                    }

                    return null;
                })
                .OnEventFinish(Zone.CirdasCaverns, 34, q =>
                {
                    q.Mission.SetVarBit("Status", 2);
                })
                .OnEventFinish(Zone.CirdasCaverns, 36, q =>
                {
                    q.Player.GiveKeyItem(KeyItem.DhokmaksBloodSigil);

                    if (q.Player.HasKeyItem(KeyItem.AshrakksBloodSigil))
                    {
                        q.Mission.Complete();
                    }
                })
                .OnEventFinish(Zone.CirdasCavernsU, 1000, q =>
                {
                    q.Mission.SetVarBit("Status", 3);
                    q.Player.SetPos(300, 29.998, -79, 64, Zone.CirdasCaverns);
                })
                .Npc(Zone.YorciaWeald, Npc.YorciaWeald.WaveringFlux).OnTrigger(q =>
                {
                    if (!q.Mission.IsVarBitsSet("Status", 0))
                    {
                        return QuestReply.ProgressEvent(3, 263, 0, 200, 100, 379558, 1978, 544958, 0);
                    }

                    return null;
                })
                .OnZoneIn(Zone.YorciaWeald, q =>
                {
                    if (q.Mission.IsVarBitsSet("Status", 1) &&
                        !q.Player.HasKeyItem(KeyItem.AshrakksBloodSigil))
                    {
                        return QuestReply.Event(4);
                    }

                    return null;
                })
                .OnEventFinish(Zone.YorciaWeald, 3, q =>
                {
                    q.Mission.SetVarBit("Status", 0);
                })
                .OnEventFinish(Zone.YorciaWeald, 4, q =>
                {
                    q.Player.GiveKeyItem(KeyItem.AshrakksBloodSigil);

                    if (q.Player.HasKeyItem(KeyItem.DhokmaksBloodSigil))
                    {
                        q.Mission.Complete();
                    }
                })
                .OnEventFinish(Zone.YorciaWealdU, 1000, q =>
                {
                    q.Mission.SetVarBit("Status", 1);
                    q.Player.SetPos(34, 1.124, 372, 0, Zone.YorciaWeald);
                })
                .Npc(Zone.Leafallia, Npc.Leafallia.AgedStump).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.SkyBluePome) &&
                        !q.Player.HasKeyItem(KeyItem.AshrakksBloodSigil))
                    {
                        q.Player.GiveKeyItem(KeyItem.SkyBluePome);
                    }

                    if (!q.Player.HasKeyItem(KeyItem.SunYellowPome) &&
                        !q.Player.HasKeyItem(KeyItem.DhokmaksBloodSigil))
                    {
                        q.Player.GiveKeyItem(KeyItem.SunYellowPome);
                    }

                    return QuestReply.NoAction();
                });
        }
    }
}
