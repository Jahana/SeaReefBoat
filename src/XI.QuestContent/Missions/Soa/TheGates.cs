// The Gates (Seekers of Adoulin Mission 4-3-0, Log ID 12, Mission ID 82), a line-for-line port of
// scripts/missions/soa/4_3_0_The_Gates.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Darkened Crevice
// !pos 185.752 27.311 240.72 273. Its one section (current): Western Adoulin's Levil plays 165 (an event); Woh Gates'
// Large Animal Track, while the char lacks the Tuft of Golden Fur, gives it (npcUtil.giveKeyItem) and answers with no
// action, else answers nothing; Woh Gates' zone-in plays 9 at Status 1; 9's finish completes the mission (the title
// Ulbukan Understudy, Morimar next); Cirdas Caverns [U]'s finish of 1000 (the fight cleared) sets the mission's Status
// var to 1 and sends the char to Woh Gates (setPos 182.053 29.962 240.197, rotation 131).
// Kept as the Lua has it: the Lua's note on 1000 (an assumption, to be checked once the instance is implemented: no
// script or instance sends 1000 in Cirdas Caverns [U]); 1000's and 9's finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheGates : MissionScript
    {
        public TheGates() : base(XI.Quests.MissionLog.SoA, "THE_GATES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_0_The_Gates";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Title = Title.UlbukanUnderstudy,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Morimar,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(165))
                .Npc(Zone.WohGates, Npc.WohGates.LargeAnimalTrack).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.TuftOfGoldenFur))
                    {
                        q.Player.GiveKeyItem(KeyItem.TuftOfGoldenFur);

                        return QuestReply.NoAction();
                    }

                    return null;
                })
                .OnZoneIn(Zone.WohGates, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(9);
                    }

                    return null;
                })
                .OnEventFinish(Zone.WohGates, 9, q =>
                {
                    q.Mission.Complete();
                })
                // TODO: The assumption for this mission script is to catch Event 1000 which is
                // sent once the battlefield has been cleared.  This needs to be verified upon
                // implementation of the instance.
                .OnEventFinish(Zone.CirdasCavernsU, 1000, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(182.053, 29.962, 240.197, 131, Zone.WohGates);
                });
        }
    }
}
