// Keep On Giving (Rhapsodies of Vana'diel Mission 2-22, Log ID 13, Mission ID 98; the Lua header's !addmission says
// 96), a line-for-line port of scripts/missions/rov/2_22_Keep_On_Giving.lua (quest rework C3, R3). qm_rov2_20 !pos
// -44.741 -23.753 568.504 25. Its one section (current), at Misareaux Coast's qm_rov2_20: a trade that matches the dish
// of the Option var (0: a Beef Stewpot, 1: a Serving of Zaru Soba, 2: 30 Spicy Crackers; npcUtil.tradeMatches, so
// exactly that) plays the progress event 17 (rotzParam, 23), rotzParam 3 with Zilart The Celestial Nexus completed,
// else 1; a talk plays the progress event 19 (Option). 17's finish completes the mission (Past Imperfect next) and,
// when the completion succeeds, takes the trade. Kept as the Lua has it: an Option the table does not hold (past 2)
// asks tradeMatches with an empty list (the Lua's { nil }), which no trade matches; a trade that does not match returns
// nothing (qm_rov2_20 has no script, and its DefaultActions answers talks only).
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class KeepOnGiving : MissionScript
    {
        public KeepOnGiving() : base(XI.Quests.MissionLog.RoV, "KEEP_ON_GIVING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_22_Keep_On_Giving";

        static readonly Dictionary<int, (int Item, int Qty)> ItemOptions = new Dictionary<int, (int Item, int Qty)>
        {
            [0] = (Item.BeefStewpot, 1),
            [1] = (Item.ServingOfZaruSoba, 1),
            [2] = (Item.SpicyCracker, 30),
        };

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.PastImperfect,
            });

            b.State(current: true)
                .Npc(Zone.MisareauxCoast, Npc.MisareauxCoast.qmrov220).OnTrade(q =>
                {
                    // { requiredTrade }: an empty list when the table has no row for the Option
                    var requiredTrade = ItemOptions.TryGetValue(q.Mission.Var("Option"), out var row)
                        ? new[] { row }
                        : new (int Item, int Qty)[0];

                    if (q.Trade.Matches(requiredTrade))
                    {
                        // NOTE: First parameter is dependent on RotZ completion status regarding Kam'lanaut living.
                        // With minimal requirements, this was '1', while with RotZ completed this was '3'

                        int rotzParam =
                            q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 3 : 1;

                        return QuestReply.ProgressEvent(17, rotzParam, 23).FinishingAtStart();
                    }

                    return null;
                })
                .OnTrigger(q => QuestReply.ProgressEvent(19, q.Mission.Var("Option")))
                .OnEventFinish(Zone.MisareauxCoast, 17, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Trade.Complete();
                    }
                });
        }
    }
}
