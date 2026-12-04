// Eddies of Despair (I) (Rhapsodies of Vana'diel Mission 1-10, Log ID 13, Mission ID 22), a line-for-line port of
// scripts/missions/rov/1_10_Eddies_of_Despair_I.lua (quest rework C3, R1). Undulating Confluence !pos -204.531 -20.027
// 75.318 126. Its one section (current): Qufim Island's Undulating Confluence plays 64 at priority 1005 with option 0
// the zone id and option 7 isLionGhost (Zilart's The Celestial Nexus completed: 1, else 0); 64's finish sends the char
// to Escha - Zi'Tah (xi.teleport.to, ESCHA_ZITAH), whose zone-in plays 1. 1's update on option 1 answers (0, 0, 0, 0,
// 0, 0, 0, isLionGhost as 2 or 0); 1's finish completes the mission (A Land After Time next). Kept as the Lua has it:
// 64's finish reads no option; 1's finish ignores mission:complete's answer. Retail over the Lua: 64's option 0 (the
// Lua passes only [7]); retail's cs 64 has num[0] = 126 (retailtap-20261121-184455 19:39:22, RD1 R3).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class EddiesOfDespairI : MissionScript
    {
        public EddiesOfDespairI() : base(XI.Quests.MissionLog.RoV, "EDDIES_OF_DESPAIR_I") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_10_Eddies_of_Despair_I";

        // xi.teleport.id.ESCHA_ZITAH
        const int TeleportEschaZitah = 64;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.ALandAfterTime,
            });

            b.State(current: true)
                .Npc(Zone.QufimIsland, Npc.QufimIsland.UndulatingConfluence).OnTrigger(q =>
                {
                    int isLionGhost =
                        q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 1 : 0;

                    return QuestReply.Event(64).Option(0, q.Zone).Option(7, isLionGhost).SetPriority(1005);
                })
                .OnEventFinish(Zone.QufimIsland, 64, q =>
                {
                    q.Player.TeleportTo(TeleportEschaZitah);
                })
                .OnZoneIn(Zone.EschaZitah, q =>
                {
                    return QuestReply.Event(1);
                })
                .OnEventUpdate(Zone.EschaZitah, 1, q =>
                {
                    if (q.Option == 1)
                    {
                        int isLionGhost =
                            q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 2 : 0;

                        q.Player.UpdateEvent(0, 0, 0, 0, 0, 0, 0, isLionGhost);
                    }
                })
                .OnEventFinish(Zone.EschaZitah, 1, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
