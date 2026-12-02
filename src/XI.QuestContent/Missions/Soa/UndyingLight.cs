// Undying Light (Seekers of Adoulin Mission 5-5, Log ID 12, Mission ID 125), a line-for-line port of
// scripts/missions/soa/5_5_0_Undying_Light.lua (quest rework C3 S8). Ploh Trishbahk !pos 100.580 -40.150 -63.830 257.
// Its one section (current):
// - the Western Adoulin zone-in plays 182 when the char comes from Ceizak Battlegrounds (prevZone) at Status 0; 182's
//   update on option 1 sends updateEvent(5, 0, utils.MAX_UINT32 - 1, 975, 4063, 1487, 1999, 4), on option 9
//   updateEvent(0, 0, 1, 0, 0, 0, 1107628388, 4); 182's finish sets the mission's Status var to 1;
// - Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1547 (0, 23, 2964, 0, 33554431, 138785268, 3967, 0) at
//   Status 1, else answers nothing; 1547's finish sets the Status var to 2 and sets the char in Eastern Adoulin (setPos
//   91.751 -40 -63.998, rotation 127);
// - the Eastern Adoulin zone-in plays 1549 at Status 2; 1549's finish completes the mission (The Light Within next)
//   and, when the completion answers true, sets The Light Within's Timer var to VanadielUniqueDay() + 1 and its Status
//   var to 1 (xi.mission.setVar).
// Kept as the Lua has it: the zone-in reads only the previous zone (the Lua's TODO: retail plays 182 only through the
// gate, not on a warp from Ceizak); the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class UndyingLight : MissionScript
    {
        public UndyingLight() : base(XI.Quests.MissionLog.SoA, "UNDYING_LIGHT") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_5_0_Undying_Light";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheLightWithin,
            });

            b.State(current: true)
                .OnZoneIn(Zone.WesternAdoulin, q =>
                {
                    if (q.Player.PreviousZone == Zone.CeizakBattlegrounds &&
                        q.Mission.Var("Status") == 0)
                    {
                        return QuestReply.Event(182);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.WesternAdoulin, 182, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(5, 0, unchecked((int)(uint.MaxValue - 1)), 975, 4063, 1487, 1999, 4);
                    }
                    else if (q.Option == 9)
                    {
                        q.Player.UpdateEvent(0, 0, 1, 0, 0, 0, 1107628388, 4);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 182, q =>
                {
                    q.Mission.SetVar("Status", 1);
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.ProgressEvent(1547, 0, 23, 2964, 0, 33554431, 138785268, 3967, 0);
                    }

                    return null;
                })
                .OnZoneIn(Zone.EasternAdoulin, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        return QuestReply.Event(1549);
                    }

                    return null;
                })
                .OnEventFinish(Zone.EasternAdoulin, 1547, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(91.751, -40, -63.998, 127, Zone.EasternAdoulin);
                })
                .OnEventFinish(Zone.EasternAdoulin, 1549, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.TheLightWithin, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.TheLightWithin, "Status", 1);
                    }
                });
        }
    }
}
