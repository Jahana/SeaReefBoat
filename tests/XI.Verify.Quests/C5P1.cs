// XI.Verify.Quests -- quest rework C5, branch P1 (the instance platform): the instance kind (its key and LegacyPath,
// the validator, the hooks and their coverage labels, the text accessor) and the two instance scripts ported on it,
// Shades of Vengeance (Periqia) and Behind the Sluices (Rala Waterways [U]), each hook over fakes, both sides of each
// condition. The expected calls were read from the Lua files' text at the Lua commit (c62f773b:
// scripts/zones/Periqia/instances/shades_of_vengeance.lua, scripts/zones/Rala_Waterways_U/instances/
// behind_the_sluices.lua), not from the port. The arms the flows do not reach (Behind the Sluices' custom weapon skill
// states, Arciela's assist, the failure's setPos loop, the second sides of the conditions) are pinned here.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // an instance script of the test with a field of each kind the validator looks at
    sealed class C5MutableInstance : InstanceScript
    {
        public C5MutableInstance() : base(9999, "Test_Zone", "test_run") { }
        private int count_;
        private readonly int fixed_ = 1;
        private const int Limit = 3;
        private static int shared_;
        private static readonly int[] ids_ = { 1, 2 };
        private readonly List<int> seen_ = new List<int>();
        private static readonly Dictionary<int, int> byRun_ = new Dictionary<int, int>();
        private static readonly IReadOnlyList<int> fixedIds_ = new[] { 1 };
        public override void OnInstanceComplete(IInstanceContext q)
        {
            count_ = fixed_ + Limit + shared_++ + ids_[0] + fixedIds_[0];
            seen_.Add(count_);
            byRun_[count_] = 1;
        }
    }

    sealed class C5CleanAssault : InstanceScript
    {
        public C5CleanAssault() : base(9998, "Test_Zone", "test_assault", assault: true) { }
        private static readonly string Tag = "t";
        public override bool RegistryRequirements(IInstanceContext q) => Tag.Length == 1;
        public override void OnTriggerAreaEnter(IInstanceContext q) { }
    }

    // a fake's record with ids, as "<facet>.<member>(...)" lines joined by " | "
    static string C5Calls(IEnumerable<string> calls) => string.Join(" | ", calls);

    // the hook run in a catch: its calls (run's, engine's, the players' and the mobs', in that order) or what it threw
    static string C5Run(Action hook, InstanceRunFake run, InstanceEngineFake engine,
                        IEnumerable<BattlefieldPlayerFake> players = null, IEnumerable<BattlefieldMobFake> mobs = null)
    {
        try
        {
            hook();
        }
        catch (Exception e)
        {
            return "threw " + e.GetType().Name + ": " + e.Message;
        }
        var all = new List<string>();
        if (run != null) all.AddRange(run.Calls);
        all.AddRange(engine.Calls);
        foreach (var p in players ?? Enumerable.Empty<BattlefieldPlayerFake>())
            all.AddRange(p.Calls.Select(c => $"{p.CharId}:{c}"));
        foreach (var m in mobs ?? Enumerable.Empty<BattlefieldMobFake>())
            all.AddRange(m.Calls.Select(c => $"{m.Id}:{c}"));
        return C5Calls(all);
    }

    static void RunC5P1()
    {
        Console.WriteLine("\n== c5 p1: the instance kind, Shades of Vengeance and Behind the Sluices over fakes ==");
        RunC5P1Kind();
        RunC5P1Shades();
        RunC5P1Sluices();
    }

    static void RunC5P1Kind()
    {
        var shades = new QC.Instances.Periqia.ShadesOfVengeance();
        var sluices = new QC.Instances.RalaWaterwaysU.BehindTheSluices();
        var assault = new C5CleanAssault();
        Check("c5 p1: the keys", "instance.periqia.shades_of_vengeance instance.rala_waterways_u.behind_the_sluices",
              $"{shades.Key} {sluices.Key}");
        Check("c5 p1: the kind", "Instance Instance", $"{shades.Kind} {sluices.Kind}");
        Check("c5 p1: a zones instance's LegacyPath",
              "scripts/zones/Periqia/instances/shades_of_vengeance " +
              "scripts/zones/Rala_Waterways_U/instances/behind_the_sluices",
              $"{shades.LegacyPath} {sluices.LegacyPath}");
        Check("c5 p1: an assault's LegacyPath (scripts/assaults, the engine's overwrite path)",
              "scripts/assaults/Test_Zone/test_assault instance.test_zone.test_assault",
              $"{assault.LegacyPath} {assault.Key}");
        Check("c5 p1: ContainerKeys.IsInstance", "True False False",
              $"{ContainerKeys.IsInstance(shades.Key)} {ContainerKeys.IsInstance("battlefield.shades")} " +
              $"{ContainerKeys.IsInstance("mission.toau.shades_of_vengeance")}");
        Check("c5 p1: the validator passes the two ports and a static readonly string", "||",
              $"{string.Join(";", InstanceScriptValidator.Validate(shades))}|" +
              $"{string.Join(";", InstanceScriptValidator.Validate(sluices))}|" +
              $"{string.Join(";", InstanceScriptValidator.Validate(assault))}");
        Check("c5 p1: the validator refuses a mutable field, instance or static, and a readonly array, list or " +
              "dictionary (a readonly int, a const and a readonly IReadOnlyList pass)",
              "mutable field C5MutableInstance.count_: a run's state goes in its local vars ; " +
              "mutable field C5MutableInstance.shared_: a run's state goes in its local vars ; " +
              "readonly field C5MutableInstance.byRun_ of a mutable type (Dictionary`2): a run's state goes in its " +
              "local vars ; " +
              "readonly field C5MutableInstance.ids_ of a mutable type (Int32[]): a run's state goes in its local " +
              "vars ; " +
              "readonly field C5MutableInstance.seen_ of a mutable type (List`1): a run's state goes in its local vars",
              string.Join(" ; ", InstanceScriptValidator.Validate(new C5MutableInstance()).OrderBy(p => p)));
        Check("c5 p1: the labels are the overridden hooks' Lua fields, in Hooks' order",
              "instance:registryRequirements,instance:onTriggerAreaEnter",
              string.Join(",", assault.CoverageLabels()));
        Check("c5 p1: Shades of Vengeance's labels",
              "instance:registryRequirements,instance:entryRequirements,instance:afterInstanceRegister," +
              "instance:onInstanceCreated,instance:onInstanceCreatedCallback,instance:onInstanceTimeUpdate," +
              "instance:onInstanceFailure,instance:onInstanceProgressUpdate,instance:onInstanceComplete",
              string.Join(",", shades.CoverageLabels()));
        Check("c5 p1: Behind the Sluices' labels (the same nine)",
              string.Join(",", shades.CoverageLabels()), string.Join(",", sluices.CoverageLabels()));
        Check("c5 p1: Overrides", "True False", $"{assault.Overrides("OnTriggerAreaEnter")} " +
                                                $"{assault.Overrides("OnTriggerAreaLeave")}");
        var engine = new InstanceEngineFake();
        engine.Texts["56/MISSION_FAILED"] = 7529;
        var q = new InstanceContextFake(shades, engine);
        Check("c5 p1: q.Text reads zones[zone].text", "7529", q.Text.Id(QC.Text.Periqia.MISSION_FAILED).ToString());
        string missing;
        try
        {
            missing = q.Text.Id(QC.Text.Periqia.TIME_TO_COMPLETE).ToString();
        }
        catch (InvalidOperationException e)
        {
            missing = e.Message;
        }
        Check("c5 p1: a text the zone's IDs lack throws", "zone 56 has no text TIME_TO_COMPLETE", missing);
    }

    static (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) C5Shades(
        BattlefieldPlayerFake player = null)
    {
        var engine = new InstanceEngineFake();
        engine.Texts["56/FADES_INTO_NOTHINGNESS"] = 7520;
        engine.Texts["56/TIME_TO_COMPLETE"] = 7525;
        engine.Texts["56/MISSION_FAILED"] = 7529;
        engine.MobIds["56/K23H1_LAMIA"] = 17006754;
        engine.VanadielUniqueDay = 900;
        var run = new InstanceRunFake { Id = 5600, TimeLimit = 1800 };
        var q = new InstanceContextFake(new QC.Instances.Periqia.ShadesOfVengeance(), engine)
        {
            Player = player, Instance = run,
        };
        if (player != null) engine.Instances[player.CharId] = run;
        return (q, run, engine);
    }

    static BattlefieldPlayerFake C5Player(int id, int toau = -1, bool permit = false, int soa = -1, int soaStatus = 0,
                                          bool crank = false)
    {
        var p = new BattlefieldPlayerFake { CharId = id };
        if (toau >= 0) p.CurrentMissions[(int)MissionLog.ToAU] = toau;
        if (soa >= 0) p.CurrentMissions[(int)MissionLog.SoA] = soa;
        p.MissionStatuses[(int)MissionLog.SoA] = soaStatus;
        if (permit) p.KeyItems[QC.KeyItem.PeriqiaAssaultAreaEntryPermit] = true;
        if (crank) p.KeyItems[QC.KeyItem.WaterwayFacilityCrank] = true;
        return p;
    }

    static void RunC5P1Shades()
    {
        const int sov = QC.Mission.Toau.ShadesOfVengeance, permit = QC.KeyItem.PeriqiaAssaultAreaEntryPermit;
        // registryRequirements: the mission current and the permit
        string Reg(int toau, bool hasPermit)
        {
            var (q, _, _) = C5Shades(C5Player(1, toau, hasPermit));
            return q.Script.RegistryRequirements(q).ToString();
        }
        Check("c5 p1: shades registryRequirements: current + permit, current only, permit with a later mission",
              "True False False", $"{Reg(sov, true)} {Reg(sov, false)} {Reg(sov + 1, true)}");
        string Entry(int toau, bool hasPermit)
        {
            var (q, _, _) = C5Shades(C5Player(1, toau, hasPermit));
            return q.Script.EntryRequirements(q).ToString();
        }
        Check("c5 p1: shades entryRequirements: a later mission, the permit, this mission with none, an earlier one",
              "True True False False", $"{Entry(sov + 1, false)} {Entry(sov, true)} {Entry(sov, false)} " +
                                       $"{Entry(sov - 1, false)}");

        {
            var p = C5Player(1, sov, true);
            var (q, run, engine) = C5Shades(p);
            Check("c5 p1: shades afterInstanceRegister with the permit: it fades and goes, the fireflies, the minutes",
                  $"AddTempItem(1,{QC.Item.CageOfDvuccaFireflies}) | 1:Player.MessageSpecial(7520,{permit}) | " +
                  $"1:Player.DelKeyItem({permit}) | 1:Player.MessageSpecial(7525,30)",
                  C5Run(() => q.Script.AfterInstanceRegister(q), run, engine, new[] { p }));
        }
        {
            var p = C5Player(2, sov + 1, false);
            var (q, run, engine) = C5Shades(p);
            run.TimeLimit = 1200;
            Check("c5 p1: shades afterInstanceRegister with no permit: the fireflies and the minutes only",
                  $"AddTempItem(2,{QC.Item.CageOfDvuccaFireflies}) | 2:Player.MessageSpecial(7525,20)",
                  C5Run(() => q.Script.AfterInstanceRegister(q), run, engine, new[] { p }));
        }
        {
            var (q, run, engine) = C5Shades();
            Check("c5 p1: shades onInstanceCreated spawns the ten Lamiae",
                  string.Join(" | ", Enumerable.Range(0, 10).Select(i => $"SpawnMob({17006754 + i},5600)")),
                  C5Run(() => q.Script.OnInstanceCreated(q), run, engine));
            engine.MobIds.Clear();
            engine.Calls.Clear();
            Check("c5 p1: shades onInstanceCreated with no K23H1_LAMIA raises",
                  "threw InvalidOperationException: ID.mob.K23H1_LAMIA is nil",
                  C5Run(() => q.Script.OnInstanceCreated(q), run, engine));
        }
        {
            var p = C5Player(3);
            var (q, run, engine) = C5Shades(p);
            Check("c5 p1: shades onInstanceCreatedCallback is xi.instance's",
                  "xi.instance.onInstanceCreatedCallback(3,5600)",
                  C5Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine));
            engine.Calls.Clear();
            Check("c5 p1: shades onInstanceTimeUpdate is xi.instance.updateInstanceTime with Periqia's texts",
                  "xi.instance.updateInstanceTime(5600,61000,56)",
                  C5Run(() => q.Script.OnInstanceTimeUpdate(q, 61000), run, engine));
        }
        {
            var on = C5Player(1, sov);
            var off = C5Player(2, sov + 1);
            var (q, run, engine) = C5Shades();
            run.CharList.AddRange(new[] { on, off });
            Check("c5 p1: shades onInstanceFailure: the Timer var for one on the mission only, MISSION_FAILED, " +
                  "102 each",
                  "1:Player.SetCharVar(Mission[4][30]Timer,901,0) | 1:Player.MessageSpecial(7529,10,10) | " +
                  "1:Player.StartEvent(102) | 2:Player.MessageSpecial(7529,10,10) | 2:Player.StartEvent(102)",
                  C5Run(() => q.Script.OnInstanceFailure(q), run, engine, new[] { on, off }));
        }
        {
            var (q, run, engine) = C5Shades();
            Check("c5 p1: shades onInstanceProgressUpdate below 10: nothing", "",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 9), run, engine));
            var (q12, run12, engine12) = C5Shades();
            Check("c5 p1: shades onInstanceProgressUpdate at 10 or more: complete (10, then 12 on a new run)",
                  "Instance.Complete()|Instance.Complete()",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 10), run, engine) + "|" +
                  C5Run(() => q12.Script.OnInstanceProgressUpdate(q12, 12), run12, engine12));
            run.Calls.Clear();
            Check("c5 p1: shades onInstanceProgressUpdate once completed: nothing", "",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 13), run, engine));
        }
        {
            var on = C5Player(1, sov);
            var off = C5Player(2, sov + 1);
            var (q, run, engine) = C5Shades();
            run.CharList.AddRange(new[] { on, off });
            Check("c5 p1: shades onInstanceComplete: status 1 for one on the mission only, 102 each",
                  $"1:Player.SetMissionStatus({(int)MissionLog.ToAU},1) | 1:Player.StartEvent(102) | " +
                  "2:Player.StartEvent(102)",
                  C5Run(() => q.Script.OnInstanceComplete(q), run, engine, new[] { on, off }));
        }
    }

    const int C5Arciela = 17838146;

    static (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) C5Sluices(
        BattlefieldPlayerFake player = null)
    {
        var engine = new InstanceEngineFake();
        engine.Texts["259/KEYITEM_LOST"] = 6390;
        engine.MobIds["259/ARCIELA_BTS"] = C5Arciela;
        var run = new InstanceRunFake { Id = 25900 };
        var q = new InstanceContextFake(new QC.Instances.RalaWaterwaysU.BehindTheSluices(), engine)
        {
            Player = player, Instance = run,
        };
        return (q, run, engine);
    }

    static BattlefieldMobFake C5Mob(int offset, uint wsState = 0, bool dead = false)
    {
        var m = new BattlefieldMobFake { Id = C5Arciela + offset, IsSpawned = !dead, HP = dead ? 0 : 100 };
        m.LocalVars["CUSTOM_WS_STATE"] = wsState;
        return m;
    }

    // the number <name> = <n> of a Lua enum file under the csharp folder; the fallback (the value the file had at the
    // port) only in a snapshot with no tree to read, else a missing file or name fails the check run
    static int C5LuaNumber(string rel, string name, int snapshot)
    {
        string root = QuestsLuaRoot();
        if (root != null && File.Exists(Path.Combine(root, "SNAPSHOT"))) return snapshot;
        string path = root == null ? null : Path.Combine(root, rel);
        var m = path != null && File.Exists(path)
            ? Regex.Match(File.ReadAllText(path), @"(?<![A-Za-z0-9_])" + Regex.Escape(name) + @"\s*=\s*(\d+)")
            : Match.Empty;
        if (m.Success) return int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        Bad($"c5 p1: {name} not found in {rel}");
        return -1;
    }

    // behind_the_sluices.lua's onInstanceFailure setPos, from the deleted file's last text (LuaQuestTexts: git's
    // history), as the fake records it: x,y,z,rot,zone written invariantly
    static string C5SluicesFailPos()
    {
        const string file = "scripts/zones/Rala_Waterways_U/instances/behind_the_sluices.lua";
        string root = QuestsLuaRoot();
        if (root != null && File.Exists(Path.Combine(root, "SNAPSHOT"))) return "-529.361,-7,59.988,0,258";
        var texts = root == null ? null : LuaQuestTexts(root, new[] { file }, out _);
        var m = texts != null && texts.TryGetValue(file, out var text)
            ? Regex.Match(text, @"setPos\(([-0-9.]+),\s*([-0-9.]+),\s*([-0-9.]+),\s*([0-9]+),\s*([0-9]+)\)")
            : Match.Empty;
        if (!m.Success)
        {
            Bad($"c5 p1: no setPos in the last text of {file}");
            return "?";
        }
        string N(int g) => double.Parse(m.Groups[g].Value, CultureInfo.InvariantCulture)
            .ToString(CultureInfo.InvariantCulture);
        return $"{N(1)},{N(2)},{N(3)},{m.Groups[4].Value},{m.Groups[5].Value}";
    }

    static void RunC5P1Sluices()
    {
        const int bts = QC.Mission.Soa.BehindTheSluices, crank = QC.KeyItem.WaterwayFacilityCrank;
        // xi.mobMod.HP_STANDBACK and xi.ally.ASSIST_RANDOM read from the Lua enum files, and the failure's setPos from
        // the deleted Lua file's last text (as the legacy gate finds it), not from the port's constants
        int standback = C5LuaNumber("scripts/enum/mob_mod.codegen.lua", "HP_STANDBACK", 56);
        int assistRandom = C5LuaNumber("scripts/globals/allyassist.lua", "ASSIST_RANDOM", 2);
        string failPos = C5SluicesFailPos();
        string Reg(bool hasCrank, int status)
        {
            var (q, _, _) = C5Sluices(C5Player(1, soa: bts, soaStatus: status, crank: hasCrank));
            return q.Script.RegistryRequirements(q).ToString();
        }
        Check("c5 p1: sluices registryRequirements: crank + status 2, crank + status 1, status 2 alone",
              "True False False", $"{Reg(true, 2)} {Reg(true, 1)} {Reg(false, 2)}");
        string Entry(bool hasCrank)
        {
            var (q, _, _) = C5Sluices(C5Player(1, crank: hasCrank));
            return q.Script.EntryRequirements(q).ToString();
        }
        Check("c5 p1: sluices entryRequirements: the crank, none", "True False", $"{Entry(true)} {Entry(false)}");
        {
            var p = C5Player(1, soa: bts, soaStatus: 2, crank: true);
            var (q, run, engine) = C5Sluices(p);
            Check("c5 p1: sluices afterInstanceRegister: KEYITEM_LOST and the crank taken",
                  $"1:Player.MessageSpecial(6390,{crank}) | 1:Player.DelKeyItem({crank})",
                  C5Run(() => q.Script.AfterInstanceRegister(q), run, engine, new[] { p }));
            Check("c5 p1: sluices onInstanceCreated spawns Arciela and the five after her",
                  string.Join(" | ", Enumerable.Range(0, 6).Select(i => $"SpawnMob({C5Arciela + i},25900)")),
                  C5Run(() => q.Script.OnInstanceCreated(q), null, engine));
            engine.Calls.Clear();
            Check("c5 p1: sluices onInstanceCreatedCallback is xi.instance's",
                  "xi.instance.onInstanceCreatedCallback(1,25900)",
                  C5Run(() => q.Script.OnInstanceCreatedCallback(q), null, engine));
            engine.Calls.Clear();
            p.Calls.Clear();
            Check("c5 p1: sluices onInstanceProgressUpdate does nothing", "",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 10), run, engine, new[] { p }));
        }

        string Tick(IList<BattlefieldMobFake> mobs, IList<BattlefieldPlayerFake> chars = null, double fight = 0,
                    int pick = 0)
        {
            var (q, run, engine) = C5Sluices();
            run.MobList.AddRange(mobs);
            if (chars != null) run.CharList.AddRange(chars);
            if (fight != 0) run.LocalVars["FIGHT_STARTED"] = fight;
            engine.Pick = pick;
            return C5Run(() => q.Script.OnInstanceTimeUpdate(q, 1000), run, engine, chars, mobs);
        }

        // the dead count: complete at the fourth dead enemy met, and again at each later mob of the loop
        Check("c5 p1: sluices time update: three dead enemies, no complete", "",
              Tick(new[] { C5Mob(1, dead: true), C5Mob(2, dead: true), C5Mob(3, dead: true), C5Mob(4) }));
        Check("c5 p1: sluices time update: four dead, complete at the fourth and again at the mob after it",
              "Instance.Complete() | Instance.Complete()",
              Tick(new[] { C5Mob(1, dead: true), C5Mob(2, dead: true), C5Mob(3, dead: true), C5Mob(4, dead: true),
                           C5Mob(5) }));
        Check("c5 p1: sluices time update: five dead, complete at the fourth only (the fifth counts 5)",
              "Instance.Complete()",
              Tick(new[] { C5Mob(1, dead: true), C5Mob(2, dead: true), C5Mob(3, dead: true), C5Mob(4, dead: true),
                           C5Mob(5, dead: true) }));
        Check("c5 p1: sluices time update: Arciela (not above her id) is not counted", "",
              Tick(new[] { C5Mob(0, dead: true), C5Mob(1, dead: true), C5Mob(2, dead: true), C5Mob(3, dead: true) }));

        // state 0: a target and 1000 TP move to state 1; Mistdagger (offset 2) stands back no more
        {
            var dagger = C5Mob(2);
            dagger.Target = C5Mob(90);
            dagger.TP = 1000;
            var keeper = C5Mob(1);
            keeper.Target = C5Mob(91);
            keeper.TP = 1500;
            Check("c5 p1: sluices state 0 with a target and 1000 TP: state 1 (Mistdagger's standback 0)",
                  $"{C5Arciela + 1}:Mob.SetLocalVar(CUSTOM_WS_STATE,1) | " +
                  $"{C5Arciela + 2}:Mob.SetMobMod({standback},0) | {C5Arciela + 2}:Mob.SetLocalVar(CUSTOM_WS_STATE,1)",
                  Tick(new[] { keeper, dagger }));
        }
        {
            var low = C5Mob(1);
            low.Target = C5Mob(90);
            low.TP = 999;
            var none = C5Mob(3);
            none.TP = 3000;
            Check("c5 p1: sluices state 0 under 1000 TP, or with no target: nothing", "", Tick(new[] { low, none }));
        }
        // state 1: a random char given 1800 enmity, state 2; none with no char
        {
            var a = C5Player(7);
            var b = C5Player(8);
            Check("c5 p1: sluices state 1: the random char's enmity, the target updated, state 2",
                  $"utils.randomEntry(2) | {C5Arciela + 4}:Mob.AddEnmity(8,0,1800) | " +
                  $"{C5Arciela + 4}:Mob.UpdateTarget() | " +
                  $"{C5Arciela + 4}:Mob.SetLocalVar(CUSTOM_WS_STATE,2)",
                  Tick(new[] { C5Mob(4, wsState: 1) }, new[] { a, b }, pick: 1));
            Check("c5 p1: sluices state 1 with no char: nothing but the pick", "utils.randomEntry(0)",
                  Tick(new[] { C5Mob(4, wsState: 1) }, new BattlefieldPlayerFake[0]));
        }
        // state 2: within 3 yalms the ability, state 0, Mistdagger's standback back to 100
        {
            var target = C5Mob(90);
            var dagger = C5Mob(2, wsState: 2);
            dagger.Target = target;
            dagger.Distances[target.Id] = 2.5;
            var far = C5Mob(3, wsState: 2);
            far.Target = target;
            far.Distances[target.Id] = 3;
            Check("c5 p1: sluices state 2 within 3 yalms: the ability, state 0, Mistdagger's standback 100 (3: none)",
                  $"{C5Arciela + 2}:Mob.UseMobAbility() | {C5Arciela + 2}:Mob.SetLocalVar(CUSTOM_WS_STATE,0) | " +
                  $"{C5Arciela + 2}:Mob.SetMobMod({standback},100)",
                  Tick(new[] { dagger, far }));
            var keeper = C5Mob(1, wsState: 2);
            keeper.Target = target;
            keeper.Distances[target.Id] = 1;
            Check("c5 p1: sluices state 2 within range, not Mistdagger: no standback",
                  $"{C5Arciela + 1}:Mob.UseMobAbility() | {C5Arciela + 1}:Mob.SetLocalVar(CUSTOM_WS_STATE,0)",
                  Tick(new[] { keeper }));
            Check("c5 p1: sluices state 2 with no target: checkDistance(nil) is 0 (the binding's invalid input), so " +
                  "the ability, state 0, Mistdagger's standback 100 (kept)",
                  $"{C5Arciela + 2}:Mob.CheckDistance(invalid inputs) | {C5Arciela + 2}:Mob.UseMobAbility() | " +
                  $"{C5Arciela + 2}:Mob.SetLocalVar(CUSTOM_WS_STATE,0) | " +
                  $"{C5Arciela + 2}:Mob.SetMobMod({standback},100)",
                  Tick(new[] { C5Mob(2, wsState: 2) }));
        }
        // Arciela assists at random once the fight started
        Check("c5 p1: sluices Arciela once FIGHT_STARTED: xi.ally.startAssist(ASSIST_RANDOM)",
              $"xi.ally.startAssist({C5Arciela},{assistRandom})", Tick(new[] { C5Mob(0) }, fight: 1));
        Check("c5 p1: sluices Arciela before the fight: nothing", "", Tick(new[] { C5Mob(0) }));
        {
            var (q, run, engine) = C5Sluices();
            engine.MobIds.Clear();
            run.MobList.Add(C5Mob(1));
            Check("c5 p1: sluices time update with no ARCIELA_BTS raises",
                  "threw InvalidOperationException: ID.mob.ARCIELA_BTS is nil",
                  C5Run(() => q.Script.OnInstanceTimeUpdate(q, 1000), run, engine));
        }
        // the failure sends each char to the gate in Rala Waterways
        {
            var a = C5Player(1);
            var b = C5Player(2);
            var (q, run, engine) = C5Sluices();
            run.CharList.AddRange(new[] { a, b });
            Check("c5 p1: sluices onInstanceFailure: each char to the gate in Rala Waterways",
                  $"1:Player.SetPos({failPos}) | 2:Player.SetPos({failPos})",
                  C5Run(() => q.Script.OnInstanceFailure(q), run, engine, new[] { a, b }));
        }
        // the completion: 1000 for each, status 3 for one on this mission at status 2
        {
            var on = C5Player(1, soa: bts, soaStatus: 2);
            var early = C5Player(2, soa: bts, soaStatus: 1);
            var other = C5Player(3, soa: bts + 1, soaStatus: 2);
            var (q, run, engine) = C5Sluices();
            run.CharList.AddRange(new[] { on, early, other });
            Check("c5 p1: sluices onInstanceComplete: 1000 each, status 3 only on this mission at status 2",
                  $"1:Player.StartEvent(1000) | 1:Player.SetMissionStatus({(int)MissionLog.SoA},3) | " +
                  "2:Player.StartEvent(1000) | 3:Player.StartEvent(1000)",
                  C5Run(() => q.Script.OnInstanceComplete(q), run, engine, new[] { on, early, other }));
        }
    }
}
