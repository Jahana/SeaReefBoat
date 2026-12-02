// Welcome! To My Decrepit Domicile (A Moogle Kupo d'Etat Mission 4, Log ID 10, Mission ID 3), a line-for-line port of
// scripts/missions/amk/04_Welcome_To_My_Decrepit_Domicile.lua (quest rework C3 A2). Inconspicuous Door !pos -15 1.300
// 68 244; the key items come from HELM (xi.amk.helpers.helmTrade). Three sections on the AMK status, each Upper Jeuno's
// Inconspicuous Door: status 0, with the Sturdy Metal Strip 10179, else the reminder 10186; 10179's finish takes the
// strip and sets status 1. Status 1, with the Piece of Rugged Tree Bark 10180, else 10187; 10180's finish takes the
// bark and sets status 2. Status 2, with the Savory Lamb Roast 10181, else 10188; 10181's finish completes the mission
// (Curses! A Horrifically Harrowing Hex next) and takes the roast when the completion succeeded. Kept as the Lua has
// it: the finishes read no option; the strip and the bark are taken whatever else happens, the roast only after the
// completion (which, with no item in the reward, always succeeds); the Lua's "refactor to Harvesting_Point onTrade"
// TODO.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class WelcomeToMyDecrepitDomicile : MissionScript
    {
        public WelcomeToMyDecrepitDomicile() : base(XI.Quests.MissionLog.AMK, "WELCOME_TO_MY_DECREPIT_DOMICILE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/04_Welcome_To_My_Decrepit_Domicile";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.CursesAHorrificallyHarrowingHex,
            });

            // 0: Sturdy metal strip
            b.State(current: true, status: 0)
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    if (q.Player.HasKeyItem(KeyItem.SturdyMetalStrip))
                    {
                        return QuestReply.ProgressEvent(10179);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(10186); // Reminder
                    }
                })
                .OnEventFinish(Zone.UpperJeuno, 10179, q =>
                {
                    q.Player.DelKeyItem(KeyItem.SturdyMetalStrip);
                    q.Player.SetMissionStatus(MissionLog.Amk, 1);
                });

            // 1: Piece of rugged tree bark
            b.State(current: true, status: 1)
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    if (q.Player.HasKeyItem(KeyItem.PieceOfRuggedTreeBark))
                    {
                        return QuestReply.ProgressEvent(10180);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(10187); // Reminder
                    }
                })
                .OnEventFinish(Zone.UpperJeuno, 10180, q =>
                {
                    q.Player.DelKeyItem(KeyItem.PieceOfRuggedTreeBark);
                    q.Player.SetMissionStatus(MissionLog.Amk, 2);
                });

            // 2: Savory lamb roast
            b.State(current: true, status: 2)
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    if (q.Player.HasKeyItem(KeyItem.SavoryLambRoast))
                    {
                        return QuestReply.ProgressEvent(10181);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(10188); // Reminder
                    }
                })
                .OnEventFinish(Zone.UpperJeuno, 10181, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.SavoryLambRoast);
                    }
                });
        }
    }
}
