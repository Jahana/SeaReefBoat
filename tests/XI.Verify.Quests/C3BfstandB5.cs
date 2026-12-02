// XI.Verify.Quests -- quest rework C3, branch B5 (Standalone): the twelve orb fights of Qu'Bia Arena. The data of
// each against its Lua file's (the expected rows were read from each file's text at the Lua commit by a script,
// gen_checks.py over b5lua.py, with the items resolved through scripts/enum/item.lua, not from the port: the port's
// items go through Ids/Item.g.cs), Battlefield:new's defaults for the fields no file sets, the groups (each callback
// classed over the same fakes as the framework's handleAllMonstersDefeated or the file's own function), the loot, the
// hooks and coverage labels, the worn arm of each and the five shadowed by the same orb's earlier fight; then the
// files' own functions over fakes, every arm and each part of each condition alone, the expected values written from
// the Lua lines they name: An Awful Autopsy's handleDeath and onBattlefieldTick, Factory Rejects' allDeath, Let
// Sleeping Dogs Die's and Undying Promise's onBattlefieldTick. Uses B4's helpers (C3BfstandB4.cs: B4Data,
// B4AllDeathCalls, B4Trade, B4WornPair) and C2's C2BLoot; every check's value is computed inside B5Try, so a helper
// that throws prints a [FAIL] with the exception's type instead of ending the run.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // the value of a check, or the exception it threw
    static string B5Try(Func<string> f)
    {
        try
        {
            return f();
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}";
        }
    }

    // the groups in the Lua file's terms (B4Groups' form): mobs or ids (per area, '+' between ids, '~' before an
    // offset), superlink, superlinkGroup, spawned, and each callback: allDeath handleAllMonstersDefeated when it does
    // what that does over the same fakes, function otherwise (the file's own; its arms are checked on their own);
    // death by its method's name
    static string B5Groups(BattlefieldScript s)
    {
        var d = s.Data;
        if (d.Groups.Count == 0) return "-";
        string hamd = B5Try(() => B4AllDeathCalls(s, (q, m) => q.Framework.HandleAllMonstersDefeated(m)));
        return string.Join(" | ", d.Groups.Select(g =>
        {
            var parts = new List<string>();
            if (g.Mobs != null) parts.Add("mobs=" + string.Join(",", g.Mobs));
            if (g.AreaMobIds != null)
                parts.Add("ids=" + string.Join("/", g.AreaMobIds.Select(a =>
                    string.Join("+", a.Select(m => m.ToString().Replace("+", "~"))))));
            parts.Add($"superlink={(g.Superlink ? "true" : "-")}");
            parts.Add($"superlinkGroup={(g.SuperlinkGroup?.ToString() ?? "-")}");
            parts.Add($"spawned={(g.Spawned == null ? "-" : g.Spawned.Value ? "true" : "false")}");
            if (g.AllDeath != null)
                parts.Add("allDeath=" + (B5Try(() => B4AllDeathCalls(s, g.AllDeath)) == hamd
                    ? "handleAllMonstersDefeated" : "function"));
            if (g.Death != null)
                parts.Add("death=" + char.ToLowerInvariant(g.Death.Method.Name[0]) + g.Death.Method.Name.Substring(1));
            if (g.Setup != null || g.RandomDeath != null || g.Stationary != null || g.MobIds != null || g.IsParty)
                parts.Add("other");
            return string.Join(";", parts);
        }));
    }

    // a fight's context over fakes: area as given, LOCKED, the area's crate at 77 (an npc of targid 7), the zone's
    // ID.mob key at 1000
    static (BattlefieldContextFake Q, BattlefieldViewFake Bf, BattlefieldEngineFake E) B5Ctx(BattlefieldScript s,
        int area, string mobKey)
    {
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, Area = area, Status = 1, ArmouryCrate = 77 };
        var e = new BattlefieldEngineFake { TimeRemaining = true };
        e.Npcs[77] = new BattlefieldNpcFake { Id = 77, TargId = 7 };
        e.ZoneMobIds[$"{QC.Zone.QubiaArena}:{mobKey}"] = 1000;
        return (new BattlefieldContextFake(s) { Battlefield = bf, Engine = e }, bf, e);
    }

    // a mob fake put in the engine: spawned with HP unless told otherwise
    static BattlefieldMobFake B5Mob(BattlefieldEngineFake e, int id, bool spawned = true, int hp = 100)
    {
        var m = new BattlefieldMobFake { Id = id, IsSpawned = spawned, HP = hp, MaxHP = 100 };
        e.MobsById[id] = m;
        return m;
    }

    // what a hook did: each mob's calls, the engine's spawns, despawns, rolls and crate, the battlefield's local vars
    // of the names given and its inserted entities
    static string B5Out(BattlefieldViewFake bf, BattlefieldEngineFake e, IEnumerable<BattlefieldMobFake> mobs,
                        params string[] vars) =>
        string.Join(",", mobs.SelectMany(m => m.Calls.Select(c => $"{m.Id}:{c}"))) + "|" +
        string.Join(",", e.Calls.Where(c => c.StartsWith("SpawnMob", StringComparison.Ordinal) ||
                                            c.StartsWith("DespawnMob", StringComparison.Ordinal) ||
                                            c.StartsWith("RandomInt", StringComparison.Ordinal) ||
                                            c.StartsWith("ShowCrate", StringComparison.Ordinal))) + "|" +
        string.Join(",", bf.Calls.Where(c => c.StartsWith("Battlefield.InsertEntity", StringComparison.Ordinal) ||
                                             vars.Any(v => c.StartsWith($"Battlefield.SetLocalVar({v},",
                                                                        StringComparison.Ordinal))));

    // the framework's win over these fakes, as B5Out shows it: the crate put in and shown
    const string B5Win = "|ShowCrate(77)|Battlefield.InsertEntity(7,False,True)";

    // An Awful Autopsy's handleDeath (awful_autopsy.lua:32-44) in the given area: alive, the offsets 0 to 4 of the
    // area's base (CHAHNAMEEDS_STOMACH + (area - 1) * 5) that are alive (a negative one: another area's mob); missing,
    // those no mob answers for (the others of the arenas' 1000 to 1014 dead, HP 0)
    static string B5AutopsyDeath(int area, int[] alive, int[] missing = null)
    {
        return B5Try(() =>
        {
            var s = new QC.Battlefields.QuBiaArena.AwfulAutopsy();
            var (q, bf, e) = B5Ctx(s, area, QC.Mob.QubiaArena.CHAHNAMEEDS_STOMACH);
            // the arenas' mobs 1000 to 1014: each alive only where asked (the offsets are of the given area)
            int at = 1000 + (area - 1) * 5;
            var mobs = new List<BattlefieldMobFake>();
            for (int id = 1000; id < 1015; id++)
                if (missing == null || !missing.Contains(id - at))
                    mobs.Add(B5Mob(e, id, true, alive.Contains(id - at) ? 100 : 0));
            var g = s.Data.Groups;
            if (g.Count != 2 || g[0].Death == null || g[0].Death != g[1].Death) return "the groups' death differ";
            g[0].Death(q, mobs[0], 1);
            return B5Out(bf, e, new BattlefieldMobFake[0]);
        });
    }

    // An Awful Autopsy's onBattlefieldTick (awful_autopsy.lua:94-131): the battlefield's Phase and remaining time;
    // the area's Stomach (base + 0) as given at (10.5, 2, -3.25, rot 64) with a target (a char, id 50) or none; the
    // adds (+1 to +3) not spawned, or missing; the rolls answered in order
    static string B5AutopsyTick(int area, double phase, int remaining, int[] rolls = null, bool stomach = true,
                                int stomachHp = 100, bool stomachSpawned = true, bool target = true,
                                bool addMissing = false)
    {
        return B5Try(() =>
        {
            var s = new QC.Battlefields.QuBiaArena.AwfulAutopsy();
            var (q, bf, e) = B5Ctx(s, area, QC.Mob.QubiaArena.CHAHNAMEEDS_STOMACH);
            bf.RemainingTime = remaining;
            if (phase != 0) bf.LocalVars["Phase"] = phase;
            int at = 1000 + (area - 1) * 5;
            var mobs = new List<BattlefieldMobFake>();
            if (stomach)
            {
                var st = B5Mob(e, at, stomachSpawned, stomachHp);
                st.Pos = (10.5, 2, -3.25, 64);
                if (target) st.Target = new BattlefieldMobFake { Id = 50, IsMob = false };
                mobs.Add(st);
            }
            if (!addMissing)
                for (int i = 1; i <= 3; i++) mobs.Add(B5Mob(e, at + i, false));
            foreach (int r in rolls ?? new int[0]) e.Rolls.Enqueue(r);
            s.OnBattlefieldTick(q, 1);
            return B5Out(bf, e, mobs, "Phase");
        });
    }

    // the dogs of Let Sleeping Dogs Die, one per offset 0 to 3 of the area's base: (dead: HP 0, deathTime, a target,
    // missing: no mob)
    sealed class B5Dog
    {
        public bool Dead, Missing, Spawned = true;
        public uint DeathTime;
        public bool Target;
    }

    // Let Sleeping Dogs Die's onBattlefieldTick (let_sleeping_dogs_die.lua:23-150): the battlefield's local vars as
    // given, GetSystemTime now, the area's four dogs (CAPELTHWAITE + (area - 1) * 5 + 0 to 3); each stands at pos,
    // by default (-12.345, 1.5, -7.001, rot 127); a dog's target is a char of id 50 + its offset
    static string B5DogsTick(int area, uint now, B5Dog[] dogs, Dictionary<string, double> vars = null,
                             (double X, double Y, double Z, int Rot)? pos = null)
    {
        return B5Try(() =>
        {
            var s = new QC.Battlefields.QuBiaArena.LetSleepingDogsDie();
            var (q, bf, e) = B5Ctx(s, area, QC.Mob.QubiaArena.CAPELTHWAITE);
            e.SystemTime = now;
            foreach (var (k, v) in vars ?? new Dictionary<string, double>()) bf.LocalVars[k] = v;
            int at = 1000 + (area - 1) * 5;
            var mobs = new List<BattlefieldMobFake>();
            for (int i = 0; i < 4; i++)
            {
                var d = dogs[i];
                if (d.Missing) continue;
                var m = B5Mob(e, at + i, d.Spawned, d.Dead ? 0 : 100);
                if (d.DeathTime != 0) m.LocalVars["deathTime"] = d.DeathTime;
                m.Pos = pos ?? (-12.345, 1.5, -7.001, 127);
                if (d.Target) m.Target = new BattlefieldMobFake { Id = 50 + i, IsMob = false };
                mobs.Add(m);
            }
            s.OnBattlefieldTick(q, 1);
            return B5Out(bf, e, mobs, "xPos", "yPos", "zPos", "rPos", "xPosSign", "yPosSign", "zPosSign",
                         "respawnOffset", "battlefieldWon");
        });
    }

    static B5Dog Up() => new B5Dog();
    static B5Dog Dead(uint deathTime) => new B5Dog { Dead = true, DeathTime = deathTime };

    // Undying Promise's onBattlefieldTick (undying_promise.lua:50-101): the battlefield's local vars as given, the
    // area's Dark Knight (GHUL_I_BEABAN + (area - 1) * 3) and Black Mage (+1) spawned or not, or missing
    static string B5UndyingTick(int area, Dictionary<string, double> vars, bool drk = false, bool blm = false,
                                bool drkMissing = false, bool blmMissing = false)
    {
        return B5Try(() =>
        {
            var s = new QC.Battlefields.QuBiaArena.UndyingPromise();
            var (q, bf, e) = B5Ctx(s, area, QC.Mob.QubiaArena.GHUL_I_BEABAN);
            foreach (var (k, v) in vars) bf.LocalVars[k] = v;
            int at = 1000 + (area - 1) * 3;
            var mobs = new List<BattlefieldMobFake>();
            if (!drkMissing) mobs.Add(B5Mob(e, at, drk, drk ? 100 : 0));
            if (!blmMissing) mobs.Add(B5Mob(e, at + 1, blm, blm ? 100 : 0));
            s.OnBattlefieldTick(q, 1);
            return B5Out(bf, e, mobs, "battlefieldWon");
        });
    }

    // Factory Rejects' second group's allDeath (factory_rejects.lua:64-69) with the battlefield's dollsSpawned
    static string B5DollsDeath(double dollsSpawned)
    {
        return B5Try(() =>
        {
            var s = new QC.Battlefields.QuBiaArena.FactoryRejects();
            var (q, bf, e) = B5Ctx(s, 1, QC.Mob.QubiaArena.DOLL_FACTORY);
            if (dollsSpawned != 0) bf.LocalVars["dollsSpawned"] = dollsSpawned;
            var cb = s.Data.Groups.Count == 2 ? s.Data.Groups[1].AllDeath : null;
            if (cb == null) return "no allDeath";
            cb(q, new BattlefieldMobFake { Id = 1 });
            return B5Out(bf, e, new BattlefieldMobFake[0]);
        });
    }

    static void RunC3BfstandB5()
    {
        Console.WriteLine("\n== c3 B5: Qu'Bia Arena, the twelve orb fights ==");
        var cases = new (BattlefieldScript S, string File, string Data, string Groups, string Loot, string Labels)[]
        {
            (new QC.Battlefields.QuBiaArena.AwfulAutopsy(), "scripts/battlefields/QuBia_Arena/awful_autopsy",
             $"{QC.Zone.QubiaArena} AWFUL_AUTOPSY 3 50 900 15 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED CHAHNAMEEDS_STOMACH+4," +
             $"CHAHNAMEEDS_STOMACH+9,CHAHNAMEEDS_STOMACH+14 -",
             "ids=CHAHNAMEEDS_STOMACH/CHAHNAMEEDS_STOMACH~5/CHAHNAMEEDS_STOMACH~10;superlink=-;superlinkGroup=-;" +
             "spawned=-;death=handleDeath | ids=CHAHNAMEEDS_STOMACH~1+CHAHNAMEEDS_STOMACH~2+CHAHNAMEEDS_STOMACH~3/" +
             "CHAHNAMEEDS_STOMACH~6+CHAHNAMEEDS_STOMACH~7+CHAHNAMEEDS_STOMACH~8/CHAHNAMEEDS_STOMACH~11+" +
             "CHAHNAMEEDS_STOMACH~12+CHAHNAMEEDS_STOMACH~13;superlink=-;superlinkGroup=-;spawned=false;" +
             "death=handleDeath",
             "65535:10000:15000 | 849:10000x3 | 15148:620,15149:620,15150:620,15151:620,14842:620,14844:620," +
             "14845:620,14843:620,13677:620,13676:620,13678:620,13679:620,13169:620,13166:620,13168:620," +
             "13167:620x2 | 700:400,702:400,703:400,644:400,737:400,645:400,738:400,653:400,745:400,654:400," +
             "746:400,895:400,887:400,902:400,866:400,859:400,1116:400,1122:400,4814:400,4818:400,4621:400," +
             "4719:400,4896:400,4902:400,4172:200,4174:200x2",
             "OnBattlefieldTick|hook:OnBattlefieldTick,group:1:death,group:2:death,requiredItems:wear," +
             "requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.BrothersDAurphe(), "scripts/battlefields/QuBia_Arena/brothers_d_aurphe",
             $"{QC.Zone.QubiaArena} BROTHERS_D_AURPHE 6 60 1800 11 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - Vaicoliaux_B_DAurphe," +
             $"Maldaramet_B_DAurphe,Disfaurit_B_DAurphe,Jeumouque_B_DAurphe",
             "-",
             "65535:10000:18000 | 0:8000,17472:1000,17187:1000 | 14202:1250,14203:1250,14198:1250,14199:1250," +
             "14200:1250,14201:1250,14205:1250,14204:1250 | 481:200,475:200,478:200,477:200,479:200,474:200," +
             "480:200,476:200,791:350,801:350,810:350,784:350,802:350,797:350,803:350,805:350,775:350,770:350," +
             "772:350,774:350,769:350,773:350,776:350,771:350,702:350,700:350,887:350,654:350,902:350,745:350," +
             "653:350,652:350 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400,770:400," +
             "772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400,652:400," +
             "902:400,887:400,4173:200,4175:200 | 4812:3333,5005:3333,4749:3334",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.Celery(), "scripts/battlefields/QuBia_Arena/celery",
             $"{QC.Zone.QubiaArena} CELERY 3 60 900 16 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - Annihilated_Anthony," +
             $"Shredded_Samson,Mauled_Murdock,Punctured_Percy",
             "-",
             "1441:10000 | 1442:10000 | 830:10000 | 829:10000x3 | 14662:2500,14663:2500,17841:2500,18004:2500 | " +
             "14761:2500,13691:2500,13689:2500,13688:2500 | 0:9500,15185:500 | 791:500,801:500,654:1000,702:500," +
             "810:500,745:500,4173:500,784:500,700:500,802:500,653:500,797:500,769:500,652:500,803:500,773:500," +
             "776:500,4175:500,805:500",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.ComeIntoMyParlor(), "scripts/battlefields/QuBia_Arena/come_into_my_parlor",
             $"{QC.Zone.QubiaArena} COME_INTO_MY_PARLOR 6 0 1800 1 BC_Entrance Burning_Circle 1175 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - -",
             "mobs=Anansi;superlink=-;superlinkGroup=-;spawned=- | mobs=Son_of_Anansi;superlink=-;" +
             "superlinkGroup=-;spawned=false;allDeath=handleAllMonstersDefeated",
             "65535:10000:24000 | 0:1000,13425:600,13420:600,13433:600,13431:600,13429:600,13422:600,13419:600," +
             "13427:600,13421:600,13432:600,13423:600,13428:600,13424:600,13430:600,13426:600 | 0:3000,1110:435," +
             "836:435,658:435,837:435,942:1400,844:2450,1132:1400 | 13266:1600,13269:1600,13268:1600,13270:1600," +
             "13267:1600,4613:400,4659:400,4902:400,4748:400,4774:400 | 0:7000,13425:200,13420:200,13433:200," +
             "13431:200,13429:200,13422:200,13419:200,13427:200,13421:200,13432:200,13423:200,13428:200,13424:200," +
             "13430:200,13426:200 | 0:2500,4174:1250,4175:1250,19027:1500,19025:2000,19026:1500 | 0:3600,645:400," +
             "737:400,644:400,738:400,702:400,700:400,703:400,942:400,823:400,830:400,1132:400,887:400,902:400," +
             "866:400,895:400,1465:400 | 645:550,737:560,644:560,738:550,702:560,700:560,703:550,942:550,823:560," +
             "830:560,1132:550,887:550,902:550,866:550,895:560,1465:560,4172:560,4173:560 | 1110:625,836:625," +
             "658:625,837:625,942:2000,844:3500,1132:2000",
             "|group:2:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.DemolitionSquad(), "scripts/battlefields/QuBia_Arena/demolition_squad",
             $"{QC.Zone.QubiaArena} DEMOLITION_SQUAD 6 60 1800 8 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - " +
             $"Nephiyl_Rampartbreacher,Nephiyl_Keepcollapser,Nephiyl_Moatfiller,Nephiyl_Pinnacletosser",
             "-",
             "65535:10000:18000 | 14833:1250,14834:1250,14835:1250,14836:1250,14837:1250,14838:1250,14839:1250," +
             "14840:1250 | 481:200,475:200,478:200,477:200,479:200,474:200,480:200,476:200,791:350,801:350," +
             "810:350,784:350,802:350,797:350,803:350,805:350,775:350,770:350,772:350,774:350,769:350,773:350," +
             "776:350,771:350,702:350,700:350,887:350,654:350,902:350,745:350,653:350,652:350 | 791:400,801:400," +
             "810:400,784:400,802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400,773:400," +
             "776:400,771:400,702:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400,4173:200,4175:200 | " +
             "4812:3333,5005:3333,4749:3334",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.DieByTheSword(), "scripts/battlefields/QuBia_Arena/die_by_the_sword",
             $"{QC.Zone.QubiaArena} DIE_BY_THE_SWORD 3 30 900 9 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - Gladiatorial_Weapon",
             "-",
             "65535:10000:3000 | 16655:10000 | 0:5000,16655:2500,16606:1000,887:500,745:500,746:500 | 15285:250," +
             "15271:250,15272:250,15276:250,15281:250,15282:250,15284:250,15273:250,15279:250,15275:250,15283:250," +
             "15278:250,15277:250,15280:250,15274:250,14735:250,14734:250,14730:250,14736:250,14731:250,14738:250," +
             "13435:250,14729:250,14733:250,14732:250,13439:250,13438:250,13436:250,14737:250,643:200,736:200," +
             "644:200,645:200,651:200,652:200,744:200,653:200,694:200,690:200,807:50,814:50,795:50,806:50,809:50," +
             "800:50,796:50,799:50,4132:100x2 | 0:4500,5070:1500,4716:1400,4751:700,4868:700,4947:700,4116:500 | " +
             "0:9000,1603:1000 | 0:9000,1602:1000 | 0:9000,1601:1000",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.EVaseIveAction(), "scripts/battlefields/QuBia_Arena/e_vase_ive_action",
             $"{QC.Zone.QubiaArena} E_VASE_IVE_ACTION 6 0 1800 2 BC_Entrance Burning_Circle 1178 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - Fire_Pot,Ice_Pot," +
             $"Air_Pot,Earth_Pot,Thunder_Pot,Water_Pot",
             "-",
             "65535:10000:24000 | 0:1000,13425:600,13420:600,13433:600,13431:600,13429:600,13422:600,13419:600," +
             "13427:600,13421:600,13432:600,13423:600,13428:600,13424:600,13430:600,13426:600 | 0:3000,1110:435," +
             "836:435,658:435,837:435,942:1400,844:2450,1132:1400 | 4613:1500,4659:1500,4902:1500,4748:1500," +
             "4774:1500,4174:1250,4175:1250 | 0:7000,13425:200,13420:200,13433:200,13431:200,13429:200,13422:200," +
             "13419:200,13427:200,13421:200,13432:200,13423:200,13428:200,13424:200,13430:200,13426:200 | 0:3600," +
             "645:400,737:400,644:400,738:400,702:400,700:400,703:400,942:400,823:400,830:400,1132:400,887:400," +
             "902:400,866:400,895:400,1465:400 | 0:5000,19027:1500,19025:2000,19024:1500 | 645:550,737:560," +
             "644:560,738:550,702:560,700:560,703:550,942:550,823:560,830:560,1132:550,887:550,902:550,866:550," +
             "895:560,1465:560,4172:560,4173:560 | 1110:625,836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.FactoryRejects(), "scripts/battlefields/QuBia_Arena/factory_rejects",
             $"{QC.Zone.QubiaArena} FACTORY_REJECTS 6 40 1800 13 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED DOLL_FACTORY+6," +
             $"DOLL_FACTORY+13,DOLL_FACTORY+20 -",
             "ids=DOLL_FACTORY/DOLL_FACTORY~7/DOLL_FACTORY~14;superlink=-;superlinkGroup=1;spawned=- | " +
             "ids=DOLL_FACTORY~1+DOLL_FACTORY~2+DOLL_FACTORY~3+DOLL_FACTORY~4+DOLL_FACTORY~5/DOLL_FACTORY~8+" +
             "DOLL_FACTORY~9+DOLL_FACTORY~10+DOLL_FACTORY~11+DOLL_FACTORY~12/DOLL_FACTORY~15+DOLL_FACTORY~16+" +
             "DOLL_FACTORY~17+DOLL_FACTORY~18+DOLL_FACTORY~19;superlink=-;superlinkGroup=1;spawned=false;" +
             "allDeath=function",
             "65535:10000:6000 | 17995:1000,17572:1000,18210:1000,17696:1000,13674:4000,775:100,770:100,772:100," +
             "774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100,808:100,792:100,788:100,815:100," +
             "798:100,749:100,701:100,699:100,4174:100 | 18086:1000,17787:1000,17821:1000,4751:1000,13675:4000," +
             "775:100,770:100,772:100,774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100,808:100," +
             "792:100,788:100,815:100,798:100,749:100,701:100,699:100,4172:100 | 4858:3000,4717:2000,4947:2000," +
             "748:3000 | 4896:2000,4874:1000,4751:2000,4714:2000,703:3000 | 1165:10000 | 914:10000",
             "|group:2:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.IdolThoughts(), "scripts/battlefields/QuBia_Arena/idol_thoughts",
             $"{QC.Zone.QubiaArena} IDOL_THOUGHTS 6 50 1800 14 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - Fire_Golem," +
             $"Water_Golem,Wind_Golem,Earth_Golem",
             "-",
             "65535:10000:12000 | 955:10000 | 644:10000x2 | 1441:5000,1442:5000 | 18175:2500,18177:2500," +
             "18174:2500,18176:2500 | 700:400,702:400,703:400,644:400,737:400,645:400,738:400,653:400,745:400," +
             "654:400,746:400,895:400,887:400,902:400,866:400,859:400,1116:400,1122:400,4814:400,4818:400," +
             "4621:400,4719:400,4896:400,4902:400,4172:200,4174:200",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.InfernalSwarm(), "scripts/battlefields/QuBia_Arena/infernal_swarm",
             $"{QC.Zone.QubiaArena} INFERNAL_SWARM 6 0 1800 3 BC_Entrance Burning_Circle 1180 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - Hell_Fly,Beelzebub",
             "-",
             "65535:10000:24000 | 0:1000,13425:600,13420:600,13433:600,13431:600,13429:600,13422:600,13419:600," +
             "13427:600,13421:600,13432:600,13423:600,13428:600,13424:600,13430:600,13426:600 | 0:3000,1110:435," +
             "836:435,658:435,837:435,942:1400,844:2450,1132:1400 | 13261:1600,13264:1600,13263:1600,13265:1600," +
             "13262:1600,4613:400,4659:400,4902:400,4748:400,4774:400 | 0:7000,13425:200,13420:200,13433:200," +
             "13431:200,13429:200,13422:200,13419:200,13427:200,13421:200,13432:200,13423:200,13428:200,13424:200," +
             "13430:200,13426:200 | 0:2500,4174:1250,4175:1250,19027:1500,19025:2000,19026:1500 | 0:3600,645:400," +
             "737:400,644:400,738:400,702:400,700:400,703:400,942:400,823:400,830:400,1132:400,887:400,902:400," +
             "866:400,895:400,1465:400 | 645:550,737:560,644:560,738:550,702:560,700:560,703:550,942:550,823:560," +
             "830:560,1132:550,887:550,902:550,866:550,895:560,1465:560,4172:560,4173:560 | 1110:625,836:625," +
             "658:625,837:625,942:2000,844:3500,1132:2000",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.LetSleepingDogsDie(),
             "scripts/battlefields/QuBia_Arena/let_sleeping_dogs_die",
             $"{QC.Zone.QubiaArena} LET_SLEEPING_DOGS_DIE 6 30 1800 10 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED - Capelthwaite,Freybug," +
             $"Rongeur_Dos,Guytrash",
             "-",
             "65535:10000:4000 | 858:10000 | 0:2500,12398:2500,12393:2500,12403:2500 | 0:2500,13670:2500," +
             "13672:2500,13666:2500 | 0:8000,643:200,736:200,644:200,645:200,651:200,652:200,744:200,653:200," +
             "694:200,690:200 | 940:2500,703:2500 | 0:5000,4877:912,4878:913,4876:912,5070:913,4751:450,4947:450," +
             "4868:450 | 0:1000,1601:3000,1602:3000,1603:3000",
             "OnBattlefieldTick|hook:OnBattlefieldTick,essentialMobs:1,requiredItems:wear,requiredItems:worn,loot," +
             "exit:Burning_Circle"),
            (new QC.Battlefields.QuBiaArena.UndyingPromise(), "scripts/battlefields/QuBia_Arena/undying_promise",
             $"{QC.Zone.QubiaArena} UNDYING_PROMISE 3 40 900 12 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.QubiaArena}:A_CRACK_HAS_FORMED {QC.Zone.QubiaArena}:ORB_IS_CRACKED GHUL_I_BEABAN+2," +
             $"GHUL_I_BEABAN+5,GHUL_I_BEABAN+8 -",
             "ids=GHUL_I_BEABAN/GHUL_I_BEABAN~3/GHUL_I_BEABAN~6;superlink=-;superlinkGroup=-;spawned=- | " +
             "ids=GHUL_I_BEABAN~1/GHUL_I_BEABAN~4/GHUL_I_BEABAN~7;superlink=-;superlinkGroup=-;spawned=false",
             "65535:10000:5000 | 17994:1000,17995:1000,17821:1000,17787:1000,12405:4000,775:100,770:100,772:100," +
             "774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100,808:100,792:100,788:100,815:100," +
             "798:100,749:100,701:100,699:100,4174:100 | 18086:1000,18046:1000,18210:1000,18350:1000,12404:4000," +
             "775:100,770:100,772:100,774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100,808:100," +
             "792:100,788:100,815:100,798:100,749:100,701:100,699:100,4172:100 | 4858:3000,4717:2000,4947:2000," +
             "702:3000 | 4896:2000,4874:1000,4751:2000,4714:2000,745:1500,654:1500 | 880:10000x2",
             "OnBattlefieldTick|hook:OnBattlefieldTick,requiredItems:wear,requiredItems:worn,loot," +
             "exit:Burning_Circle"),
        };
        foreach (var (s, file, data, groups, loot, labels) in cases)
        {
            string key = s.Key;
            Check($"c3 B5: {key}: validates clean, its key and LegacyPath",
                  $"|battlefield.{s.ConstName.ToLowerInvariant()}|{file}",
                  B5Try(() => string.Join("; ", BattlefieldScriptValidator.Validate(s)) + $"|{key}|{s.LegacyPath}"));
            Check($"c3 B5: {key}: the data against {file}.lua's text", data, B5Try(() => B4Data(s)));
            var d = s.Data;
            // the files set only zoneId, battlefieldId, maxPlayers, levelCap, timeLimit, index, entryNpc, exitNpc,
            // requiredItems and armouryCrates (gen_checks.py refuses a file that sets more)
            Check($"c3 B5: {key}: the fields the file leaves out are Battlefield:new's defaults",
                  "0 0 0 False - True False True True True 5 False False - - - 0 0 0 0 0 0 False False False",
                  B5Try(() =>
                      $"{d.Area} {d.Title} {d.GrantXP} {d.GrantXPLockout} {d.LevelCapSetting ?? "-"} " +
                      $"{d.AllowSubjob} {d.AllowTrusts} {d.HasWipeGrace} {d.CanLoseExp} {d.ShowTimer} " +
                      $"{d.DelayToExit} {d.IsMission} {d.CleanupDebuffs} " +
                      $"{(d.RequiredKeyItems == null ? "-" : "set")} " +
                      $"{(d.LossEventParams == null ? "-" : "set")} {(d.AllowedAreas == null ? "-" : "set")} " +
                      $"{d.CsParam7 + d.CsParam8} {d.Paths.Count} {d.ProxyFields.Count} {d.OnEventUpdate.Count} " +
                      $"{d.OnEventFinish.Count} {d.Callbacks.Count} {d.RequiredItems.Keep} " +
                      $"{d.RequiredItems.WornMessageArgs != null} {d.Experimental}"));
            Check($"c3 B5: {key}: the C# framework's onEntryTrade alone in the zone: the orb worn: " +
                  "ORB_IS_CRACKED with 0, 0, 0, the item (one use), no menu (requiredItems:worn); not worn: the " +
                  "menu (the content's index bit)",
                  B5Try(() => $"none requiredItems:worn Player.MessageSpecial(300,0,0,0,{d.RequiredItems.Items[0]})|" +
                              $"event(32000,0,0,0,{1 << d.Index},0,0,0,0)"),
                  B5Try(() => $"{B4Trade(s, 1)}|{B4Trade(s, 0)}"));
            Check($"c3 B5: {key}: the groups against the file's content.groups", groups, B5Try(() => B5Groups(s)));
            Check($"c3 B5: {key}: the loot against the file's content.loot (ids through scripts/enum/item.lua)", loot,
                  B5Try(() => C2BLoot(d)));
            Check($"c3 B5: {key}: the hooks it overrides; its coverage labels", labels,
                  B5Try(() => $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
                              string.Join(",", s.CoverageLabels())));
        }

        // the five fights whose worn arm no trace reaches (their waivers): the same orb's earlier content in the
        // zone's order (An Awful Autopsy, Brothers D'Aurphe, Die by the Sword, Factory Rejects) takes the cracked
        // orb's trade; this content's own arm is pinned by the onEntryTrade check above
        foreach (var (first, second) in new (BattlefieldScript, BattlefieldScript)[]
        {
            (new QC.Battlefields.QuBiaArena.AwfulAutopsy(), new QC.Battlefields.QuBiaArena.IdolThoughts()),
            (new QC.Battlefields.QuBiaArena.BrothersDAurphe(), new QC.Battlefields.QuBiaArena.Celery()),
            (new QC.Battlefields.QuBiaArena.BrothersDAurphe(), new QC.Battlefields.QuBiaArena.DemolitionSquad()),
            (new QC.Battlefields.QuBiaArena.DieByTheSword(), new QC.Battlefields.QuBiaArena.LetSleepingDogsDie()),
            (new QC.Battlefields.QuBiaArena.FactoryRejects(), new QC.Battlefields.QuBiaArena.UndyingPromise()),
        })
            Check($"c3 B5: {second.Key}: its worn arm is shadowed: with {first.Key} before it in the zone's order " +
                  "(the same orb), the cracked orb's trade reaches the first's worn arm only",
                  $"none {first.Key}:requiredItems:worn {second.Key}:-", B5Try(() => B4WornPair(first, second)));

        // An Awful Autopsy's handleDeath: no win while one of the area's four (offsets 0 to 3) is alive; a missing
        // mob is not alive; the area's base is CHAHNAMEEDS_STOMACH + (area - 1) * 5; offset 4 (the crate) is not read
        string none = "||";
        Check("c3 B5: battlefield.awful_autopsy: handleDeath: none of the four alive: the win; each one alive alone: " +
              "nothing",
              $"{B5Win} / {none} / {none} / {none} / {none}",
              $"{B5AutopsyDeath(1, new int[0])} / {B5AutopsyDeath(1, new[] { 0 })} / " +
              $"{B5AutopsyDeath(1, new[] { 1 })} / {B5AutopsyDeath(1, new[] { 2 })} / " +
              $"{B5AutopsyDeath(1, new[] { 3 })}");
        Check("c3 B5: battlefield.awful_autopsy: handleDeath: the four missing (no mob): the win; offset 4 alive: " +
              "the win (not read)",
              $"{B5Win} / {B5Win}",
              $"{B5AutopsyDeath(1, new int[0], new[] { 0, 1, 2, 3 })} / {B5AutopsyDeath(1, new[] { 4 })}");
        Check("c3 B5: battlefield.awful_autopsy: handleDeath in areas 2 and 3: the area's own four (base + 5, + 10): " +
              "one of them alive: nothing; only another area's alive: the win",
              $"{none} / {none} / {B5Win} / {B5Win}",
              $"{B5AutopsyDeath(2, new[] { 3 })} / {B5AutopsyDeath(3, new[] { 0 })} / " +
              $"{B5AutopsyDeath(2, new[] { -5 })} / {B5AutopsyDeath(3, new[] { -2 })}");

        // An Awful Autopsy's onBattlefieldTick
        string intestine = "1001:Mob.SetSpawn(10,2,-2.75,64),1001:Mob.UpdateEnmity(50)|RandomInt(-1,1)," +
                           "RandomInt(-1,1),SpawnMob(1001)|Battlefield.SetLocalVar(Phase,1)";
        Check("c3 B5: battlefield.awful_autopsy: the tick at Phase 0 and 480 s left (timedSpawns[0]: <= 480): Phase " +
              "1; the Intestine (+1) set by the Stomach (x + roll * 0.5, the Stomach's y, z + roll * 0.5, its rot: " +
              "the x roll first), spawned, on the Stomach's target",
              intestine, B5AutopsyTick(1, 0, 480, new[] { -1, 1 }));
        Check("c3 B5: battlefield.awful_autopsy: the tick at Phase 0 and 481 s left: nothing",
              none, B5AutopsyTick(1, 0, 481));
        Check("c3 B5: battlefield.awful_autopsy: Phase 1: 361 s left nothing, 360 the Liver (+2), Phase 2; Phase 2: " +
              "121 nothing, 120 Chahnameed (+3), Phase 3 (rolls 1, -1 and 0, 0)",
              $"{none} / 1002:Mob.SetSpawn(11,2,-3.75,64),1002:Mob.UpdateEnmity(50)|RandomInt(-1,1),RandomInt(-1,1)," +
              $"SpawnMob(1002)|Battlefield.SetLocalVar(Phase,2) / {none} / 1003:Mob.SetSpawn(10.5,2,-3.25,64)," +
              "1003:Mob.UpdateEnmity(50)|RandomInt(-1,1),RandomInt(-1,1),SpawnMob(1003)|" +
              "Battlefield.SetLocalVar(Phase,3)",
              $"{B5AutopsyTick(1, 1, 361)} / {B5AutopsyTick(1, 1, 360, new[] { 1, -1 })} / " +
              $"{B5AutopsyTick(1, 2, 121)} / {B5AutopsyTick(1, 2, 120, new[] { 0, 0 })}");
        Check("c3 B5: battlefield.awful_autopsy: the tick at Phase 3: nothing, the time left at 0",
              none, B5AutopsyTick(1, 3, 0));
        Check("c3 B5: battlefield.awful_autopsy: the tick with the Stomach missing, dead (HP 0) or despawned: nothing",
              $"{none} / {none} / {none}",
              $"{B5AutopsyTick(1, 0, 0, stomach: false)} / {B5AutopsyTick(1, 0, 0, stomachHp: 0)} / " +
              $"{B5AutopsyTick(1, 0, 0, stomachSpawned: false)}");
        Check("c3 B5: battlefield.awful_autopsy: the tick with the Stomach on no target: the Intestine spawned, no " +
              "enmity",
              "1001:Mob.SetSpawn(10,2,-2.75,64)|RandomInt(-1,1),RandomInt(-1,1),SpawnMob(1001)|" +
              "Battlefield.SetLocalVar(Phase,1)",
              B5AutopsyTick(1, 0, 480, new[] { -1, 1 }, target: false));
        Check("c3 B5: battlefield.awful_autopsy: the tick with no mob for the add: Phase 1 only (no roll, no spawn)",
              "||Battlefield.SetLocalVar(Phase,1)", B5AutopsyTick(1, 0, 480, addMissing: true));
        Check("c3 B5: battlefield.awful_autopsy: the tick in areas 2 and 3: the area's Stomach (base + 5, + 10) and " +
              "its add",
              "1006:Mob.SetSpawn(10,2,-2.75,64),1006:Mob.UpdateEnmity(50)|RandomInt(-1,1),RandomInt(-1,1)," +
              "SpawnMob(1006)|Battlefield.SetLocalVar(Phase,1) / 1012:Mob.SetSpawn(10,2,-2.75,64)," +
              "1012:Mob.UpdateEnmity(50)|RandomInt(-1,1),RandomInt(-1,1),SpawnMob(1012)|" +
              "Battlefield.SetLocalVar(Phase,2)",
              $"{B5AutopsyTick(2, 0, 480, new[] { -1, 1 })} / {B5AutopsyTick(3, 1, 300, new[] { -1, 1 })}");

        // Factory Rejects' allDeath: the win once dollsSpawned is 5 or more
        Check("c3 B5: battlefield.factory_rejects: the dolls' allDeath: dollsSpawned 0 and 4 nothing; 5 and 6 the win",
              $"{none} / {none} / {B5Win} / {B5Win}",
              $"{B5DollsDeath(0)} / {B5DollsDeath(4)} / {B5DollsDeath(5)} / {B5DollsDeath(6)}");

        // Let Sleeping Dogs Die's onBattlefieldTick
        string queued = "1000:Mob.SetLocalVar(deathTime,0),1000:Mob.SetBehavior(0)|DespawnMob(1000)|" +
                        "Battlefield.SetLocalVar(xPos,1234),Battlefield.SetLocalVar(yPos,150)," +
                        "Battlefield.SetLocalVar(zPos,700),Battlefield.SetLocalVar(rPos,12700)," +
                        "Battlefield.SetLocalVar(xPosSign,1),Battlefield.SetLocalVar(yPosSign,0)," +
                        "Battlefield.SetLocalVar(zPosSign,1),Battlefield.SetLocalVar(respawnOffset,1)";
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick, a dog dead 30 s (deathTime 100, now 130): its " +
              "place kept (times 100, floored, the signs apart), respawnOffset 1, its deathTime 0, its behaviour " +
              "NONE, despawned; 29 s: nothing",
              $"{queued} / {none}",
              $"{B5DogsTick(1, 130, new[] { Dead(100), Up(), Up(), Up() })} / " +
              $"{B5DogsTick(1, 129, new[] { Dead(100), Up(), Up(), Up() })}");
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick, a dog dead with deathTime 0 (a day on): not " +
              "counted, nothing; now before its deathTime (a Lua number, below 0): nothing",
              $"{none} / {none}",
              $"{B5DogsTick(1, 86400, new[] { Dead(0), Up(), Up(), Up() })} / " +
              $"{B5DogsTick(1, 100, new[] { Dead(200), Up(), Up(), Up() })}");
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick, a dog dead 30 s at (3.219, 0, 0, rot 0): the " +
              "signs 0 (a coordinate of 0 is not below 0)",
              "1000:Mob.SetLocalVar(deathTime,0),1000:Mob.SetBehavior(0)|DespawnMob(1000)|" +
              "Battlefield.SetLocalVar(xPos,321),Battlefield.SetLocalVar(yPos,0)," +
              "Battlefield.SetLocalVar(zPos,0),Battlefield.SetLocalVar(rPos,0)," +
              "Battlefield.SetLocalVar(xPosSign,0),Battlefield.SetLocalVar(yPosSign,0)," +
              "Battlefield.SetLocalVar(zPosSign,0),Battlefield.SetLocalVar(respawnOffset,1)",
              B5DogsTick(1, 130, new[] { Dead(100), Up(), Up(), Up() }, pos: (3.219, 0, 0, 0)));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick, a living dog with a deathTime 30 s old: not " +
              "read (only a dead dog's is), nothing",
              none, B5DogsTick(1, 130, new[] { new B5Dog { DeathTime = 100 }, Up(), Up(), Up() }));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick, the second and third dogs dead 30 s: only the " +
              "second (the first in id order) queued, respawnOffset 2",
              "1001:Mob.SetLocalVar(deathTime,0),1001:Mob.SetBehavior(0)|DespawnMob(1001)|" +
              "Battlefield.SetLocalVar(xPos,1234),Battlefield.SetLocalVar(yPos,150)," +
              "Battlefield.SetLocalVar(zPos,700),Battlefield.SetLocalVar(rPos,12700)," +
              "Battlefield.SetLocalVar(xPosSign,1),Battlefield.SetLocalVar(yPosSign,0)," +
              "Battlefield.SetLocalVar(zPosSign,1),Battlefield.SetLocalVar(respawnOffset,2)",
              B5DogsTick(1, 200, new[] { Up(), Dead(100), Dead(100), Up() }));
        string allFour = "1000:Mob.SetBehavior(0),1001:Mob.SetBehavior(0),1002:Mob.SetBehavior(0)," +
                         "1003:Mob.SetBehavior(0)|DespawnMob(1000),DespawnMob(1001),DespawnMob(1002)," +
                         "DespawnMob(1003),ShowCrate(77)|Battlefield.SetLocalVar(battlefieldWon,1)," +
                         "Battlefield.InsertEntity(7,False,True)";
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick, all four dead under 30 s: each despawned with its " +
              "behaviour NONE, battlefieldWon 1, the win; three dead, the fourth alive: nothing; four dead, one with " +
              "deathTime 0: nothing; three dead, the fourth missing: nothing",
              $"{allFour} / {none} / {none} / {none}",
              $"{B5DogsTick(1, 110, new[] { Dead(100), Dead(100), Dead(100), Dead(100) })} / " +
              $"{B5DogsTick(1, 110, new[] { Dead(100), Dead(100), Dead(100), Up() })} / " +
              $"{B5DogsTick(1, 110, new[] { Dead(100), Dead(100), Dead(0), Dead(100) })} / " +
              $"{B5DogsTick(1, 110, new[] { Dead(100), Dead(100), Dead(100), new B5Dog { Missing = true } })}");
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick, all four dead under 30 s, one with deathTime 1 " +
              "(the least above 0): counted, the win",
              allFour, B5DogsTick(1, 20, new[] { Dead(1), Dead(10), Dead(10), Dead(10) }));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick with battlefieldWon set: nothing, all four dead",
              none, B5DogsTick(1, 110, new[] { Dead(100), Dead(100), Dead(100), Dead(100) },
                               new Dictionary<string, double> { ["battlefieldWon"] = 1 }));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the tick in area 2: the area's dogs (base + 5)",
              queued.Replace("1000:", "1005:").Replace("DespawnMob(1000)", "DespawnMob(1005)"),
              B5DogsTick(2, 130, new[] { Dead(100), Up(), Up(), Up() }));
        var kept = new Dictionary<string, double>
        {
            ["xPos"] = 1234, ["yPos"] = 150, ["zPos"] = 700, ["rPos"] = 12700, ["xPosSign"] = 1, ["zPosSign"] = 1,
            ["respawnOffset"] = 2,
        };
        string reset = "Battlefield.SetLocalVar(xPos,0),Battlefield.SetLocalVar(yPos,0)," +
                       "Battlefield.SetLocalVar(zPos,0),Battlefield.SetLocalVar(rPos,0)," +
                       "Battlefield.SetLocalVar(xPosSign,0),Battlefield.SetLocalVar(yPosSign,0)," +
                       "Battlefield.SetLocalVar(zPosSign,0),Battlefield.SetLocalVar(respawnOffset,0)";
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the respawn tick (respawnOffset 2, the dog not spawned): " +
              "spawned, set at the kept place (/ 100, the signs back, the rot / 100), on the first other living " +
              "dog's target (a dead one with a target, one alive with none skipped), the vars back to 0",
              "1001:Mob.SetPos(-12.34,1.5,-7,127),1001:Mob.UpdateEnmity(53)|SpawnMob(1001)|" + reset,
              B5DogsTick(1, 500, new[]
              {
                  new B5Dog { Dead = true, Target = true }, new B5Dog { Dead = true, Spawned = false }, Up(),
                  new B5Dog { Target = true },
              }, kept));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the respawn tick: two other dogs with targets: the first " +
              "only; no other with one: no enmity",
              "1000:Mob.SetPos(-12.34,1.5,-7,127),1000:Mob.UpdateEnmity(51)|SpawnMob(1000)|" + reset + " / " +
              "1000:Mob.SetPos(-12.34,1.5,-7,127)|SpawnMob(1000)|" + reset,
              B5DogsTick(1, 500, new[]
              {
                  new B5Dog { Dead = true, Spawned = false, Target = true }, new B5Dog { Target = true },
                  new B5Dog { Target = true }, Up(),
              }, new Dictionary<string, double>(kept) { ["respawnOffset"] = 1 }) + " / " +
              B5DogsTick(1, 500, new[] { new B5Dog { Dead = true, Spawned = false }, Up(), Up(), Up() },
                         new Dictionary<string, double>(kept) { ["respawnOffset"] = 1 }));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the respawn tick of the second dog: the first dog's target " +
              "(the loop starts at the area's base), not the third's",
              "1001:Mob.SetPos(-12.34,1.5,-7,127),1001:Mob.UpdateEnmity(50)|SpawnMob(1001)|" + reset,
              B5DogsTick(1, 500, new[]
              {
                  new B5Dog { Target = true }, new B5Dog { Dead = true, Spawned = false },
                  new B5Dog { Target = true }, Up(),
              }, kept));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the respawn tick with another dog missing (no mob): " +
              "skipped, the next living dog's target",
              "1001:Mob.SetPos(-12.34,1.5,-7,127),1001:Mob.UpdateEnmity(52)|SpawnMob(1001)|" + reset,
              B5DogsTick(1, 500, new[]
              {
                  new B5Dog { Missing = true }, new B5Dog { Dead = true, Spawned = false },
                  new B5Dog { Target = true }, Up(),
              }, kept));
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the respawn tick with the dog still spawned, or missing: " +
              "nothing",
              $"{none} / {none}",
              $"{B5DogsTick(1, 500, new[] { Up(), Dead(0), Up(), Up() }, kept)} / " +
              $"{B5DogsTick(1, 500, new[] { Up(), new B5Dog { Missing = true }, Up(), Up() }, kept)}");
        Check("c3 B5: battlefield.let_sleeping_dogs_die: the respawn tick in area 3 (base + 10), the signs 0: the " +
              "place as kept",
              "1013:Mob.SetPos(12.34,1.5,7,127)|SpawnMob(1013)|" + reset,
              B5DogsTick(3, 500, new[] { Up(), Up(), Up(), new B5Dog { Dead = true, Spawned = false } },
                         new Dictionary<string, double>(kept)
                         {
                             ["xPosSign"] = 0, ["zPosSign"] = 0, ["respawnOffset"] = 4,
                         }));

        // Undying Promise's onBattlefieldTick
        var at = new Dictionary<string, double>
        {
            ["xPos"] = 1234, ["yPos"] = 150, ["zPos"] = 700, ["rPos"] = 127, ["xPosSign"] = 1, ["zPosSign"] = 1,
        };
        Dictionary<string, double> Deaths(double n) => new Dictionary<string, double>(at) { ["deaths"] = n };
        string drk = "1000:Mob.Spawn(,),1000:Mob.SetPos(-12.34,1.5,-7,127)||";
        string blm = "1001:Mob.Spawn(,),1001:Mob.SetPos(-12.34,1.5,-7,127)||";
        Check("c3 B5: battlefield.undying_promise: the tick, neither form spawned: deaths 0 and 2 the Dark Knight, 3 " +
              "and 4 the Black Mage, each spawned and set at the kept place (/ 100, the signs back, the rot as " +
              "kept); 5 and 6 battlefieldWon 1 and the win",
              $"{drk} / {drk} / {blm} / {blm} / |ShowCrate(77)|Battlefield.SetLocalVar(battlefieldWon,1)," +
              "Battlefield.InsertEntity(7,False,True) / |ShowCrate(77)|Battlefield.SetLocalVar(battlefieldWon,1)," +
              "Battlefield.InsertEntity(7,False,True)",
              $"{B5UndyingTick(1, Deaths(0))} / {B5UndyingTick(1, Deaths(2))} / {B5UndyingTick(1, Deaths(3))} / " +
              $"{B5UndyingTick(1, Deaths(4))} / {B5UndyingTick(1, Deaths(5))} / {B5UndyingTick(1, Deaths(6))}");
        Check("c3 B5: battlefield.undying_promise: the tick with the Dark Knight spawned, or the Black Mage: nothing",
              $"{none} / {none}",
              $"{B5UndyingTick(1, Deaths(5), drk: true)} / {B5UndyingTick(1, Deaths(5), blm: true)}");
        Check("c3 B5: battlefield.undying_promise: the tick with no mob for the Dark Knight, or for the Black Mage: " +
              "nothing",
              $"{none} / {none}",
              $"{B5UndyingTick(1, Deaths(5), drkMissing: true)} / {B5UndyingTick(1, Deaths(5), blmMissing: true)}");
        Check("c3 B5: battlefield.undying_promise: the tick with battlefieldWon set: nothing",
              none, B5UndyingTick(1, new Dictionary<string, double>(Deaths(5)) { ["battlefieldWon"] = 1 }));
        Check("c3 B5: battlefield.undying_promise: the tick in areas 2 and 3: the area's forms (base + 3, + 6)",
              "1003:Mob.Spawn(,),1003:Mob.SetPos(-12.34,1.5,-7,127)|| / 1007:Mob.Spawn(,)," +
              "1007:Mob.SetPos(-12.34,1.5,-7,127)||",
              $"{B5UndyingTick(2, Deaths(1))} / {B5UndyingTick(3, Deaths(3))}");
    }
}
