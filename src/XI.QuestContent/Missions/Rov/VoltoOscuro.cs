// Volto Oscuro (Rhapsodies of Vana'diel Mission 1-17, Log ID 13, Mission ID 40), a line-for-line port of
// scripts/missions/rov/1_17_Volto_Oscuro.lua (quest rework C3, R2). Oaken Door !pos 97 -7 -12 252. Its one section
// (current): Norg's _700 (Oaken Door), with no hasSeenEvent var, plays 279 at priority 1005 with option 7 metTenzen
// (CoP current at A Vessel Without a Captain (318) or later: 1, else 0); with it set, the talk completes the mission
// and answers noAction. 279's finish completes the mission (the Cipher: Zeid II; Ring My Bell next) and, when that
// fails (no room for the cipher), sets hasSeenEvent 1. Kept as the Lua has it: the finish reads no option; the noAction
// arm answers whether or not the completion succeeds.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class VoltoOscuro : MissionScript
    {
        public VoltoOscuro() : base(XI.Quests.MissionLog.RoV, "VOLTO_OSCURO") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_17_Volto_Oscuro";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Item = Item.CipherOfZeidsAlterEgoIi,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.RingMyBell,
            });

            b.State(current: true)
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(q =>
                {
                    if (q.Mission.Var("hasSeenEvent") == 0)
                    {
                        // Tenzen parameter causes a small difference in dialogue if you answer that you do not know
                        // who he is.  This uses the logic previously implemented in 1-18 for determining the value.

                        int promathiaMission = q.Player.CurrentMission(MissionLog.Cop);
                        int metTenzen = (promathiaMission >= Mission.Cop.AVesselWithoutACaptain) ? 1 : 0;

                        return QuestReply.Event(279).Option(7, metTenzen).SetPriority(1005);
                    }
                    else
                    {
                        q.Mission.Complete();
                        return QuestReply.NoAction();
                    }
                })
                .OnEventFinish(Zone.Norg, 279, q =>
                {
                    if (!q.Mission.Complete())
                    {
                        q.Mission.SetVar("hasSeenEvent", 1);
                    }
                });
        }
    }
}
