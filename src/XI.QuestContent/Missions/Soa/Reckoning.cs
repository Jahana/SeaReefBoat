// Reckoning (Seekers of Adoulin Mission 5-4, Log ID 12, Mission ID 121), a line-for-line port of
// scripts/missions/soa/5_4_0_Reckoning.lua (quest rework C3 S8). Ominous Postern !pos 118 37.5 20 277. Its one section
// (current): the Ra'Kaznar Turris zone-in plays 3 at Status 1, whose finish completes the mission (the Awakened
// Crystallized Psyche; Abomination next); Ra'Kaznar Turris' 32001 finish sets the mission's Status var to 1 and sets
// the char in Ra'Kaznar Turris (setPos 132.2 39.75 20, rotation 0); the Ra'Kaznar Inner Court afterZoneIn, while the
// char lacks the Crystallized Psyche and the Status var is 0, gives the Crystallized Psyche.
// Kept as the Lua has it: no script starts 32001 in Ra'Kaznar Turris (no battlefield file holds the fight; the Lua's
// TODO leaves it to "the BCNM script"), and its finish reads no battlefield id; the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Reckoning : MissionScript
    {
        public Reckoning() : base(XI.Quests.MissionLog.SoA, "RECKONING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_4_0_Reckoning";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.AwakenedCrystallizedPsyche,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Abomination,
            });

            b.State(current: true)
                .OnZoneIn(Zone.RakaznarTurris, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(3);
                    }

                    return null;
                })
                .OnEventFinish(Zone.RakaznarTurris, 3, q =>
                {
                    q.Mission.Complete();
                })
                .OnEventFinish(Zone.RakaznarTurris, 32001, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(132.2, 39.75, 20, 0, Zone.RakaznarTurris);
                })
                .OnAfterZoneIn(Zone.RakaznarInnerCourt, q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.CrystallizedPsyche) &&
                        q.Mission.Var("Status") == 0)
                    {
                        q.Player.GiveKeyItem(KeyItem.CrystallizedPsyche);
                    }

                    return null;
                });
        }
    }
}
