// Ganged Up On (Rhapsodies of Vana'diel Mission 2-16, Log ID 13, Mission ID 80), a line-for-line port of
// scripts/missions/rov/2_16_Ganged_Up_On.lua (quest rework C3, R3). Its one section (current), in Southern San d'Oria
// [S]: the zone-in plays 183 when xi.rhapsodies.charactersAvailable answers true (Lilisette, whom Ganged Up On needs,
// is not in a WotG mission that holds her) and the Status var is 0, else 185 at the Option var 0. 183's update on
// option 1 answers (1, 1, 0, 0) from WotG Fate in Haze (25) on, else (0, 0, 0, 0). 183's finish, with a free slot,
// shows BONDS_STRENGTHENED (3) and completes the mission (the Cipher: Lilisette II; Sacrifice next); with none it shows
// CANNOT_OBTAIN_MYSTIC (messageName, the cipher) and sets Status 1. 185's finish sets Option 1. The Mystic Retriever at
// Status 1: with a free slot BONDS_STRENGTHENED (3) and the mission completed, else ITEM_CANNOT_BE_OBTAINED
// (messageName, the cipher); either way noAction. Kept as the Lua has it: the zone-in plays 185 (once, Option 0) also
// to a char whom charactersAvailable refuses and to a char at Status 1 (the bag full at 183's finish); the Mystic
// Retriever's talk at a Status other than 1 returns nothing (no other handler and no default answers it: a release);
// the finishes and the talk ignore mission:complete's answer; 183's finish reads no option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class GangedUpOn : MissionScript
    {
        public GangedUpOn() : base(XI.Quests.MissionLog.RoV, "GANGED_UP_ON") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_16_Ganged_Up_On";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Item = Item.CipherOfLilisettesAlterEgoIi,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.Sacrifice,
            });

            b.State(current: true)
                .Npc(Zone.SouthernSanDoriaS, Npc.SouthernSanDoriaS.MysticRetriever).OnTrigger(q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        if (q.Player.FreeSlotCount > 0)
                        {
                            q.Text.Special(Text.SouthernSanDoriaS.BONDS_STRENGTHENED, 3);

                            q.Mission.Complete();
                        }
                        else
                        {
                            q.Text.MessageName(Text.SouthernSanDoriaS.ITEM_CANNOT_BE_OBTAINED,
                                Item.CipherOfLilisettesAlterEgoIi);
                        }

                        return QuestReply.NoAction();
                    }

                    return null;
                })
                .OnZoneIn(Zone.SouthernSanDoriaS, q =>
                {
                    if (q.Player.RhapsodiesCharactersAvailable() &&
                        q.Mission.Var("Status") == 0)
                    {
                        // Lilisette is required for this event to occur, and was tested during repeat of Where It All
                        // Began to reobtain Moonshade earring.  There are two patterns of parameters that were
                        // captured, with the known breakpoint of being above or below WotG26 (Fate in Haze)

                        // WotG8          : 0, 0, 0, 0
                        // WotG26, WotG50 : 1, 1, 0, 0

                        return QuestReply.Event(183);
                    }
                    else if (q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.Event(185);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.SouthernSanDoriaS, 183, q =>
                {
                    if (q.Option == 1)
                    {
                        int[] updateParams = { 0, 0, 0, 0 };

                        if (q.Player.CurrentMission(MissionLog.Wotg) >= Mission.Wotg.FateInHaze)
                        {
                            updateParams[0] = 1;
                            updateParams[1] = 1;
                        }

                        q.Player.UpdateEvent(updateParams);
                    }
                })
                .OnEventFinish(Zone.SouthernSanDoriaS, 183, q =>
                {
                    if (q.Player.FreeSlotCount > 0)
                    {
                        q.Text.Special(Text.SouthernSanDoriaS.BONDS_STRENGTHENED, 3);

                        q.Mission.Complete();
                    }
                    else
                    {
                        q.Text.MessageName(Text.SouthernSanDoriaS.CANNOT_OBTAIN_MYSTIC,
                            Item.CipherOfLilisettesAlterEgoIi);
                        q.Mission.SetVar("Status", 1);
                    }
                })
                .OnEventFinish(Zone.SouthernSanDoriaS, 185, q =>
                {
                    q.Mission.SetVar("Option", 1);
                });
        }
    }
}
