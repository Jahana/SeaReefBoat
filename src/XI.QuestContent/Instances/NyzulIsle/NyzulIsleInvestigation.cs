// Nyzul Isle Investigation, the instance (Assault 51; Nyzul Isle, instance 7704, !instance 7704), a line-for-line port
// of scripts/zones/Nyzul_Isle/instances/nyzul_isle_investigation.lua (quest rework C5 I2). Alzadaal Undersea Ruins'
// Runic Seal (_20m.lua) enters through xi.instance (Lua, instance.lua's lookup row 7704); the floors are
// scripts/globals/nyzul.lua and scripts/globals/nyzul/* (Lua, ruling D5), which the hooks call by name, and the floor
// data (xi.nyzul.objective, gearObjective, FloorLayout) is read from those globals at the call. registryRequirements
// and entryRequirements: the Nyzul Isle Assault Orders. onInstanceCreated is an empty function (a field the engine
// calls); onInstanceCreatedCallback is xi.instance's, then 405 updated with seven 3s for each party member in the
// entrance zone ("kill the Nyzul Isle update spam"). afterInstanceRegister: COMMENCE (51) and TIME_TO_COMPLETE by
// messageName, the Undersea Ruins Fireflies (a temporary item), the assaultEntered var, the orders taken with
// KEYITEM_LOST. onInstanceTimeUpdate is xi.instance.updateInstanceTime with Nyzul Isle's texts; onInstanceFailure:
// MISSION_FAILED (10, 10) and cutscene 1 for each char. onInstanceProgressUpdate: above 0, xi.nyzul.handleProgress and,
// when it answers true, xi.nyzul.activateRuneOfTransfer. onInstanceComplete is an empty function. The event hooks (the
// engine's event fallback): 95's update, for the rune handler only, sets the floor up (PickSetPoint); 1's finish sends
// every char of the run to Alzadaal Undersea Ruins, 95's (the rune handler only) runs xi.nyzul.prepareMobs,
// removePathos and addFloorPathos and clears the handler. PickSetPoint (the Lua's local pickSetPoint): the layout drawn
// (math.randomInt(1, #FloorLayout - 1)), the gear objective cleared; every 20th floor the enemy leader on layout 0;
// else one draw in 30 a free floor (once per run: the freeFloor var), whose objective the entrance rune completes 9 s
// on (its timer, FreeFloorDone: setProgress(15)); else the objectives Eliminate enemy leader to Eliminate all enemies,
// the current stage's taken out (not on stage 0 or 6), one picked by utils.randomEntry, and on a draw of 5 in 30 a gear
// objective (AVOID_AGRO to DO_NOT_DESTROY). The first of the two transfer runes still DISAPPEAR is set at the layout's
// point (animation sub 0, NORMAL); each char of the run is set there and told WELCOME_TO_FLOOR (the floor twice) and,
// but on a free floor, the objective's text (OBJECTIVE_TEXT_OFFSET + stage) and any gear objective's
// (ELIMINATE_ALL_ENEMIES + it); the rune menu drawn (1 to 20). Kept as the Lua has it: instance:getTimeLimit() / 60 is
// a Lua division, here an int one (the message's number is a uint32, so the quotient truncates the same);
// table.remove(objective, stage) takes the stage as a place in the list, not as an objective (the same while the list
// starts at Eliminate enemy leader, 1); onInstanceComplete is never reached (no script completes this run). The free
// floor's timer is an instance callback (I1's seam, label callback:freeFloorDone): the Lua closure reads
// m:getInstance(), the run of the entrance rune it fired on; the port captures the run at the arming instead
// (a.CapturedInstance(0)), the same run, since the entrance rune is that run's own NPC.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.NyzulIsle
{
    public sealed class NyzulIsleInvestigation : InstanceScript
    {
        public NyzulIsleInvestigation() : base(7704, "Nyzul_Isle", "nyzul_isle_investigation") { }

        // xi.status.NORMAL, DISAPPEAR (scripts/enum/status.codegen.lua:7, 9)
        public const int StatusNormal = 0, StatusDisappear = 2;
        // the Lua globals the floors read (scripts/globals/nyzul.lua)
        const string Objectives = "xi.nyzul.objective.", GearObjectives = "xi.nyzul.gearObjective.";
        const string FloorLayout = "xi.nyzul.FloorLayout";

        // npc:timer(9000, function(m) ... end): the free floor's objective, completed by the entrance rune; the run
        // captured at the arming (m:getInstance() in the Lua: the rune's run, the same one)
        static readonly InstanceCallback FreeFloorDone = new InstanceCallback("freeFloorDone", (q, a) =>
        {
            var currentInstance = a.CapturedInstance(0);
            currentInstance.SetProgress(15);
        });

        static readonly IReadOnlyList<InstanceCallback> AllCallbacks =
            new List<InstanceCallback> { FreeFloorDone }.AsReadOnly();

        public override IReadOnlyList<InstanceCallback> Callbacks => AllCallbacks;

        // xi.nyzul.objective.<name>, xi.nyzul.gearObjective.<name>; nil raises
        static int Global(IInstanceContext q, string path) =>
            (int)(q.Engine.GlobalNumber(path) ?? throw new System.InvalidOperationException($"{path} is nil"));

        // ID.npc.<key> (zones[xi.zone.NYZUL_ISLE]); nil raises
        static int NpcId(IInstanceContext q, string key) =>
            q.Engine.ZoneValue(Zone.NyzulIsle, "npc", key) ??
            throw new System.InvalidOperationException($"ID.npc.{key} is nil");

        static void PickSetPoint(IInstanceContext q, IInstanceRun instance)
        {
            var chars = instance.Chars();
            double currentFloor = instance.LocalVar("Nyzul_Current_Floor");

            // Random the floor layout
            instance.SetLocalVar("Nyzul_Isle_FloorLayout",
                q.Engine.RandomInt(1, q.Engine.GlobalLength(FloorLayout) - 1));
            instance.SetLocalVar("gearObjective", 0);

            // Condition for floors
            // hard set objective and floor to boss stage for every 20th floor
            if (currentFloor % 20 == 0)
            {
                instance.SetStage(Global(q, Objectives + "ELIMINATE_ENEMY_LEADER"));
                instance.SetLocalVar("Nyzul_Isle_FloorLayout", 0);
            }
            // 3.33% for a free floor
            else if (q.Engine.RandomInt(1, 30) == 1 && instance.LocalVar("freeFloor") == 0)
            {
                instance.SetStage(Global(q, Objectives + "FREE_FLOOR"));
                instance.SetLocalVar("freeFloor", 1);

                // Completes objective for free floor
                q.Engine.NpcById(NpcId(q, "RUNE_OF_TRANSFER_ENTRANCE"), instance).Timer(9000, FreeFloorDone, instance);
            }
            else
            {
                // Build the valid objectives list
                var objective = new List<int>();

                int first = Global(q, Objectives + "ELIMINATE_ENEMY_LEADER");
                int last = Global(q, Objectives + "ELIMINATE_ALL_ENEMIES");
                for (int i = first; i <= last; i++)
                {
                    objective.Add(i);
                }

                // Only remove objectives if not the staging room or free floor
                if (instance.Stage != 0 && instance.Stage != 6)
                {
                    // table.remove(objective, stage): the entry at that place (1-based); none past the end
                    int at = instance.Stage;
                    if (at >= 1 && at <= objective.Count)
                    {
                        objective.RemoveAt(at - 1);
                    }
                }

                // Randomly pick the objective from the generated list
                instance.SetStage(q.Engine.RandomEntry(objective));

                if (q.Engine.RandomInt(1, 30) <= 5)
                {
                    instance.SetLocalVar("gearObjective", q.Engine.RandomInt(
                        Global(q, GearObjectives + "AVOID_AGRO"), Global(q, GearObjectives + "DO_NOT_DESTROY")));
                }
            }

            // Setup points to travel to
            var layoutPoint = q.Engine.GlobalEntry(FloorLayout, (int)instance.LocalVar("Nyzul_Isle_FloorLayout"));
            double posX = layoutPoint[0], posY = layoutPoint[1], posZ = layoutPoint[2];

            // Set Rune of Transfer to Point
            int offset = NpcId(q, "RUNE_OF_TRANSFER_OFFSET");
            for (int npcID = offset; npcID <= offset + 1; npcID++)
            {
                var runeOfTransfer = q.Engine.NpcById(npcID, instance);

                if (runeOfTransfer != null && runeOfTransfer.Status == StatusDisappear)
                {
                    runeOfTransfer.SetAnimationSub(0);
                    runeOfTransfer.SetPos(posX, posY, posZ);
                    runeOfTransfer.SetStatus(StatusNormal);

                    break;
                }
            }

            // Set players to Point and messaging
            foreach (var players in chars)
            {
                players.SetPos(posX, posY, posZ);
                q.Engine.MessageName(players, q.Text.Id(Text.NyzulIsle.WELCOME_TO_FLOOR), players, (int)currentFloor,
                    (int)currentFloor);

                if (instance.Stage != Global(q, Objectives + "FREE_FLOOR"))
                {
                    q.Engine.MessageName(players, q.Text.Id(Text.NyzulIsle.OBJECTIVE_TEXT_OFFSET) + instance.Stage,
                        players);
                    double gearObjective = instance.LocalVar("gearObjective");

                    if (gearObjective > 0)
                    {
                        players.MessageSpecial(q.Text.Id(Text.NyzulIsle.ELIMINATE_ALL_ENEMIES) + (int)gearObjective);
                    }
                }
            }

            // Set Rune of Transfer Menu
            instance.SetLocalVar("menuChoice", q.Engine.RandomInt(1, 20));
        }

        // Requirements for the first player registering the instance
        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.HasKeyItem(KeyItem.NyzulIsleAssaultOrders);

        // Requirements for further players entering an already-registered instance
        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.HasKeyItem(KeyItem.NyzulIsleAssaultOrders);

        // Called on the instance once it is created and ready
        public override void OnInstanceCreated(IInstanceContext q)
        {
        }

        // Once the instance is ready inform the requester that it's ready
        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

            // Kill the Nyzul Isle update spam
            foreach (var v in q.Player.Party())
            {
                if (v.ZoneId == q.Instance.EntranceZoneId)
                {
                    v.UpdateEvent(405, 3, 3, 3, 3, 3, 3, 3);
                }
            }
        }

        // When the player zones into the instance
        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            q.Engine.MessageName(q.Player, q.Text.Id(Text.NyzulIsle.COMMENCE), q.Player, 51);
            q.Engine.MessageName(q.Player, q.Text.Id(Text.NyzulIsle.TIME_TO_COMPLETE), q.Player,
                instance.TimeLimit / 60);

            q.Engine.AddTempItem(q.Player, Item.UnderseaRuinsFireflies);
            q.Player.SetCharVar("assaultEntered", 1);
            q.Player.DelKeyItem(KeyItem.NyzulIsleAssaultOrders);
            q.Player.MessageSpecial(q.Text.Id(Text.NyzulIsle.KEYITEM_LOST), KeyItem.NyzulIsleAssaultOrders);
        }

        // Instance 'tick'
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.NyzulIsle);

        // On fail
        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var players in chars)
            {
                players.MessageSpecial(q.Text.Id(Text.NyzulIsle.MISSION_FAILED), 10, 10);
                players.StartCutscene(1);
            }
        }

        // When something in the instance calls: instance:setProgress(...)
        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress > 0)
            {
                if (q.Engine.CallTruth("xi.nyzul.handleProgress", q.Instance, progress))
                {
                    q.Engine.Call("xi.nyzul.activateRuneOfTransfer", q.Instance);
                }
            }
        }

        // On win
        public override void OnInstanceComplete(IInstanceContext q)
        {
        }

        // Standard event hooks, these will take priority over everything apart from m_event.Script
        // Omitting this will fallthrough to the same calls in the Zone.lua
        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
            if (csid == 95)
            {
                var instance = q.Engine.InstanceOf(q.Player);

                if (instance.LocalVar("runeHandler") == q.Player.Id)
                {
                    PickSetPoint(q, instance);
                }
            }
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            var chars = instance.Chars();

            if (csid == 1)
            {
                foreach (var players in chars)
                {
                    players.SetPos(0, 0, 0, 0, Zone.AlzadaalUnderseaRuins);
                }
            }
            else if (csid == 95)
            {
                if (instance.LocalVar("runeHandler") == q.Player.Id)
                {
                    q.Engine.Call("xi.nyzul.prepareMobs", instance);
                    q.Engine.Call("xi.nyzul.removePathos", instance);
                    q.Engine.Call("xi.nyzul.addFloorPathos", instance);
                    instance.SetLocalVar("runeHandler", 0);
                }
            }
        }
    }
}
