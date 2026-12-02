// Melvien de Malecroix (Seekers of Adoulin Mission 4-1-1, Log ID 12, Mission ID 72), a line-for-line port of
// scripts/missions/soa/4_1_1_Melvien_de_Malecroix.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256,
// Kipligg !pos -32 0 22 256, Port Storage !pos 85.578 30.5 180.639 256. Its one section (current): Western Adoulin's
// Kipligg plays a progressEvent 162 (256, 1, 256); Levil plays 161 (an event); the Port Storage draws one of the five
// item sets (math.randomInt(1, 5)), writes it to Courier Catastrophe's Option var and plays a progressEvent 156 with
// the five items, then the drawn set's item and count; 156's finish completes the mission (Courier Catastrophe next).
// Kept as the Lua has it: the Lua's note on the draw (the item is said to depend on the bond with Arciela, so it is
// drawn at random until that is known); the Option var is written on every trigger, before the event; 156's finish
// completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class MelvienDeMalecroix : MissionScript
    {
        public MelvienDeMalecroix() : base(XI.Quests.MissionLog.SoA, "MELVIEN_DE_MALECROIX") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_1_1_Melvien_de_Malecroix";

        // the Lua's missionItems: the item and the count of each set, Option 1 to 5
        static readonly (int Item, int Qty)[] MissionItems =
        {
            (Item.EftSkin, 5),
            (Item.LockOfManticoreHair, 4),
            (Item.BuffaloHorn, 1),
            (Item.SquareOfManticoreLeather, 1),
            (Item.SquareOfBuffaloLeather, 1),
        };

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.CourierCatastrophe,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Kipligg)
                    .OnTrigger(QuestReply.ProgressEvent(162, 256, 1, 256))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(161))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.PortStorage).OnTrigger(q =>
                {
                    // TODO: This item is reportedly determined by the level of the player's bond with Arciela,
                    // and could possibly be related to choices made with optional dialogue during previous missions
                    // where an event update is displayed.  Until this is determined, randomly select item.
                    // Reference: http://www.famitsu.com/news/201412/12067432.html
                    int selectedSet = q.Player.RandomInt(1, MissionItems.Length);

                    q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.CourierCatastrophe, "Option", selectedSet);

                    return QuestReply.ProgressEvent(156,
                        Item.EftSkin,
                        Item.LockOfManticoreHair,
                        Item.BuffaloHorn,
                        Item.SquareOfManticoreLeather,
                        Item.SquareOfBuffaloLeather,
                        MissionItems[selectedSet - 1].Item,
                        MissionItems[selectedSet - 1].Qty);
                })
                .OnEventFinish(Zone.WesternAdoulin, 156, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
