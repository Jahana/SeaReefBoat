// Arrapago Remnants, the instance (Salvage; Arrapago Remnants, instance 7400, !instance 7400), a line-for-line port of
// scripts/zones/Arrapago_Remnants/instances/arrapago_remnants.lua (quest rework C5 I2). Only the GM !instance command
// makes this run: Alzadaal Undersea Ruins' Gilded Gateway (_20u.lua) answers NOTHING_HAPPENS and no lookup entry or
// other script leads into it (ruling D2: ported, every hook waived, the fake checks pin each body). The script has no
// registryRequirements or entryRequirements (nil fields: here not overridden). afterInstanceRegister: TIME_TO_COMPLETE
// and SALVAGE_START, the five pathos (Encumbrance, Obliviscence with no power, Omerta, Impairment, Debilitation, 6000 s
// each), every slot 0 to 15 unequipped. onInstanceCreated sets each NPC of ID.npc[1][1] NORMAL (when the run has it),
// stage 1, progress 0; onInstanceCreatedCallback sets the requester on the run and into the instanced zone.
// onInstanceTimeUpdate is xi.instance.updateInstanceTime with the zone's texts; onInstanceFailure: MISSION_FAILED (10,
// 10) and 1 for each char; onInstanceComplete and onEventUpdate are empty functions. onTriggerAreaEnter: areas up to 11
// play 199 + area. onInstanceProgressUpdate, per stage and progress: the first floor's rampart (1/10), the slot (2/2)
// or socket (2/3) NORMAL, the astrologer (3/1), the door's start time (6/1); on 7/0 the treasure hunters and qiqirn
// mines when the door was reached within 420 s. onEventFinish: on option 1 per csid (200 to 210) the next floor's mobs
// spawned, the progress set and the floor behind despawned. Kept as the Lua has it: `csid == 205 or csid == 206 and
// option == 1` is `csid == 205 or (csid == 206 and option == 1)` (205 needs no option), the same for 207 and 208; in
// the 205/206 branch the rampart2 spawn sits inside the mobs loop (spawned once a mob); the door's two times are read
// back from its local vars (unsigned) and subtracted as numbers.
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.ArrapagoRemnants
{
    public sealed class ArrapagoRemnants : InstanceScript
    {
        public ArrapagoRemnants() : base(7400, "Arrapago_Remnants", "arrapago_remnants") { }

        // xi.effect.ENCUMBRANCE_I .. DEBILITATION (scripts/enum/effect.codegen.lua:259-263)
        public const int EncumbranceI = 259, Obliviscence = 260, Impairment = 261, Omerta = 262, Debilitation = 263;
        // the pathos' duration, seconds
        public const int PathosDuration = 6000;
        // xi.status.NORMAL (scripts/enum/status.codegen.lua:7)
        public const int StatusNormal = 0;
        const int Z = Zone.ArrapagoRemnants;

        // ID.mob<path>, ID.npc<path> (zones[xi.zone.ARRAPAGO_REMNANTS]); nil raises, as the Lua's use of it does
        static int Mob(IInstanceContext q, params object[] path) =>
            q.Engine.ZoneValue(Z, Prepend("mob", path)) ??
            throw new System.InvalidOperationException($"ID.mob{Describe(path)} is nil");

        static int Npc(IInstanceContext q, params object[] path) =>
            q.Engine.ZoneValue(Z, Prepend("npc", path)) ??
            throw new System.InvalidOperationException($"ID.npc{Describe(path)} is nil");

        static object[] Prepend(string first, object[] path)
        {
            var all = new object[path.Length + 1];
            all[0] = first;
            path.CopyTo(all, 1);
            return all;
        }

        static string Describe(object[] path)
        {
            string s = "";
            foreach (var p in path) s += p is string n ? "." + n : $"[{p}]";
            return s;
        }

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.ArrapagoRemnants.TIME_TO_COMPLETE), instance.TimeLimit / 60);
            q.Player.MessageSpecial(q.Text.Id(Text.ArrapagoRemnants.SALVAGE_START), 1);
            q.Player.AddStatusEffectForDuration(EncumbranceI, 0xFFFF, PathosDuration);
            q.Player.AddStatusEffectForDuration(Obliviscence, PathosDuration);
            q.Player.AddStatusEffectForDuration(Omerta, 0x3F, PathosDuration);
            q.Player.AddStatusEffectForDuration(Impairment, 3, PathosDuration);
            q.Player.AddStatusEffectForDuration(Debilitation, 0x1FF, PathosDuration);
            for (int i = 0; i <= 15; i++)
            {
                q.Engine.UnequipItem(q.Player, i);
            }
        }

        public override void OnInstanceCreated(IInstanceContext q)
        {
            foreach (var v in q.Engine.ZonePairs(Z, "npc", 1, 1))
            {
                var npc = q.Engine.NpcById(v, q.Instance);

                if (npc != null)
                {
                    npc.SetStatus(StatusNormal);
                }
            }

            q.Instance.SetStage(1);
            q.Instance.SetProgress(0);
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            if (q.Instance != null)
            {
                q.Engine.SetInstance(q.Player, q.Instance);
                q.Player.SetPos(0, 0, 0, 0, q.Instance.ZoneId);
            }
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Z);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.ArrapagoRemnants.MISSION_FAILED), 10, 10);
                v.StartEvent(1);
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
        }

        public override void OnTriggerAreaEnter(IInstanceContext q)
        {
            if (q.TriggerArea.Id <= 11)
            {
                q.Player.StartEvent(199 + q.TriggerArea.Id);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            var instance = q.Instance;

            if (instance.Stage == 1 && progress == 10)
            {
                q.Engine.SpawnMob(Mob(q, 1, 2, "rampart"), instance);
            }
            else if (instance.Stage == 2 && progress == 2) // attempt to spawn slot
            {
                q.Engine.NpcById(Npc(q, 2, 2, "SLOT"), instance).SetStatus(StatusNormal);
            }
            else if (instance.Stage == 2 && progress == 3) // attempt to spawn socket
            {
                q.Engine.NpcById(Npc(q, 2, 2, "SOCKET"), instance).SetStatus(StatusNormal);
            }
            else if (instance.Stage == 3 && progress == 1)
            {
                q.Engine.SpawnMob(Mob(q, 2, 0, "astrologer"), instance);
            }
            else if (instance.Stage == 6 && progress == 1)
            {
                q.Engine.NpcById(Npc(q, 6, "DOOR"), instance).SetLocalVar("start", q.Engine.GetSystemTime());
            }
            else if (instance.Stage == 7 && progress == 0)
            {
                var door = q.Engine.NpcById(Npc(q, 6, "DOOR"), instance);
                if (door != null)
                {
                    door.SetLocalVar("current", q.Engine.GetSystemTime());
                    if ((double)door.LocalVar("current") - door.LocalVar("start") <= 420)
                    {
                        q.Engine.SpawnMob(Mob(q, 6, "treasure_hunter1"), instance);
                        q.Engine.SpawnMob(Mob(q, 6, "treasure_hunter2"), instance);
                        q.Engine.SpawnMob(Mob(q, 6, "qiqirn_mine_1"), instance);
                        q.Engine.SpawnMob(Mob(q, 6, "qiqirn_mine_2"), instance);
                    }
                }
            }
        }

        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            if (csid >= 200 && csid <= 203 && option == 1)
            {
                for (int id = Mob(q, 2, csid - 199, "mobs_start"), last = Mob(q, 2, csid - 199, "mobs_end");
                     id <= last; id++)
                {
                    q.Engine.SpawnMob(id, instance);
                }

                instance.SetProgress(csid - 199);
                for (int id = Mob(q, 1, 2, "rampart"), last = Mob(q, 1, 2, "mobs_end"); id <= last; id++)
                {
                    q.Engine.DespawnMob(id, instance);
                }
            }
            else if (csid == 204 && option == 1)
            {
                for (int i = 1; i <= 2; i++)
                {
                    for (int id = Mob(q, 3, i, "mobs_start"), last = Mob(q, 3, i, "mobs_end"); id <= last; id++)
                    {
                        q.Engine.SpawnMob(id, instance);
                    }
                }

                instance.SetProgress(csid - 203);
                for (int id = Mob(q, 2, 4, "mobs_start"), last = Mob(q, 2, 0, "astrologer"); id <= last; id++)
                {
                    q.Engine.DespawnMob(id, instance);
                }

                q.Engine.DespawnMob(Mob(q, 2, 2, "princess"), instance);
                q.Engine.DespawnMob(Mob(q, 2, 3, "wahzil"), instance);
            }
            else if (csid == 205 || csid == 206 && option == 1)
            {
                for (int id = Mob(q, 4, csid - 204, "mobs_start"), last = Mob(q, 4, csid - 204, "mobs_end");
                     id <= last; id++)
                {
                    q.Engine.SpawnMob(id, instance);
                    q.Engine.SpawnMob(Mob(q, 4, csid - 204, "rampart2"), instance);
                }

                instance.SetProgress(csid - 204);
                for (int id = Mob(q, 3, 1, "mobs_start"), last = Mob(q, 3, "qiqirn_mine_2"); id <= last; id++)
                {
                    q.Engine.DespawnMob(id, instance);
                }
            }
            else if (csid == 207 || csid == 208 && option == 1)
            {
                for (int i = 1; i <= 3; i++)
                {
                    for (int id = Mob(q, 5, csid - 206, i, "mobs_start"), last = Mob(q, 5, csid - 206, i, "mobs_end");
                         id <= last; id++)
                    {
                        q.Engine.SpawnMob(id, instance);
                    }
                }

                q.Engine.SpawnMob(Mob(q, 5, csid - 206, "rampart1"), instance);
                q.Engine.SpawnMob(Mob(q, 5, csid - 206, "rampart2"), instance);
                q.Engine.SpawnMob(Mob(q, 5, csid - 206, "rampart3"), instance);
                instance.SetProgress(csid - 206);
                for (int id = Mob(q, 4, 1, "mobs_start"), last = Mob(q, 4, "qiqirn_mine_1"); id <= last; id++)
                {
                    q.Engine.DespawnMob(id, instance);
                }
            }
            else if (csid == 209 && option == 1)
            {
                for (int id = Mob(q, 6, 1, "mobs_start"), last = Mob(q, 6, 1, "mobs_end"); id <= last; id++)
                {
                    q.Engine.SpawnMob(id, instance);
                }

                q.Engine.SpawnMob(Mob(q, 6, "rampart1"), instance);
                q.Engine.SpawnMob(Mob(q, 6, "rampart2"), instance);
                instance.SetProgress(csid - 208);
                for (int id = Mob(q, 5, 1, 1, "mobs_start"), last = Mob(q, 5, 2, "chariot"); id <= last; id++)
                {
                    q.Engine.DespawnMob(id, instance);
                }
            }
            else if (csid == 210 && option == 1)
            {
                q.Engine.SpawnMob(Mob(q, 7, 1, "chariot"), instance);
                instance.SetProgress(csid - 209);
                for (int id = Mob(q, 6, "rampart1"), last = Mob(q, 6, "rampart4"); id <= last; id++)
                {
                    q.Engine.DespawnMob(id, instance);
                }
            }
        }
    }
}
