// Ring My Bell (Rhapsodies of Vana'diel Mission 1-18, Log ID 13, Mission ID 42), a line-for-line port of
// scripts/missions/rov/1_18_Ring_My_Bell.lua (quest rework C3, R2). Oaken Door !pos 97 -7 -12 252. Its one section
// (current): Norg's _700 (Oaken Door) plays 284 at priority 1005 with (metTenzen, metPrishe) when
// xi.rhapsodies.charactersAvailable answers true (Tenzen, whom Ring My Bell needs, is not in a CoP mission that holds
// him), else 283 at priority 1005. metPrishe is 1 from CoP Distant Beliefs (228) on; metTenzen 1 from A Vessel Without
// a Captain (318) on and 2 from Dawn (840) on. 284's finish completes the mission (Spirits Awoken next). Kept as the
// Lua has it: the finish reads no option and ignores mission:complete's answer; 283 has no finish.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class RingMyBell : MissionScript
    {
        public RingMyBell() : base(XI.Quests.MissionLog.RoV, "RING_MY_BELL") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_18_Ring_My_Bell";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.SpiritsAwoken,
            });

            b.State(current: true)
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(q =>
                {
                    if (q.Player.RhapsodiesCharactersAvailable())
                    {
                        // Below params change depending on how well you know COP characters. The precise COP mission
                        // values are currently unknown. What's known from retail is that a character that has never
                        // started COP gets Tenzen and Prishe params of 0, while characters who have completed it get
                        // Tenzen value of 2 and Prishe value of 1. Currently chosen missions which assign Tenzen and
                        // Prishe values of 1 are guessed (first meeting in COP)

                        int promathiaMission = q.Player.CurrentMission(MissionLog.Cop);
                        int metPrishe = (promathiaMission >= Mission.Cop.DistantBeliefs) ? 1 : 0;
                        int metTenzen = (promathiaMission >= Mission.Cop.AVesselWithoutACaptain) ? 1 : 0;

                        if (metTenzen == 1)
                        {
                            metTenzen = (promathiaMission >= Mission.Cop.Dawn) ? 2 : 1;
                        }

                        return QuestReply.Event(284, metTenzen, metPrishe).SetPriority(1005);
                    }
                    else
                    {
                        return QuestReply.Event(283).SetPriority(1005);
                    }
                })
                .OnEventFinish(Zone.Norg, 284, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
