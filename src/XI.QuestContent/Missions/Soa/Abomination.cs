// Abomination (Seekers of Adoulin Mission 5-4-1, Log ID 12, Mission ID 123), a line-for-line port of
// scripts/missions/soa/5_4_1_Abomination.lua (quest rework C3 S8). Ominous Postern !pos 118 37.5 20 277. Its one
// section (current): the Ra'Kaznar Turris zone-in plays 4 at Status 1, whose finish sets the mission's Status var to
// 2 and sends the char to Ceizak Battlegrounds (setPos 273.43 0.071 -233.61, rotation 168); Ra'Kaznar Turris' 32001
// finish sets the Status var to 1 and sets the char in Ra'Kaznar Turris (setPos 132.2 39.75 20, rotation 0); the
// Ceizak Battlegrounds zone-in plays 29 at Status 2, whose finish completes the mission (Undying Light next); the
// Ra'Kaznar Inner Court afterZoneIn, while the char lacks the Awakened Crystallized Psyche and the Status var is 0,
// gives it.
// A rival line: hundreds of flows hold Abomination current to keep the SoA log off their zones; it answers only in
// the three zones above.
// Kept as the Lua has it: no script starts 32001 in Ra'Kaznar Turris (no battlefield file holds the fight; the Lua's
// TODO leaves it to "the BCNM script"), and its finish reads no battlefield id; the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Abomination : MissionScript
    {
        public Abomination() : base(XI.Quests.MissionLog.SoA, "ABOMINATION") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_4_1_Abomination";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.UndyingLight,
            });

            b.State(current: true)
                .OnZoneIn(Zone.RakaznarTurris, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(4);
                    }

                    return null;
                })
                .OnEventFinish(Zone.RakaznarTurris, 4, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(273.43, 0.071, -233.61, 168, Zone.CeizakBattlegrounds);
                })
                .OnEventFinish(Zone.RakaznarTurris, 32001, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(132.2, 39.75, 20, 0, Zone.RakaznarTurris);
                })
                .OnZoneIn(Zone.CeizakBattlegrounds, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        return QuestReply.Event(29);
                    }

                    return null;
                })
                .OnEventFinish(Zone.CeizakBattlegrounds, 29, q =>
                {
                    q.Mission.Complete();
                })
                .OnAfterZoneIn(Zone.RakaznarInnerCourt, q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.AwakenedCrystallizedPsyche) &&
                        q.Mission.Var("Status") == 0)
                    {
                        q.Player.GiveKeyItem(KeyItem.AwakenedCrystallizedPsyche);
                    }

                    return null;
                });
        }
    }
}
