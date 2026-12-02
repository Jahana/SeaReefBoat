// The Beginning (Rhapsodies of Vana'diel Mission 1-5, Log ID 13, Mission ID 6), a line-for-line port of
// scripts/missions/rov/1_05_The_Beginning.lua (quest rework C3, R1). Tonasav !pos -18.1 -8 28.4 249; Pacomart
// !pos -14.4 -1 -30.6 248; Comitiolus !pos 100 -7 -13 252; Heillal !pos 30.8 -5.8 2.3 252; Oaken Door !pos 97 -7 -12
// 252. Its one section (current): Selbina's Pacomart plays the progress event 179 at status 1, and Mhaura's Tonasav 371
// at status 2; each finish on option 1 sets the char down at (0, 0, 0) in Norg. In Norg, _700 plays 276 and Comitiolus
// DIDYA_GET_BUMPED, both at priority 1005 (above a progress event), and Heillal the progress event 281; 276's finish
// completes the mission (the Reisenjima Sanctorium Orb, Flames of Prayer next). Kept as the Lua has it: Pacomart's and
// Tonasav's own scripts (npcs/Pacomart.lua, npcs/Tonasav.lua, which stay) set the same position on the same finish
// with no mission test; 276's finish ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class TheBeginning : MissionScript
    {
        public TheBeginning() : base(XI.Quests.MissionLog.RoV, "THE_BEGINNING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_05_The_Beginning";

        // mission.areaId
        const int AreaId = MissionLog.Rov;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.ReisenjimaSanctoriumOrb,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.FlamesOfPrayer,
            });

            b.State(current: true)
                .Npc(Zone.Selbina, Npc.Selbina.Pacomart).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 1)
                    {
                        return QuestReply.ProgressEvent(179);
                    }

                    return null;
                })
                .OnEventFinish(Zone.Selbina, 179, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetPos(0, 0, 0, 0, Zone.Norg);
                    }
                })
                .Npc(Zone.Mhaura, Npc.Mhaura.Tonasav).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 2)
                    {
                        return QuestReply.ProgressEvent(371);
                    }

                    return null;
                })
                .OnEventFinish(Zone.Mhaura, 371, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetPos(0, 0, 0, 0, Zone.Norg);
                    }
                })
                // RoV objectives are highest priority, set higher than progressEvent (1000)
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(QuestReply.Event(276).SetPriority(1005))
                .Npc(Zone.Norg, Npc.Norg.Comitiolus)
                .OnTrigger(QuestReply.MessageSpecial(Text.Norg.DIDYA_GET_BUMPED).SetPriority(1005))
                .Npc(Zone.Norg, Npc.Norg.Heillal).OnTrigger(QuestReply.ProgressEvent(281))
                .OnEventFinish(Zone.Norg, 276, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
