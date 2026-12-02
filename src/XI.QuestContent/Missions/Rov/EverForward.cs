// Ever Forward (Rhapsodies of Vana'diel Mission 2-7, Log ID 13, Mission ID 56), a line-for-line port of
// scripts/missions/rov/2_07_Ever_Forward.lua (quest rework C3, R2). Two sections. Section 1 (current): Aht Urhgan
// Whitegate's Imperial Whitegate plays the progress event 166 with text table 0 from ToAU Royal Puppeteer (11) on, else
// UNABLE_TO_PROGRESS_ROV; 166's finish completes the mission (the Cipher: Nashmeira II; Reunited next) and, when that
// succeeds, completes Aphmau's Light (player:completeMission) and adds Reunited (player:addMission). Section 2
// (current, and ToAU Royal Puppeteer or later) puts the same zone section in the ten nation zones (the Lua's own
// nationZones list): onZoneIn 30039, whose finish completes the mission with player:completeMission (no reward) and
// adds Aphmau's Light. Kept as the Lua has it: after mission:complete Reunited is current, so 166's completeMission of
// Aphmau's Light (not current) changes nothing and logs `completeMission: 62 on log 13 is not the current mission`, and
// its addMission of Reunited over Reunited logs `addMission: overwriting current mission 64 of log 13 with 64`; the
// section 2 check does not leave out a Mog House, so a Mog House entry in those cities plays 30039 too; the finishes
// read no option; UNABLE_TO_PROGRESS_ROV is Message priority.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class EverForward : MissionScript
    {
        public EverForward() : base(XI.Quests.MissionLog.RoV, "EVER_FORWARD") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_07_Ever_Forward";

        // mission.areaId, mission.missionId
        const int AreaId = MissionLog.Rov;
        const int MissionId = Mission.Rov.EverForward;

        // nationZones
        static readonly ushort[] NationZones =
        {
            Zone.BastokMarkets,
            Zone.BastokMines,
            Zone.NorthernSanDoria,
            Zone.PortBastok,
            Zone.PortSanDoria,
            Zone.PortWindurst,
            Zone.SouthernSanDoria,
            Zone.WindurstWalls,
            Zone.WindurstWaters,
            Zone.WindurstWoods,
        };

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Item = Item.CipherOfNashmeirasAlterEgoIi,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.Reunited,
            });

            b.State(current: true)
                .Npc(Zone.AhtUrhganWhitegate, Npc.AhtUrhganWhitegate.ImperialWhitegate).OnTrigger(q =>
                {
                    if (q.Player.CurrentMission(MissionLog.Toau) >= Mission.Toau.RoyalPuppeteer)
                    {
                        // NOTE: The first 4 parameters for this event change the available dialogue.  This remains
                        // all zeroes until the player has progressed at least past TOAU21.  No changes are implemented
                        // at this time until viable captures are obtained.

                        return QuestReply.ProgressEvent(166).TextTable(0);
                    }
                    else
                    {
                        return QuestReply.MessageSpecial(Text.AhtUrhganWhitegate.UNABLE_TO_PROGRESS_ROV);
                    }
                })
                .OnEventFinish(Zone.AhtUrhganWhitegate, 166, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.CompleteMissionRaw(MissionLog.Rov, Mission.Rov.AphmausLight);
                        q.Player.AddMission(MissionLog.Rov, Mission.Rov.Reunited);
                    }
                });

            var section = b.State(current: true, when: q =>
                q.Player.CurrentMission(MissionLog.Toau) >= Mission.Toau.RoyalPuppeteer);

            // rovZoneInEvent in each nation zone
            foreach (ushort zoneId in NationZones)
            {
                section
                    .OnZoneIn(zoneId, q =>
                    {
                        return QuestReply.Event(30039);
                    })
                    .OnEventFinish(zoneId, 30039, q =>
                    {
                        q.Player.CompleteMissionRaw(AreaId, MissionId);
                        q.Player.AddMission(MissionLog.Rov, Mission.Rov.AphmausLight);
                    });
            }
        }
    }
}
