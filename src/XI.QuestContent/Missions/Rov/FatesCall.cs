// Fate's Call (Rhapsodies of Vana'diel Mission 1-12, Log ID 13, Mission ID 28), a line-for-line port of
// scripts/missions/rov/1_12_Fates_Call.lua (quest rework C3, R1). Its one section (current, and the char's rank in its
// own nation above 5, or that nation's log on The Shadow Lord (xi.mission.id.nation.SHADOW_LORD, 15) at status 4 or
// more) puts the same zone section in the ten entry zones of Rhapsodies of Vana'diel (RhapsodiesOfVanadiel.
// RovEntryZones, the Lua's own rovEntryZones copy of that table): onZoneIn 30036, whose finish completes the mission
// (What Lies Beyond next). Kept as the Lua has it: unlike 1-1's section, the check does not leave out a Mog House, so a
// Mog House entry in those cities plays 30036 too; the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class FatesCall : MissionScript
    {
        public FatesCall() : base(XI.Quests.MissionLog.RoV, "FATES_CALL") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_12_Fates_Call";

        // xi.mission.id.nation.SHADOW_LORD: the nation logs' The Shadow Lord
        const int NationShadowLord = 15;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.WhatLiesBeyond,
            });

            var section = b.State(current: true, when: q =>
            {
                int pNation = q.Player.Nation;

                return q.Player.Rank(pNation) > 5 ||
                    (q.Player.CurrentMission(pNation) == NationShadowLord && q.Player.MissionStatus(pNation) >= 4);
            });

            // rovZoneInEvent in each entry zone
            foreach (ushort zoneId in RhapsodiesOfVanadiel.RovEntryZones)
            {
                section
                    .OnZoneIn(zoneId, q =>
                    {
                        return QuestReply.Event(30036);
                    })
                    .OnEventFinish(zoneId, 30036, q =>
                    {
                        q.Mission.Complete();
                    });
            }
        }
    }
}
