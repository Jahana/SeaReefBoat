// Yggdrasil (Seekers of Adoulin Mission 2-7-3, Log ID 12, Mission ID 35), a line-for-line port of
// scripts/missions/soa/2_7_3_Yggdrasil.lua (quest rework C3 S2). Levil !pos -87.204 3.350 12.655 256. Its one section
// (current): Western Adoulin's Levil plays 129 (268, the mission status: 1 once the char has declined) while
// xi.soa.helpers.imprimaturGate(player, 30) answers true and the mission's Timer var has come (VanadielUniqueDay() or
// later; The Leafkin Monarch sets it to tomorrow), else 126 (238), an event; 129's finish on option 1 completes the
// mission (Return of the Exorcist next), on another option sets status 1.
// Kept as the Lua has it: the gate is the Lua global, looked up at each call (modules/custom/lua/
// soa_remove_imprimatur_gate.lua overrides it); without the module it is true from Adoulin fame level 4 (0 imprimaturs
// spent against 100 - fame level * 30), and the Timer is read only when the gate is open.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Yggdrasil : MissionScript
    {
        public Yggdrasil() : base(XI.Quests.MissionLog.SoA, "YGGDRASIL") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_7_3_Yggdrasil";

        // mission.areaId
        const int AreaId = MissionLog.Soa;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ReturnOfTheExorcist,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Player.SoaImprimaturGate(30) &&
                        q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        int hasDeclined = q.Player.MissionStatus(AreaId);

                        return QuestReply.ProgressEvent(129, 268, hasDeclined);
                    }
                    else
                    {
                        return QuestReply.Event(126, 238);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 129, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                    }
                    else
                    {
                        q.Player.SetMissionStatus(AreaId, 1);
                    }
                });
        }
    }
}
