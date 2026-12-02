// XI.Verify.Quests -- quest rework C5 CO7 (campaign-ops-instanced): the campaign instanced ops (Everbloom Hollow). New
// C# behaviour over CO5's merged engine and CO6's op table, so there is no Lua text to diff; every CO7 table rule is
// checked over the pure helpers directly: the op <-> instance decode (Brave Dawn I = op 61 / instance 8603, Pit Spider
// I = op 11 / instance 8604; both [A] from C5-capture-co7), the OfferableInstanced filter (ops-NPC giver + Instanced
// kind + a bound instance id + a live nation), that the supply filter (Offerable) excludes them so the Quartermaster
// ignores them, and the accept -> run -> report lifecycle (the one credit spent, no refund; the clear recorded at the
// report). The NPC dispatch itself -- the Allied Ensign's offer/enter gating and the in-instance run -- is driven by
// the golden flows (instance.everbloom_hollow.brave_dawn_i / .pit_spider_i and their #edges flow).
using System;
using System.Linq;
using System.Collections.Generic;
using XI.QuestContent.Campaign;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC5CO7()
    {
        Console.WriteLine("\n== c5 co7: the campaign instanced ops (op/instance decode, OfferableInstanced, accept/run/report) ==");
        CO7Decode();
        CO7OfferableInstanced();
        CO7Lifecycle();
        CO7Ensign();
        CO7InstanceHooks();
    }

    static void CO7Decode()
    {
        // the two must-do San d'Oria instanced ops carry the capture's op ids and bind to the Everbloom Hollow runs
        var brave = CampaignOpTable.ByKey("brave_dawn_1_s");
        var pit = CampaignOpTable.ByKey("pit_spider_1_s");

        Check("c5 co7: Brave Dawn I (S) = op 61 / instance 8603, Pit Spider I (S) = op 11 / instance 8604",
              "61/8603,11/8604",
              $"{brave.Id}/{brave.InstanceId},{pit.Id}/{pit.InstanceId}");

        // both are ops-NPC-given Instanced ops, and Playable (the op id resolves > 0)
        Check("c5 co7: both are OpsNpc-given, Instanced, and Playable",
              "OpsNpc/Instanced/True,OpsNpc/Instanced/True",
              $"{brave.Giver}/{brave.Kind}/{brave.Playable},{pit.Giver}/{pit.Kind}/{pit.Playable}");

        // ById resolves the op; a non-instanced op has InstanceId 0 (the field/supply ops bind to no run)
        Check("c5 co7: ById(61) is Brave Dawn I (S); a supply op has InstanceId 0", "brave_dawn_1_s,0",
              $"{CampaignOpTable.ById(61)?.OpKey ?? "null"},{CampaignOpTable.ByKey("stock_and_awe_1_s").InstanceId}");
    }

    static void CO7OfferableInstanced()
    {
        string Inst(string key) => CampaignOpTable.OfferableInstanced(CampaignOpTable.ByKey(key)).ToString();
        string Off(string key) => CampaignOpTable.Offerable(CampaignOpTable.ByKey(key)).ToString();

        // OfferableInstanced: an ops-NPC Instanced op of a live nation that binds to a real run. Brave Dawn I / Pit
        // Spider I (S) qualify; a supply op (Quartermaster giver) and a field op (FieldInteract / FieldKill) do not.
        Check("c5 co7: OfferableInstanced -- Brave Dawn I / Pit Spider I (S) are live", "True,True",
              $"{Inst("brave_dawn_1_s")},{Inst("pit_spider_1_s")}");
        Check("c5 co7: not OfferableInstanced -- a supply op, a field-interact op, a field-kill op",
              "False,False,False",
              $"{Inst("stock_and_awe_1_s")},{Inst("search_and_seizure_1_s")},{Inst("kinslayer_baileys_s")}");

        // the supply filter (Offerable) excludes the instanced ops, so the Quartermaster never offers them -- only the
        // Allied Ensign starts them (the two filters are disjoint)
        Check("c5 co7: Offerable (the Quartermaster filter) is false for the instanced ops", "False,False",
              $"{Off("brave_dawn_1_s")},{Off("pit_spider_1_s")}");

        // OfferableInstancedFor(nation) lists exactly the live instanced ops of that nation
        Check("c5 co7: OfferableInstancedFor(San d'Oria) = Brave Dawn I + Pit Spider I (S)",
              "brave_dawn_1_s,pit_spider_1_s",
              string.Join(",", CampaignOpTable.OfferableInstancedFor(CampaignNation.SanDoria)
                  .Select(r => r.OpKey).OrderBy(k => k == "brave_dawn_1_s" ? 0 : 1)));
        Check("c5 co7: OfferableInstancedFor(Bastok) is empty (the Bastok carry)", "",
              string.Join(",", CampaignOpTable.OfferableInstancedFor(CampaignNation.Bastok).Select(r => r.OpKey)));
    }

    static void CO7Lifecycle()
    {
        var p = CampaignOpsParams.Defaults;

        // the instanced lifecycle over a fake host (Brave Dawn I (S), op 61, a first clear): accept spends the one
        // credit and sets the current op (same as a supply op -- the ops NPC accepts both); the Allied Ensign then reads
        // this current op to start the run. The run's completion stands in for the hand-in; the report records the clear,
        // pays the notes, sets the completion flag, and clears the slot.
        var brave = CampaignOpTable.ByKey("brave_dawn_1_s");
        var host = new CO5Host { Params = p, Nation = CampaignNation.SanDoria, CharLevel = 75, StoredCredits = 1, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 1000 };

        var accept = CampaignOps.Accept(host, brave);
        Check("c5 co7: accept Brave Dawn I (S) spends the one credit and sets current = 61", "Accepted,61,0",
              $"{accept},{host.CurrentOp},{host.StoredCredits}");

        var report = CampaignOps.Report(host, brave);
        Check("c5 co7: report pays notes 620 / EXP 110, clears current, records the clear",
              "True/110/620,0,1,1",
              $"{report.Reported}/{report.ExpPaid}/{report.NotesPaid},{host.CurrentOp}," +
              $"{(host.OpCompleted(61) ? 1 : 0)},{host.CharClears("brave_dawn_1_s")}");

        // every op costs one credit, no refund (ruling 2026-11-24): a broke char cannot accept, nothing is spent or set
        var broke = new CO5Host { Params = p, Nation = CampaignNation.SanDoria, StoredCredits = 0, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 1000 };
        var noCredit = CampaignOps.Accept(broke, CampaignOpTable.ByKey("pit_spider_1_s"));
        Check("c5 co7: accept with no credit -> NoCredit, current stays 0", "NoCredit,0",
              $"{noCredit},{broke.CurrentOp}");

        // the medal-rank gate is the ops NPC's (CampaignOpsPort): Brave Dawn I is rank 1, Pit Spider I rank 2
        Check("c5 co7: Brave Dawn I is rank 1, Pit Spider I is rank 2", "1,2",
              $"{brave.Rank},{CampaignOpTable.ByKey("pit_spider_1_s").Rank}");
    }

    // ---- the Allied Ensign (CampaignOpsInstancedPort) over a fake call --------------------------------------------
    // The same pattern as CO4: a QuestContextFake, a fake ILuaGlobalCall whose Facet gives the port its ICampaignOpsHost
    // (a CO5Host carrying the char's current op). Every arm of both functions, including the two a golden flow cannot
    // reach: ensign:finish:party_too_big (the harness forms at most Flow.MaxChars = 6, never over the cap), pinned here.

    sealed class CO7Fake : QuestContextFake { }

    sealed class CO7Call : ILuaGlobalCall
    {
        private readonly ICampaignOpsHost host_;
        public CO7Call(CO7Fake q, ICampaignOpsHost host) { Fake = q; host_ = host; }
        public CO7Fake Fake { get; }
        public IQuestContext Q => Fake;
        public double? Number(int position) => null;
        public int ArgCount => 4;
        public List<string> Labels { get; } = new List<string>();
        public void Reached(string label) => Labels.Add(label);
        public T Facet<T>() where T : class =>
            host_ is T t ? t : throw new InvalidOperationException("CO7Call: no " + typeof(T).Name + " facet");
    }

    // a char at the Ensign: the San d'Oria [S] ensign zone, the given allegiance and run step, a host with currentOp
    static CO7Fake CO7EnsignChar(int allegiance, int step, int party = 1)
    {
        var f = new CO7Fake { Zone = (ushort)QC.Zone.SouthernSanDoriaS, Allegiance = allegiance, Party = party };
        f.CharVars[CampaignOpsPort.StepVar] = step;
        return f;
    }

    static ICampaignOpsHost CO7Host(int currentOp)
    {
        var h = new CO5Host { Params = CampaignOpsParams.Defaults, Nation = CampaignNation.SanDoria };
        h.SetCurrentOp(currentOp);
        return h;
    }

    static string CO7EnsignRun(Func<ILuaGlobalCall, object> fn, CO7Fake f, ICampaignOpsHost host,
                               int csid = 0, int option = 0)
    {
        f.Csid = csid;
        f.Option = option;
        var c = new CO7Call(f, host);
        try
        {
            object r = fn(c);
            return string.Join(" ", f.Calls) + (r == null ? "" : $" -> {r}") + " | " + string.Join(",", c.Labels);
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}: {e.Message}";
        }
    }

    static void CO7Ensign()
    {
        int sandoria = (int)CampaignNation.SanDoria;
        int windurst = (int)CampaignNation.Windurst;
        int accepted = CampaignOpsPort.StepAccepted;

        // --- ensignOnTrigger: a char of the wrong allegiance is only talked to; a San d'Oria char with the accepted
        // instanced op is offered the run (cs 200, num0 = the op id); with no such op, only talked to (cs 200) ---
        Check("c5 co7: Ensign trigger -- a Windurst char at the San d'Oria ensign: wrong_nation, idle cs 200",
              "Player.StartEvent(200) | trigger:wrong_nation",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnTrigger, CO7EnsignChar(windurst, accepted), CO7Host(61)));
        Check("c5 co7: Ensign trigger -- San d'Oria, Brave Dawn I (61) accepted: offer cs 200 num0 = 61",
              "Player.StartEvent(200,61) | trigger:offer",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnTrigger, CO7EnsignChar(sandoria, accepted), CO7Host(61)));
        Check("c5 co7: Ensign trigger -- San d'Oria, no accepted op (current 0): idle cs 200",
              "Player.StartEvent(200) | trigger:idle",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnTrigger, CO7EnsignChar(sandoria, accepted), CO7Host(0)));
        Check("c5 co7: Ensign trigger -- San d'Oria, op accepted but step not yet accepted: idle cs 200",
              "Player.StartEvent(200) | trigger:idle",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnTrigger, CO7EnsignChar(sandoria, 0), CO7Host(61)));

        // --- ensignOnEventFinish: hands the run's instance id to the stub (player:createInstance) for an accepted
        // instanced op of a party within the cap; nil (no run made) for every refusal ---
        Check("c5 co7: Ensign finish -- San d'Oria, Brave Dawn I accepted, party of 1: enter -> instance 8603",
              " -> 8603 | finish:enter",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnEventFinish, CO7EnsignChar(sandoria, accepted), CO7Host(61), 200, 0));
        Check("c5 co7: Ensign finish -- Pit Spider I accepted: enter -> instance 8604",
              " -> 8604 | finish:enter",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnEventFinish, CO7EnsignChar(sandoria, accepted), CO7Host(11), 200, 0));
        Check("c5 co7: Ensign finish -- no accepted op (current 0): no_op, nil",
              " | finish:no_op",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnEventFinish, CO7EnsignChar(sandoria, accepted), CO7Host(0), 200, 0));
        // the golden waiver pinned here: a party over MaxPartySize (6) is refused, no run is made
        Check("c5 co7: Ensign finish -- accepted op but a party of 7 (over the cap of 6): party_too_big, nil [waiver pin]",
              " | finish:party_too_big",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnEventFinish, CO7EnsignChar(sandoria, accepted, party: 7), CO7Host(61), 200, 0));
        Check("c5 co7: Ensign finish -- cancel option (1<<30): none, nil",
              " | finish:none",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnEventFinish, CO7EnsignChar(sandoria, accepted), CO7Host(61), 200, unchecked((int)CampaignOpsPort.EventCancelledOption)));
        Check("c5 co7: Ensign finish -- the wrong csid: none, nil",
              " | finish:none",
              CO7EnsignRun(CampaignOpsInstancedPort.EnsignOnEventFinish, CO7EnsignChar(sandoria, accepted), CO7Host(61), 999, 0));
    }

    // ---- the two run scripts' hooks over the C5I2 fake-instance helpers ------------------------------------------
    // Every hook body of Brave Dawn I / Pit Spider I, both sides of each branch, including the golden waiver
    // instance:onInstanceFailure (the win path never calls instance:fail, so no trace reaches it).
    static void CO7InstanceHooks()
    {
        int zone = QC.Zone.EverbloomHollow;
        int map = 1880, result = 10000;          // CampaignInstanceOp.MapKeyItem / ResultCsid
        const string exit = "Player.SetPos(-8,1.2,-34,192,80)"; // the Rasdinice plaza exit (San d'Oria [S], zone 80)
        string toSupplied = $"Player.SetCharVar({CampaignOpsPort.StepVar},{CampaignOpsPort.StepSupplied},0)";
        int accepted = CampaignOpsPort.StepAccepted;

        foreach (var (script, id, a0, a1, a2) in new (InstanceScript, int, int, int, int)[]
                 {
                     (new QC.Instances.EverbloomHollow.BraveDawnI(), 8603, 500, 146932096, 384),
                     (new QC.Instances.EverbloomHollow.PitSpiderI(), 8604, 300, 2550, 67066),
                 })
        {
            string name = $"c5 co7: {script.Key}";
            string result3 = $"StartEvent({result},{a0},{a1},{a2})";

            // onInstanceCreatedCallback: set the char on the run, into zone 86, grant the Map Of Everbloom Hollow
            var p = C5I2Player(1);
            var (q, run, engine) = C5I2Ctx(script, zone, id, p);
            Check($"{name}: onInstanceCreatedCallback places the char in zone {zone}, grants the map (KI {map}), records the holder",
                  $"Instance.SetLocalVar({QC.Instances.EverbloomHollow.CampaignInstanceOp.HolderVar},1) | setInstance(1,instance) | 1:Player.SetPos(0,0,0,0,{zone}) | 1:Player.AddKeyItem({map})",
                  C5I2Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine, p));
            var p0 = C5I2Player(2);
            var (q0, run0, engine0) = C5I2Ctx(script, zone, id, p0);
            q0.Instance = null;
            Check($"{name}: onInstanceCreatedCallback with no run: nothing", "",
                  C5I2Run(() => q0.Script.OnInstanceCreatedCallback(q0), run0, engine0, p0));

            // onInstanceTimeUpdate: completes the run once elapsed reaches ObjectiveSeconds (300); below it, or once
            // completed, nothing
            var (qt, runt, enginet) = C5I2Ctx(script, zone, id);
            Check($"{name}: onInstanceTimeUpdate below the objective (299s): nothing", "",
                  C5I2Run(() => qt.Script.OnInstanceTimeUpdate(qt, 299), runt, enginet));
            var (qt2, runt2, enginet2) = C5I2Ctx(script, zone, id);
            Check($"{name}: onInstanceTimeUpdate at the objective (300s): the run completes", "Instance.Complete()",
                  C5I2Run(() => qt2.Script.OnInstanceTimeUpdate(qt2, 300), runt2, enginet2));
            var (qt3, runt3, enginet3) = C5I2Ctx(script, zone, id);
            runt3.Completed = true;
            Check($"{name}: onInstanceTimeUpdate when already complete: nothing", "",
                  C5I2Run(() => qt3.Script.OnInstanceTimeUpdate(qt3, 300), runt3, enginet3));

            // onInstanceComplete: play every char the cs 10000 result (to self); flip ONLY the holder's step (the
            // requester recorded at creation in HolderVar) from accepted -> supplied. The dangerous case (F1): a party
            // helper who holds a DIFFERENT op is ALSO at step accepted -- it must get the result but NO step flip, or it
            // banks a free "supplied" for an op it never ran ([campaign]opStep is shared across supply/instanced ops).
            var holder = C5I2Player(1);
            holder.CharVars[CampaignOpsPort.StepVar] = accepted;
            var helper = C5I2Player(2);
            helper.CharVars[CampaignOpsPort.StepVar] = accepted;   // a DIFFERENT op, independently accepted
            var (qc, runc, enginec) = C5I2Ctx(script, zone, id);
            runc.LocalVars[QC.Instances.EverbloomHollow.CampaignInstanceOp.HolderVar] = holder.CharId; // the run's requester
            runc.CharList.AddRange(new[] { (IBattlefieldPlayer)holder, helper });
            Check($"{name}: onInstanceComplete plays cs {result} ({a0},{a1},{a2}) to each; flips ONLY the holder (not the helper's other op)",
                  $"1:Player.{result3} | 1:{toSupplied} | 2:Player.{result3}",
                  C5I2Run(() => qc.Script.OnInstanceComplete(qc), runc, enginec, holder, helper));

            // onEventFinish: the result cutscene's finish sends the char out and drops the map; any other csid, nothing
            var pr = C5I2Player(1, keyItem: true, keyItemId: map);
            var (qe, rune, enginee) = C5I2Ctx(script, zone, id, pr);
            Check($"{name}: onEventFinish (cs {result}): out of the instance, the map dropped, a setPos to the exit",
                  $"1:Player.DelKeyItem({map}) | 1:{exit}",
                  C5I2Run(() => qe.Script.OnEventFinish(qe, result, 0), rune, enginee, pr));
            var pr2 = C5I2Player(1, keyItem: true, keyItemId: map);
            var (qe2, rune2, enginee2) = C5I2Ctx(script, zone, id, pr2);
            Check($"{name}: onEventFinish (another csid): nothing", "",
                  C5I2Run(() => qe2.Script.OnEventFinish(qe2, result + 1, 0), rune2, enginee2, pr2));

            // onInstanceFailure (the golden waiver, pinned here): each char sent out, the map dropped, the op left
            // accepted (nothing writes the step)
            var a = C5I2Player(3, keyItem: true, keyItemId: map);
            var b = C5I2Player(4, keyItem: true, keyItemId: map);
            var (qf, runf, enginef) = C5I2Ctx(script, zone, id);
            runf.CharList.AddRange(new[] { (IBattlefieldPlayer)a, b });
            Check($"{name}: onInstanceFailure sends each char to the exit and drops the map [waiver pin]",
                  $"3:Player.DelKeyItem({map}) | 3:{exit} | 4:Player.DelKeyItem({map}) | 4:{exit}",
                  C5I2Run(() => qf.Script.OnInstanceFailure(qf), runf, enginef, a, b));
        }
    }
}
