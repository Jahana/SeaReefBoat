// Shared base for the CO7 campaign instanced-op runs in Everbloom Hollow (quest rework C5 CO7; C5-capture-co7). Each
// concrete op (BraveDawnI = instance_list 8603, PitSpiderI = 8604) is a one-party run the Allied Ensign starts with
// player:createInstance(id) -- the engine's request queue, decision D6, NOT xi.instance.lookup (see
// CampaignOpsInstancedPort). The run:
//   - places the requester at the run's entry (instance_list start_x/y/z of the op's row; the engine's onInstanceZoneIn
//     + first-entry hook, the same two steps Doomvoid and every xi.instance run use), grants the Map Of Everbloom
//     Hollow (KI 1880, C5-capture-co7 L80/L133), and records the requester as the op holder in a run local var. The run
//     is solo today -- only the requester is placed/entered; party entry is a booked needs-facts carry (F2), and the
//     completion flip below is already guarded to the holder so a future party member keeps their own op's state;
//   - completes the objective when the run's elapsed time reaches ObjectiveSeconds -- [A] a stand-in: the real
//     objective is a kill / examine (C5-capture-co7 §5: RUN1 auto-fires the cs 10000 result, RUN2 completes on
//     examining TwilightAureola), but zone 86 has no spawnable campaign-op mob/NPC data on this server (its IDs.lua
//     tables are empty), so the time-gate stands in and only the cs 10000 result is faithful to the capture;
//   - on completion plays each char the cs 10000 result (to self, the capture payload) and flips the op holder's run
//     step to supplied, so the ops NPC report (CampaignOpsPort, Rasdinice) records the clear and pays the Allied Notes;
//   - on the result's finish, or on any failure (time-out / wipe / early exit), sends the party back to San d'Oria [S]
//     by Rasdinice and drops the map. A failed run leaves the op accepted, so the char may retake the Ensign and retry.
using XI.QuestContent.Campaign;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.EverbloomHollow
{
    public abstract class CampaignInstanceOp : InstanceScript
    {
        // the instanced zone every CO7 op shares; must equal zone_settings.name for zone 86 (sql/zone_settings.sql:122)
        public const string ZoneFolderName = "Everbloom_Hollow";

        // Map Of Everbloom Hollow, granted on zone-in and dropped on exit (C5-capture-co7 §6/§7); the capture's
        // "KeyItem obtained/lost 1880" line matches the generated key-item constant (a server id, not a retail leak).
        public const int MapKeyItem = QuestContent.KeyItem.MapOfEverbloomHollow;

        // the run local var that records the requester's char id (the op holder): set at creation, read at completion
        // so only the holder's run step is flipped to supplied. [campaign]opStep is shared across supply and instanced
        // ops, so a future party member who holds a DIFFERENT op must not have their step flipped by this run (F1). A
        // run local var is instance-scoped and not persisted, so it adds nothing to the DB/packet golden trace.
        public const string HolderVar = "opHolder";

        // the result cutscene, addressed to the clearing char themselves (C5-capture-co7 §5: cs 10000 npc = own charId)
        public const int ResultCsid = 10000;

        // the exit: San d'Oria [S] (zone 80), by Rasdinice, so the report is one short walk away. [A] the capture's exit
        // coordinate is not decoded; this is the ops-NPC plaza (Rasdinice sits at -8.03, 1.2, -34.92).
        public const double ExitX = -8.0, ExitY = 1.2, ExitZ = -34.0;
        public const int ExitRot = 192, ExitZone = QuestContent.Zone.SouthernSanDoriaS;

        protected CampaignInstanceOp(int instanceId, string instanceName) : base(instanceId, ZoneFolderName, instanceName) { }

        // the elapsed seconds at which this op's objective completes (the kill/examine stand-in). [A] per op.
        protected abstract int ObjectiveSeconds { get; }

        // the cs 10000 result payload for this op: arg0 is a message/result selector, the two u32 are the op's result
        // payload (C5-capture-co7 §5). [A]/[R] -- the raw capture numbers.
        protected abstract double ResultArg0 { get; }
        protected abstract double ResultArg1 { get; }
        protected abstract double ResultArg2 { get; }

        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            if (q.Instance == null) return;
            q.Engine.SetInstance(q.Player, q.Instance);
            // into the instanced zone; onInstanceZoneIn + the first-entry hook place the char at the run's entry
            q.Player.SetPos(0, 0, 0, 0, q.Instance.ZoneId);
            q.Player.AddKeyItem(MapKeyItem);
            // the requester is the op holder (the Ensign started this run for the op they hold); remember them so only
            // their run step is flipped at completion (F1). q.Player is null at OnInstanceComplete (the engine dispatches
            // it with the run only), so the holder must be recorded here, while the requester is in hand.
            q.Instance.SetLocalVar(HolderVar, q.Player.Id);
        }

        // the objective (the kill/examine stand-in): complete once the run has been going ObjectiveSeconds
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed)
        {
            if (q.Instance != null && !q.Instance.Completed && !q.Instance.Failed && elapsed >= ObjectiveSeconds)
                q.Instance.Complete();
        }

        // the run cleared: play every char the result (cs 10000, to self), then flip ONLY the op holder's step to
        // supplied so the ops NPC report records the clear. The holder is the requester recorded at creation (HolderVar);
        // [campaign]opStep is shared across supply and instanced ops, so flipping every accepted char would hand a party
        // member who holds a DIFFERENT op a free "supplied" for an op they never ran (F1). Today the run is solo, so the
        // holder is the only char present. (The notes and the mission-log bits are CampaignOps.Report's doing.)
        public override void OnInstanceComplete(IInstanceContext q)
        {
            int holder = (int)q.Instance.LocalVar(HolderVar);
            foreach (var v in q.Instance.Chars())
            {
                v.StartEventNumbers(ResultCsid, ResultArg0, ResultArg1, ResultArg2);
                if (v.Id == holder && v.CharVar(CampaignOpsPort.StepVar) == CampaignOpsPort.StepAccepted)
                    v.SetCharVar(CampaignOpsPort.StepVar, CampaignOpsPort.StepSupplied, 0);
            }
        }

        // the result cutscene finished: out of the instance, drop the map
        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            if (csid == ResultCsid) ExitRun(q.Player);
        }

        // a time-out, a wipe, or an early exit: out of the instance, drop the map (the op stays accepted)
        public override void OnInstanceFailure(IInstanceContext q)
        {
            foreach (var v in q.Instance.Chars()) ExitRun(v);
        }

        static void ExitRun(IBattlefieldPlayer v)
        {
            if (v.HasKeyItem(MapKeyItem)) v.DelKeyItem(MapKeyItem);
            v.SetPos(ExitX, ExitY, ExitZ, ExitRot, ExitZone);
        }
    }
}
