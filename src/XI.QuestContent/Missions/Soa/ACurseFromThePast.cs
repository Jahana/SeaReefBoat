// A Curse from the Past (Seekers of Adoulin Mission 3-1-2, Log ID 12, Mission ID 39), a line-for-line port of
// scripts/missions/soa/3_1_2_A_Curse_from_the_Past.lua (quest rework C3 S3). Rigobertine !pos 68.022 -40.150 10.703
// 257; Fontis Xanira !pos 17.350 1 -21.248 256; Sunrise Beacon !pos 115.167 32 177.887 256; Erminold !pos 50.949 -40
// -90.942 257. Its one section (current). Eastern Adoulin: Behsa Alehgo plays 1523 (an important event) with the
// Eternal Flame, else nothing; Erminold plays 1525 at status 2, else nothing, and 1525's finish completes the mission
// (the Weather Vane Wings, The Purgation next); Ploh Trishbahk, below status 2, plays 1519 while the mission's Option
// var is 0 (its finish sets Option 1), else 1520 (an event, once per zone), and from status 2 1524 (an important
// event); Rigobertine plays 1521 without the Eternal Flame (its finish gives the flame through npcUtil.giveKeyItem and
// sets status 1), else 1522 (an event, once per zone). Western Adoulin: Fontis Xanira, without the Vial of Untainted
// Holy Water at status 1, sets status 2 when the char holds the Piece of a Stone Wall and gives the vial (a key item
// action); Sunrise Beacon the same with the stone and the vial swapped; otherwise each answers nothing; Levil plays
// 138 (an event).
// Kept as the Lua has it: 1525's finish completes on any option; the vial and the stone are given in either order, and
// the second of them sets status 2.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ACurseFromThePast : MissionScript
    {
        public ACurseFromThePast() : base(XI.Quests.MissionLog.SoA, "A_CURSE_FROM_THE_PAST") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_1_2_A_Curse_from_the_Past";

        // mission.areaId
        const int AreaId = MissionLog.Soa;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.WeatherVaneWings,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ThePurgation,
            });

            b.State(current: true)
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.BehsaAlehgo).OnTrigger(q =>
                {
                    if (q.Player.HasKeyItem(KeyItem.EternalFlame))
                    {
                        return QuestReply.Event(1523).ImportantEvent();
                    }

                    return null;
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.Erminold).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 2)
                    {
                        return QuestReply.ProgressEvent(1525);
                    }

                    return null;
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) < 2)
                    {
                        if (q.Mission.Var("Option") == 0)
                        {
                            return QuestReply.ProgressEvent(1519);
                        }
                        else
                        {
                            return QuestReply.Event(1520).OncePerZone();
                        }
                    }
                    else
                    {
                        return QuestReply.Event(1524).ImportantEvent();
                    }
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.Rigobertine).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.EternalFlame))
                    {
                        return QuestReply.ProgressEvent(1521);
                    }
                    else
                    {
                        return QuestReply.Event(1522).OncePerZone();
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1519, q =>
                {
                    q.Mission.SetVar("Option", 1);
                })
                .OnEventFinish(Zone.EasternAdoulin, 1521, q =>
                {
                    q.Player.GiveKeyItem(KeyItem.EternalFlame);
                    q.Player.SetMissionStatus(AreaId, 1);
                })
                .OnEventFinish(Zone.EasternAdoulin, 1525, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.FontisXanira).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.VialOfUntaintedHolyWater) &&
                        q.Player.MissionStatus(AreaId) == 1)
                    {
                        if (q.Player.HasKeyItem(KeyItem.PieceOfAStoneWall))
                        {
                            q.Player.SetMissionStatus(AreaId, 2);
                        }

                        return QuestReply.KeyItem(KeyItem.VialOfUntaintedHolyWater);
                    }

                    return null;
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.SunriseBeacon).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.PieceOfAStoneWall) &&
                        q.Player.MissionStatus(AreaId) == 1)
                    {
                        if (q.Player.HasKeyItem(KeyItem.VialOfUntaintedHolyWater))
                        {
                            q.Player.SetMissionStatus(AreaId, 2);
                        }

                        return QuestReply.KeyItem(KeyItem.PieceOfAStoneWall);
                    }

                    return null;
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(138));
        }
    }
}
