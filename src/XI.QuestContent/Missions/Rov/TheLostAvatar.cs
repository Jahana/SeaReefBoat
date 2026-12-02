// The Lost Avatar (Rhapsodies of Vana'diel Mission 1-16, Log ID 13, Mission ID 36), a line-for-line port of
// scripts/missions/rov/1_16_The_Lost_Avatar.lua (quest rework C3, R2). qm11 !pos -409.553 17.356 -380.626 123. Its one
// section (current): Yuhtunga Jungle's qm11 plays the progress event 213 at RoV status 1; at any other status it pops
// Siren (npcUtil.popFromQM with { look = true, hide = 0 }, the claim popFromQM's default) and shows
// SENSE_OF_FOREBODING, or NOW_IS_NOT_THE_TIME when it does not pop (Siren already up). Siren's death sets RoV status 1
// for every alliance member in the zone who has the mission current (OnMobDeath's ForAlliance loop); 213's finish
// completes the mission (Rhapsody in Azure; Volto Oscuro next). Kept as the Lua has it: the pop runs at each talk at a
// status other than 1; the messages are Message priority, which beats qm11's DefaultActions NOTHING_OUT_OF_ORDINARY
// (qm11 has no script of its own, so no fallback turn); the finish reads no option and ignores mission:complete's
// answer. Not a Lua quirk but the C# call's form: PopFromQmSeries hands popFromQM the one mob id as a one-entry list
// (count 1) where the Lua passes the id itself; popFromQM reads both alike (globals/npc_util.lua:59-68).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class TheLostAvatar : MissionScript
    {
        public TheLostAvatar() : base(XI.Quests.MissionLog.RoV, "THE_LOST_AVATAR") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_16_The_Lost_Avatar";

        // mission.areaId
        const int AreaId = MissionLog.Rov;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.RhapsodyInAzure,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.VoltoOscuro,
            });

            b.State(current: true)
                .Npc(Zone.YuhtungaJungle, Npc.YuhtungaJungle.qm11).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 1)
                    {
                        return QuestReply.ProgressEvent(213);
                    }
                    else
                    {
                        if (q.Player.PopFromQmSeries(Mob.YuhtungaJungle.SIREN, 1, hide: 0, claim: true, look: true))
                        {
                            return QuestReply.MessageSpecial(Text.YuhtungaJungle.SENSE_OF_FOREBODING);
                        }
                        else
                        {
                            return QuestReply.MessageSpecial(Text.YuhtungaJungle.NOW_IS_NOT_THE_TIME);
                        }
                    }
                })
                .Npc(Zone.YuhtungaJungle, Npc.YuhtungaJungle.Siren).OnMobDeath(q =>
                {
                    q.Player.SetMissionStatus(AreaId, 1);
                })
                .OnEventFinish(Zone.YuhtungaJungle, 213, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
