// Ambuscade, the instance (Maquette Abdhaljs-Legion B, instance 30000, !instance 30000), a line-for-line port of
// scripts/zones/Maquette_Abdhaljs-Legion_B/instances/ambuscade.lua (quest rework C5 I2). Mhaura's Ambuscade Tome
// (scripts/globals/ambuscade.lua, Lua: ruling D5) asks for the run on 374's finish with option 5 (createInstance: the
// script has no registryRequirements or entryRequirements). onInstanceCreated spawns every ID.mob entry
// (zones[xi.zone.MAQUETTE_ABDHALJS_LEGION_B], in the order pairs gives); onInstanceCreatedCallback sets the requester
// on the run and into the instanced zone (setPos 0, 0, 0, 0); afterInstanceRegister starts the countdown of the run's
// time limit. onInstanceTimeUpdate (xi.instance.updateInstanceTime left out, a comment in the Lua) completes the run
// once no mob of it is alive. onInstanceFailure and onInstanceComplete are xi.ambuscade's; onInstanceProgressUpdate and
// onEventUpdate are empty functions (fields the engine calls); onEventFinish sends the char to Mhaura at 10001. Kept as
// the Lua has it: the run completes again at every second it has no mob alive (each a new onInstanceComplete:
// xi.ambuscade's 10001 refused while one is open).
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.MaquetteAbdhaljsLegionB
{
    public sealed class Ambuscade : InstanceScript
    {
        public Ambuscade() : base(30000, "Maquette_Abdhaljs-Legion_B", "ambuscade") { }

        // onEventFinish's setPos: by the Ambuscade Tome in Mhaura
        public const double ExitX = -34.2, ExitY = -16, ExitZ = 58;
        public const int ExitRot = 32;

        // Called on the instance, once it is created and ready
        public override void OnInstanceCreated(IInstanceContext q)
        {
            foreach (var mobId in q.Engine.ZonePairs(Zone.MaquetteAbdhaljsLegionB, "mob"))
            {
                q.Engine.SpawnMob(mobId, q.Instance);
            }
        }

        // Once the instance is ready, inform the requester that it's ready
        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            if (q.Instance != null)
            {
                q.Engine.SetInstance(q.Player, q.Instance);
                q.Player.SetPos(0, 0, 0, 0, q.Instance.ZoneId);
            }
        }

        // When the player zones into the instance
        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Engine.Countdown(q.Player, instance.TimeLimit);
        }

        // Instance 'tick'
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed)
        {
            //xi.instance.updateInstanceTime(instance, elapsed, ID.text)

            // Check for mob death (could do also do this in the mob script)
            bool mobsStillAlive = false;
            var mobs = q.Instance.Mobs();
            foreach (var mob in mobs)
            {
                if (mob.IsAlive)
                {
                    mobsStillAlive = true;
                }
            }

            if (!mobsStillAlive)
            {
                q.Instance.Complete();
            }
        }

        // On fail
        public override void OnInstanceFailure(IInstanceContext q) =>
            q.Engine.Call("xi.ambuscade.onInstanceFailure", q.Instance);

        // When something in the instance calls: instance:setProgress(...)
        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
        }

        // On win
        public override void OnInstanceComplete(IInstanceContext q) =>
            q.Engine.Call("xi.ambuscade.onInstanceComplete", q.Instance);

        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            if (csid == 10001)
            {
                q.Player.SetPos(ExitX, ExitY, ExitZ, ExitRot, Zone.Mhaura);
            }
        }
    }
}
