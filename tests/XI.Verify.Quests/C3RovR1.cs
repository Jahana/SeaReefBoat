// XI.Verify.Quests -- quest rework C3 R1: Rhapsodies of Vana'diel 1-2 to 1-15 (Resonance to Impurity) on C#. Each
// mission's data against its Lua file's (as it stood at the recording, 2e3e7c68), and the arms a trace cannot see:
// every reply's kind and modifiers (a mission reply at priority 1005, an importantOnce or a progress event shows the
// same packet as its other kinds when no rival reply stands on the NPC), each part of every multi-part condition, the
// mission:complete arms no trace takes (its false answer on the item-less rewards), the support job arm of Set Free
// (hasJob(0), which no flow statement sets), the set-downs and the teleport, and each telepoint's handler on its own.
using System;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using R = XI.QuestContent.Missions.Rov;

internal static partial class Program
{
    internal static void RunC3RovR1()
    {
        Console.WriteLine("\n== c3 R1: RoV 1-2 to 1-15 on C# ==");
        RunC3R1Data();
        RunC3R1Fixed();
        RunC3R1SelbinaMhaura();
        RunC3R1SetFree();
        RunC3R1Norg();
        RunC3R1Telepoints();
        RunC3R1Qufim();
        RunC3R1LandAfterTime();
        RunC3R1FatesCall();
        RunC3R1Last();
    }

    static MissionScript[] C3R1All() => new MissionScript[]
    {
        new R.Resonance(), new R.EmissaryFromTheSeas(), new R.SetFree(), new R.TheBeginning(), new R.FlamesOfPrayer(),
        new R.ThePathUntraveled(), new R.AtTheHeavensDoor(), new R.TheLionsRoar(), new R.EddiesOfDespairI(),
        new R.ALandAfterTime(), new R.FatesCall(), new R.WhatLiesBeyond(), new R.TheTiesThatBind(), new R.Impurity(),
    };

    // an R1 mission's fake: the mission (its id) current or another one, the RoV status, the option
    static Fake C3R1Fake(int mission, int current, int status = 0, int option = 0)
    {
        var f = new Fake { ThisMission = (MissionLog.RoV, mission), Option = option };
        f.CurrentMissions[QC.MissionLog.Rov] = current;
        f.MissionStatuses[QC.MissionLog.Rov] = status;
        return f;
    }

    static void RunC3R1Data()
    {
        var all = C3R1All();
        Check("c3 R1: the fourteen missions' keys and Lua files",
              "mission.rov.resonance scripts/missions/rov/1_02_Resonance|" +
              "mission.rov.emissary_from_the_seas scripts/missions/rov/1_03_Emissary_from_the_Seas|" +
              "mission.rov.set_free scripts/missions/rov/1_04_Set_Free|" +
              "mission.rov.the_beginning scripts/missions/rov/1_05_The_Beginning|" +
              "mission.rov.flames_of_prayer scripts/missions/rov/1_06_Flames_of_Prayer|" +
              "mission.rov.the_path_untraveled scripts/missions/rov/1_07_The_Path_Untraveled|" +
              "mission.rov.at_the_heavens_door scripts/missions/rov/1_08_At_Heavens_Door|" +
              "mission.rov.the_lions_roar scripts/missions/rov/1_09_The_Lions_Roar|" +
              "mission.rov.eddies_of_despair_i scripts/missions/rov/1_10_Eddies_of_Despair_I|" +
              "mission.rov.a_land_after_time scripts/missions/rov/1_11_A_Land_After_Time|" +
              "mission.rov.fates_call scripts/missions/rov/1_12_Fates_Call|" +
              "mission.rov.what_lies_beyond scripts/missions/rov/1_13_What_Lies_Beyond|" +
              "mission.rov.the_ties_that_bind scripts/missions/rov/1_14_The_Ties_that_Bind|" +
              "mission.rov.impurity scripts/missions/rov/1_15_Impurity",
              string.Join("|", all.Select(m => $"{m.Key} {m.LegacyPath}")));
        Check("c3 R1: the missions validate clean", "",
              string.Join(" | ", all.SelectMany(m => QuestScriptValidator.Validate(m.Compile()))));
        // the Lua reward tables: nextMission each (EMISSARY_FROM_THE_SEAS 3 ... THE_LOST_AVATAR 36); keyItem
        // REISENJIMA_SANCTORIUM_ORB (1-5), RHAPSODY_IN_WHITE (1-6), RHAPSODY_IN_UMBER (1-11); item
        // CIPHER_OF_LIONS_ALTER_EGO_II (1-11); nothing else
        Check("c3 R1: the rewards (item, key item, next mission of the RoV log), as the Lua tables have them",
              $",,3|,,4|,,6|,{QC.KeyItem.ReisenjimaSanctoriumOrb},10|,{QC.KeyItem.RhapsodyInWhite},12|,,18|,,20|,,22|" +
              $",,26|{QC.Item.CipherOfLionsAlterEgoIi},{QC.KeyItem.RhapsodyInUmber},28|,,30|,,32|,,34|,,36",
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.Item},{r.KeyItem},{(r.NextLog == MissionLog.RoV ? r.NextMission : -1)}")));
        Check("c3 R1: the rewards hold nothing else (gil, bayld, exp, title, rank, item and key item lists)",
              string.Join("|", all.Select(_ => "")),
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.Gil}{r.Bayld}{r.Exp}{r.Title}{r.Rank}{r.RankPoints}{r.Items?.Length}{r.KeyItems?.Length}")));
        Check("c3 R1: the ids: Emissary from the Seas 3 to The Lost Avatar 36; the key items 2837 2884 " +
              "2885; the cipher 10159",
              "3 4 6 10 12 18 20 22 26 28 30 32 34 36 2837 2884 2885 10159",
              string.Join(" ", new[]
              {
                  QC.Mission.Rov.EmissaryFromTheSeas, QC.Mission.Rov.SetFree, QC.Mission.Rov.TheBeginning,
                  QC.Mission.Rov.FlamesOfPrayer, QC.Mission.Rov.ThePathUntraveled, QC.Mission.Rov.AtTheHeavensDoor,
                  QC.Mission.Rov.TheLionsRoar, QC.Mission.Rov.EddiesOfDespairI, QC.Mission.Rov.ALandAfterTime,
                  QC.Mission.Rov.FatesCall, QC.Mission.Rov.WhatLiesBeyond, QC.Mission.Rov.TheTiesThatBind,
                  QC.Mission.Rov.Impurity, QC.Mission.Rov.TheLostAvatar, QC.KeyItem.ReisenjimaSanctoriumOrb,
                  QC.KeyItem.RhapsodyInWhite, QC.KeyItem.RhapsodyInUmber, QC.Item.CipherOfLionsAlterEgoIi,
              }));
        Check("c3 R1: the states' shapes (current, status, a guard) of each mission",
              "T/0/|T//|T//|T//|T//|T//,T//|T//|T//|T//|T//|T//when|T//|T//|T//",
              string.Join("|", all.Select(m => string.Join(",", m.Compile().States
                  .Select(s => s.MissionMatches.Single()).Select(s =>
                  $"{(s.IsCurrent == true ? "T" : s.IsCurrent == false ? "F" : "")}/{s.Status}/" +
                  $"{(s.When != null ? "when" : "")}")))));
        Check("c3 R1: each mission's handlers per state",
              "4|4|6|8|2|6,2|3|2|5|6|20|3|2|2",
              string.Join("|", all.Select(m => string.Join(",", m.Compile().States.Select(s => s.Handlers.Count)))));
    }

    // Every fixed reply (its state, zone, NPC, kind and modifiers)
    static void RunC3R1Fixed()
    {
        string Fixed(MissionScript m) => string.Join(" ", m.Compile().States.SelectMany((s, i) =>
            s.Handlers.Where(h => h.Fixed != null).Select(h =>
                $"{i}/{h.Zone}/{h.Entity}={QuestContextFake.Describe(h.Fixed)}")));
        Check("c3 R1: The Beginning's fixed replies: _700 276 and Comitiolus' DIDYA_GET_BUMPED at priority 1005, " +
              "Heillal's progress event 281",
              "0/252/_700=Event(276):setPriority(1005) " +
              "0/252/Comitiolus=MessageSpecial(252:DIDYA_GET_BUMPED):setPriority(1005) " +
              "0/252/Heillal=ProgressEvent(281)",
              Fixed(new R.TheBeginning()));
        Check("c3 R1: The Path Untraveled's section 2: _700's DOOR_IS_LOCKED, Gilgamesh's 263; At Heaven's Door's " +
              "_700: DOOR_IS_LOCKED",
              "1/252/_700=MessageSpecial(252:DOOR_IS_LOCKED) 1/252/Gilgamesh=Event(263)|" +
              "0/252/_700=MessageSpecial(252:DOOR_IS_LOCKED)",
              $"{Fixed(new R.ThePathUntraveled())}|{Fixed(new R.AtTheHeavensDoor())}");
        Check("c3 R1: What Lies Beyond's Comitiolus 6; The Ties that Bind's qm7 and Impurity's qm11: progress events",
              "0/252/Comitiolus=Event(6)|0/176/qm7=ProgressEvent(34)|0/123/qm11=ProgressEvent(212)",
              $"{Fixed(new R.WhatLiesBeyond())}|{Fixed(new R.TheTiesThatBind())}|{Fixed(new R.Impurity())}");
        Check("c3 R1: no other mission has a fixed reply",
              "",
              string.Join(" ", C3R1All().Where(m => m is not (R.TheBeginning or R.ThePathUntraveled or
                  R.AtTheHeavensDoor or R.WhatLiesBeyond or R.TheTiesThatBind or R.Impurity)).Select(Fixed)
                  .Where(s => s != "")));
    }

    // 1-2 Resonance's zone-ins and finishes; 1-3 Emissary from the Seas' two NPCs and finishes
    static void RunC3R1SelbinaMhaura()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        var trig = QuestHandlerKind.OnTrigger;
        var zin = QuestHandlerKind.OnZoneIn;
        int rov = QC.MissionLog.Rov;

        int res = QC.Mission.Rov.Resonance;
        var resDef = new R.Resonance().Compile();
        Check("c3 R1 resonance: the section holds current at status 0; not at status 1, nor with Emissary current",
              "True False False",
              $"{resDef.States[0].IsMissionMatch(C3R1Fake(res, res))} " +
              $"{resDef.States[0].IsMissionMatch(C3R1Fake(res, res, 1))} " +
              $"{resDef.States[0].IsMissionMatch(C3R1Fake(res, QC.Mission.Rov.EmissaryFromTheSeas))}");
        Check("c3 R1 resonance: the zone-ins: Mhaura 368, Selbina 176 (plain events; the bridge returns the id)",
              "Event(368)/368 Event(176)/176",
              string.Join(" ", new[] { QC.Zone.Mhaura, QC.Zone.Selbina }.Select(z =>
              {
                  var r = C2MHandler(resDef, 0, zin, z).Reply(C3R1Fake(res, res));
                  return $"{QuestContextFake.Describe(r)}/{QuestContextFake.DescribeZoneIn(r)}";
              })));
        string ResFinish(ushort zone, int csid, bool completes)
        {
            var f = C3R1Fake(res, res);
            f.CompleteResult = completes;
            return C2MRun(C2MHandler(resDef, 0, fin, zone, id: csid), f);
        }
        Check("c3 R1 resonance: 368 completes, then status 2; 176 completes, then status 1; a completion that fails " +
              "(no reward item, never in play) sets no status",
              $"Mission.Complete(),Player.SetMissionStatus({rov},2)|" +
              $"Mission.Complete(),Player.SetMissionStatus({rov},1)|" +
              "Mission.Complete()|Mission.Complete()",
              $"{ResFinish(QC.Zone.Mhaura, 368, true)}|{ResFinish(QC.Zone.Selbina, 176, true)}|" +
              $"{ResFinish(QC.Zone.Mhaura, 368, false)}|{ResFinish(QC.Zone.Selbina, 176, false)}");

        int em = QC.Mission.Rov.EmissaryFromTheSeas;
        var emDef = new R.EmissaryFromTheSeas().Compile();
        string Npc(ushort zone, string npc, int status) =>
            C2MReply(C2MHandler(emDef, 0, trig, zone, npc), C3R1Fake(em, em, status));
        Check("c3 R1 emissary: Naillina: the progress event 14 (0, 0, 0, 0, 0, 0, 0, 1) at status 1 only",
              "null|ProgressEvent(14,0,0,0,0,0,0,0,1)|null|null",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => Npc(QC.Zone.Selbina, QC.Npc.Selbina.Naillina, s))));
        Check("c3 R1 emissary: Numi Adaligo: the progress event 50 (0, 0, 0, 0, 0, 0, 0, 1) at status 2 only",
              "null|null|ProgressEvent(50,0,0,0,0,0,0,0,1)|null",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => Npc(QC.Zone.Mhaura, QC.Npc.Mhaura.NumiAdaligo, s))));
        string EmFinish(ushort zone, int csid, int option) =>
            C2MRun(C2MHandler(emDef, 0, fin, zone, id: csid), C3R1Fake(em, em, 0, option));
        Check("c3 R1 emissary: 14's finish on option 1 completes, then status 1; options 0 and 2 nothing",
              $"|Mission.Complete(),Player.SetMissionStatus({rov},1)|",
              string.Join("|", new[] { 0, 1, 2 }.Select(o => EmFinish(QC.Zone.Selbina, 14, o))));
        Check("c3 R1 emissary: 50's finish on option 1 completes, then status 2; options 0 and 2 nothing",
              $"|Mission.Complete(),Player.SetMissionStatus({rov},2)|",
              string.Join("|", new[] { 0, 1, 2 }.Select(o => EmFinish(QC.Zone.Mhaura, 50, o))));
        var failed = C3R1Fake(em, em, 0, 1);
        failed.CompleteResult = false;
        Check("c3 R1 emissary: the finish sets the status whatever the completion answers",
              $"Mission.Complete(),Player.SetMissionStatus({rov},1)",
              C2MRun(C2MHandler(emDef, 0, fin, QC.Zone.Selbina, id: 14), failed));
    }

    // 1-4 Set Free: the trades' two parts, hasJob(0) both ways, the reward's bail-out
    static void RunC3R1SetFree()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        var trig = QuestHandlerKind.OnTrigger;
        var trade = QuestHandlerKind.OnTrade;
        int rov = QC.MissionLog.Rov, sf = QC.Mission.Rov.SetFree;
        var d = new R.SetFree().Compile();
        Fake F(int status, bool matches, bool subJob = false, bool gives = true, int option = 0)
        {
            var f = C3R1Fake(sf, sf, status, option);
            f.TradeResult = matches;
            f.GiveResult = gives;
            if (subJob) f.UnlockedJobs.Add(0);
            return f;
        }
        string Trade(ushort zone, string npc, Fake f) => C2MReply(C2MHandler(d, 0, trade, zone, npc), f);
        Check("c3 R1 set free: Abelard's trade: 178 (..., hasJob(0) as 1 or 0) on the pollen at status 1; the trade " +
              "alone (status 2) and the status alone (no match) fail",
              "ProgressEvent(178,0,0,0,0,0,0,0)|ProgressEvent(178,0,0,0,0,0,0,1)|null|null|null",
              $"{Trade(QC.Zone.Selbina, QC.Npc.Selbina.Abelard, F(1, true))}|" +
              $"{Trade(QC.Zone.Selbina, QC.Npc.Selbina.Abelard, F(1, true, subJob: true))}|" +
              $"{Trade(QC.Zone.Selbina, QC.Npc.Selbina.Abelard, F(2, true))}|" +
              $"{Trade(QC.Zone.Selbina, QC.Npc.Selbina.Abelard, F(1, false))}|" +
              $"{Trade(QC.Zone.Selbina, QC.Npc.Selbina.Abelard, F(0, true))}");
        Check("c3 R1 set free: Ekokoko's trade: 370 (..., hasJob(0) as 1 or 0) on the dewdrops at status 2; " +
              "the trade alone (status 1) and the status alone fail",
              "ProgressEvent(370,0,0,0,0,0,0,0)|ProgressEvent(370,0,0,0,0,0,0,1)|null|null",
              $"{Trade(QC.Zone.Mhaura, QC.Npc.Mhaura.Ekokoko, F(2, true))}|" +
              $"{Trade(QC.Zone.Mhaura, QC.Npc.Mhaura.Ekokoko, F(2, true, subJob: true))}|" +
              $"{Trade(QC.Zone.Mhaura, QC.Npc.Mhaura.Ekokoko, F(1, true))}|" +
              $"{Trade(QC.Zone.Mhaura, QC.Npc.Mhaura.Ekokoko, F(2, false))}");
        // the item each trade matches: the fake answers TradeResult, so the items are read from the live match's own
        // arguments through a recording fake
        var probe = new MatchProbe { ThisMission = (MissionLog.RoV, sf) };
        probe.CurrentMissions[rov] = sf;
        probe.MissionStatuses[rov] = 1;
        C2MHandler(d, 0, trade, QC.Zone.Selbina, QC.Npc.Selbina.Abelard).Reply(probe);
        probe.MissionStatuses[rov] = 2;
        C2MHandler(d, 0, trade, QC.Zone.Mhaura, QC.Npc.Mhaura.Ekokoko).Reply(probe);
        Check("c3 R1 set free: the trades match three Clumps of Bee Pollen (9082) and three Mandragora Dewdrops (9083)",
              "9082x3|9083x3", string.Join("|", probe.Matched));
        Check("c3 R1 set free: the talks: Abelard 181 and Ekokoko 373, each an importantOnce event",
              "Event(181):importantOnce()|Event(373):importantOnce()",
              $"{C2MReply(C2MHandler(d, 0, trig, QC.Zone.Selbina, QC.Npc.Selbina.Abelard), F(1, false))}|" +
              $"{C2MReply(C2MHandler(d, 0, trig, QC.Zone.Mhaura, QC.Npc.Mhaura.Ekokoko), F(2, false))}");
        string Finish(ushort zone, int csid, Fake f) => C2MRun(C2MHandler(d, 0, fin, zone, id: csid), f);
        string done(int status) => $"Trade.Complete(),Mission.Complete(),Player.SetMissionStatus({rov},{status})";
        Check("c3 R1 set free: 178's finish: no support job: the letter, the trade, the completion, the status back; " +
              "the support job: the voucher instead; no room for it: nothing more",
              $"Player.GiveKeyItem({QC.KeyItem.GilgameshsIntroductoryLetter}),{done(1)}|" +
              $"Player.GiveItem({QC.Item.CopperAmanVoucher}),{done(1)}|" +
              $"Player.GiveItem({QC.Item.CopperAmanVoucher})",
              $"{Finish(QC.Zone.Selbina, 178, F(1, true))}|" +
              $"{Finish(QC.Zone.Selbina, 178, F(1, true, subJob: true))}|" +
              $"{Finish(QC.Zone.Selbina, 178, F(1, true, subJob: true, gives: false))}");
        Check("c3 R1 set free: 370's finish: the same, the status read before the completion (2 kept)",
              $"Player.GiveKeyItem({QC.KeyItem.GilgameshsIntroductoryLetter}),{done(2)}|" +
              $"Player.GiveItem({QC.Item.CopperAmanVoucher}),{done(2)}|" +
              $"Player.GiveItem({QC.Item.CopperAmanVoucher})",
              $"{Finish(QC.Zone.Mhaura, 370, F(2, true))}|" +
              $"{Finish(QC.Zone.Mhaura, 370, F(2, true, subJob: true))}|" +
              $"{Finish(QC.Zone.Mhaura, 370, F(2, true, subJob: true, gives: false))}");
    }

    // a fake that records the items each trade match asks for
    sealed class MatchProbe : QuestContextFake
    {
        public readonly System.Collections.Generic.List<string> Matched = new System.Collections.Generic.List<string>();
        public override bool Matches(params (int Item, int Qty)[] items)
        {
            Matched.Add(string.Join(",", items.Select(i => $"{i.Item}x{i.Qty}")));
            return true;
        }
    }

    // 1-5 The Beginning's Selbina and Mhaura arms; 1-6 Flames of Prayer's rank; 1-13 What Lies Beyond's wasBlocked
    static void RunC3R1Norg()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        var trig = QuestHandlerKind.OnTrigger;
        int tb = QC.Mission.Rov.TheBeginning;
        var tbDef = new R.TheBeginning().Compile();
        string Npc(ushort zone, string npc, int status) =>
            C2MReply(C2MHandler(tbDef, 0, trig, zone, npc), C3R1Fake(tb, tb, status));
        Check("c3 R1 the beginning: Pacomart's progress event 179 at status 1 only; Tonasav's 371 at status 2 only",
              "null|ProgressEvent(179)|null|null||null|null|ProgressEvent(371)|null",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => Npc(QC.Zone.Selbina, QC.Npc.Selbina.Pacomart, s))) +
              "||" +
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => Npc(QC.Zone.Mhaura, QC.Npc.Mhaura.Tonasav, s))));
        string TbFinish(ushort zone, int csid, int option) =>
            C2MRun(C2MHandler(tbDef, 0, fin, zone, id: csid), C3R1Fake(tb, tb, 0, option));
        const string norg = "Player.SetPos(0,0,0,0,252)";
        Check("c3 R1 the beginning: 179's and 371's finish on option 1 set the char down at (0, 0, 0, 0) in Norg; " +
              "options 0 and 2 nothing",
              $"|{norg}||" + $"|{norg}|",
              string.Join("|", new[] { 0, 1, 2 }.Select(o => TbFinish(QC.Zone.Selbina, 179, o))) + "|" +
              string.Join("|", new[] { 0, 1, 2 }.Select(o => TbFinish(QC.Zone.Mhaura, 371, o))));
        Check("c3 R1 the beginning: 276's finish completes, on any option",
              "Mission.Complete()|Mission.Complete()",
              $"{TbFinish(QC.Zone.Norg, 276, 0)}|{TbFinish(QC.Zone.Norg, 276, 1)}");

        int fp = QC.Mission.Rov.FlamesOfPrayer;
        var fpDef = new R.FlamesOfPrayer().Compile();
        string Flames(int nation, int rank, int otherRank)
        {
            var f = C3R1Fake(fp, fp);
            f.NationId = nation;
            f.Ranks[nation] = rank;
            f.Ranks[(nation + 1) % 3] = otherRank;
            return C2MReply(C2MHandler(fpDef, 0, trig, QC.Zone.Norg, QC.Npc.Norg._700), f);
        }
        Check("c3 R1 flames of prayer: _700: 277 at priority 1005, option 7 the own nation's rank 3 or more (2: 0, " +
              "3: 1, 10: 1; another nation's rank 3 does not count)",
              "Event(277,{[7]=0}):setPriority(1005)|Event(277,{[7]=1}):setPriority(1005)|" +
              "Event(277,{[7]=1}):setPriority(1005)|Event(277,{[7]=0}):setPriority(1005)",
              $"{Flames(1, 2, 1)}|{Flames(1, 3, 1)}|{Flames(2, 10, 1)}|{Flames(0, 2, 3)}");
        Check("c3 R1 flames of prayer: 277's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(fpDef, 0, fin, QC.Zone.Norg, id: 277), C3R1Fake(fp, fp, 0, 3)));

        int wlb = QC.Mission.Rov.WhatLiesBeyond;
        var wlbDef = new R.WhatLiesBeyond().Compile();
        string Door(int blocked)
        {
            var f = C3R1Fake(wlb, wlb);
            f.MissionVars[$"{QC.MissionLog.Rov}/{wlb}/wasBlocked"] = blocked;
            return C2MReply(C2MHandler(wlbDef, 0, trig, QC.Zone.Norg, QC.Npc.Norg._700), f);
        }
        Check("c3 R1 what lies beyond: _700: the progress event 278 at priority 1005, option 5 the wasBlocked var " +
              "(Mission[13][30]wasBlocked: 0, 1, 2)",
              "ProgressEvent(278,{[5]=0}):setPriority(1005)|ProgressEvent(278,{[5]=1}):setPriority(1005)|" +
              "ProgressEvent(278,{[5]=2}):setPriority(1005)",
              $"{Door(0)}|{Door(1)}|{Door(2)}");
        Check("c3 R1 what lies beyond: the var is the mission's own, Mission[13][30]wasBlocked (A Land After Time " +
              "sets that char var)",
              "13 30", $"{QC.MissionLog.Rov} {wlb}");
        Check("c3 R1 what lies beyond: 278's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(wlbDef, 0, fin, QC.Zone.Norg, id: 278), C3R1Fake(wlb, wlb, 0, 2)));
    }

    // 1-7 The Path Untraveled: each telepoint with isLionGhost both ways; each finish
    static void RunC3R1Telepoints()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        var trig = QuestHandlerKind.OnTrigger;
        int zil = QC.MissionLog.Zilart, nexus = QC.Mission.Zilart.TheCelestialNexus;
        int pu = QC.Mission.Rov.ThePathUntraveled;
        var d = new R.ThePathUntraveled().Compile();
        (ushort Zone, string Npc, int Csid)[] tps =
        {
            (QC.Zone.KonschtatHighlands, QC.Npc.KonschtatHighlands.ShatteredTelepoint, 3),
            (QC.Zone.LaTheinePlateau, QC.Npc.LaTheinePlateau.ShatteredTelepoint, 14),
            (QC.Zone.TahrongiCanyon, QC.Npc.TahrongiCanyon.ShatteredTelepoint, 41),
        };
        string Tp((ushort Zone, string Npc, int Csid) t, bool ghost)
        {
            var f = C3R1Fake(pu, pu);
            f.Zone = t.Zone;
            if (ghost) f.CompletedMissions.Add($"{zil}/{nexus}");
            return C2MReply(C2MHandler(d, 0, trig, t.Zone, t.Npc), f);
        }
        Check("c3 R1 the path untraveled: Konschtat 3, La Theine 14, Tahrongi 41 at priority 1005, option 0 the " +
              "zone id (retail), option 7 isLionGhost (The Celestial Nexus completed: 1; not: 0)",
              string.Join("|", tps.Select(t =>
                  $"Event({t.Csid},{{[0]={t.Zone},[7]=0}}):setPriority(1005)/" +
                  $"Event({t.Csid},{{[0]={t.Zone},[7]=1}}):setPriority(1005)")),
              string.Join("|", tps.Select(t => $"{Tp(t, false)}/{Tp(t, true)}")));
        Check("c3 R1 the path untraveled: isLionGhost reads Zilart's The Celestial Nexus (28), log 3",
              "3 28", $"{zil} {nexus}");
        Check("c3 R1 the path untraveled: each finish completes, on any option",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()",
              string.Join("|", tps.Select(t =>
                  C2MRun(C2MHandler(d, 0, fin, t.Zone, id: t.Csid), C3R1Fake(pu, pu, 0, 5)))));
    }

    // 1-8 At Heaven's Door, 1-9 The Lion's Roar, 1-10 Eddies of Despair (I)
    static void RunC3R1Qufim()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        var trig = QuestHandlerKind.OnTrigger;
        var zin = QuestHandlerKind.OnZoneIn;
        var upd = QuestHandlerKind.OnEventUpdate;
        int zil = QC.MissionLog.Zilart, nexus = QC.Mission.Zilart.TheCelestialNexus;
        Fake G(int mission, bool ghost, int option = 0)
        {
            var f = C3R1Fake(mission, mission, 0, option);
            f.Zone = QC.Zone.QufimIsland;
            if (ghost) f.CompletedMissions.Add($"{zil}/{nexus}");
            return f;
        }

        int hd = QC.Mission.Rov.AtTheHeavensDoor;
        var hdDef = new R.AtTheHeavensDoor().Compile();
        string Conf(MissionScriptDefinition d, int mission, bool ghost) =>
            C2MReply(C2MHandler(d, 0, trig, QC.Zone.QufimIsland, QC.Npc.QufimIsland.UndulatingConfluence),
                     G(mission, ghost));
        Check("c3 R1 at heaven's door: the Undulating Confluence: 63 at priority 1005, option 0 the zone id (126, " +
              "retail), option 7 isLionGhost (0, 1); 63's finish completes",
              "Event(63,{[0]=126,[7]=0}):setPriority(1005)|Event(63,{[0]=126,[7]=1}):setPriority(1005)|" +
              "Mission.Complete()",
              $"{Conf(hdDef, hd, false)}|{Conf(hdDef, hd, true)}|" +
              C2MRun(C2MHandler(hdDef, 0, fin, QC.Zone.QufimIsland, id: 63), G(hd, false, 2)));

        int lr = QC.Mission.Rov.TheLionsRoar;
        var lrDef = new R.TheLionsRoar().Compile();
        string Pop(bool pops)
        {
            var f = G(lr, false);
            f.PopResult = pops;
            string reply = C2MReply(C2MHandler(lrDef, 0, trig, QC.Zone.QufimIsland,
                                               QC.Npc.QufimIsland.UndulatingConfluence), f);
            return $"{string.Join(",", f.Calls)} {reply}";
        }
        Check("c3 R1 the lion's roar: the pop (Ophiotaurus, one id, hide 0, the claim, look): SENSE_OF_FOREBODING; " +
              "no pop: WAIT_A_BIT_LONGER",
              "Player.PopFromQmSeries(OPHIOTAURUS,1,0,True,True) MessageSpecial(126:SENSE_OF_FOREBODING)|" +
              "Player.PopFromQmSeries(OPHIOTAURUS,1,0,True,True) MessageSpecial(126:WAIT_A_BIT_LONGER)",
              $"{Pop(true)}|{Pop(false)}");
        var death = C2MHandler(lrDef, 0, QuestHandlerKind.OnMobDeath, QC.Zone.QufimIsland,
                               QC.Npc.QufimIsland.Ophiotaurus);
        Check("c3 R1 the lion's roar: Ophiotaurus' death completes the mission",
              "Mission.Complete()", C2MRun(death, G(lr, false)));

        int ed = QC.Mission.Rov.EddiesOfDespairI;
        var edDef = new R.EddiesOfDespairI().Compile();
        Check("c3 R1 eddies of despair: the Undulating Confluence: 64 at priority 1005, option 0 the zone id (126, " +
              "retail), option 7 isLionGhost (0, 1); 64's finish teleports to ESCHA_ZITAH (64) on any option",
              "Event(64,{[0]=126,[7]=0}):setPriority(1005)|Event(64,{[0]=126,[7]=1}):setPriority(1005)|" +
              "Player.TeleportTo(64)|" +
              "Player.TeleportTo(64)",
              $"{Conf(edDef, ed, false)}|{Conf(edDef, ed, true)}|" +
              $"{C2MRun(C2MHandler(edDef, 0, fin, QC.Zone.QufimIsland, id: 64), G(ed, false, 0))}|" +
              C2MRun(C2MHandler(edDef, 0, fin, QC.Zone.QufimIsland, id: 64), G(ed, false, 1)));
        var zoneIn = C2MHandler(edDef, 0, zin, QC.Zone.EschaZitah).Reply(G(ed, false));
        Check("c3 R1 eddies of despair: Escha - Zi'Tah's zone-in plays 1 (a plain event; the bridge returns 1)",
              "Event(1)/1",
              $"{QuestContextFake.Describe(zoneIn)}/{QuestContextFake.DescribeZoneIn(zoneIn)}");
        string Update(bool ghost, int option) =>
            C2MRun(C2MHandler(edDef, 0, upd, QC.Zone.EschaZitah, id: 1), G(ed, ghost, option));
        Check("c3 R1 eddies of despair: 1's update on option 1 answers (0, 0, 0, 0, 0, 0, 0, isLionGhost as 2 or 0); " +
              "options 0 and 2 nothing",
              "Player.UpdateEvent(0,0,0,0,0,0,0,0)|Player.UpdateEvent(0,0,0,0,0,0,0,2)|||",
              $"{Update(false, 1)}|{Update(true, 1)}|{Update(false, 0)}|{Update(true, 0)}|{Update(true, 2)}");
        Check("c3 R1 eddies of despair: 1's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(edDef, 0, fin, QC.Zone.EschaZitah, id: 1), G(ed, false, 4)));
        Check("c3 R1 eddies of despair: ESCHA_ZITAH is teleport 64 (globals/teleports.lua), Escha - Zi'Tah zone 288",
              "288", $"{QC.Zone.EschaZitah}");
    }

    // 1-11 A Land After Time: each telepoint's arms
    static void RunC3R1LandAfterTime()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        var trig = QuestHandlerKind.OnTrigger;
        int zil = QC.MissionLog.Zilart, nexus = QC.Mission.Zilart.TheCelestialNexus, rov = QC.MissionLog.Rov;
        int al = QC.Mission.Rov.ALandAfterTime;
        var d = new R.ALandAfterTime().Compile();
        (ushort Zone, string Npc, int Csid)[] tps =
        {
            (QC.Zone.KonschtatHighlands, QC.Npc.KonschtatHighlands.ShatteredTelepoint, 4),
            (QC.Zone.LaTheinePlateau, QC.Npc.LaTheinePlateau.ShatteredTelepoint, 15),
            (QC.Zone.TahrongiCanyon, QC.Npc.TahrongiCanyon.ShatteredTelepoint, 42),
        };
        Fake F(ushort zone, int rank, bool ghost, int seen = 0, bool completes = true)
        {
            var f = C3R1Fake(al, al);
            f.Zone = zone;
            f.NationId = 1;
            f.Ranks[1] = rank;
            f.Ranks[0] = 10;
            if (ghost) f.CompletedMissions.Add($"{zil}/{nexus}");
            f.MissionVars[$"{rov}/{al}/hasSeenEvent"] = seen;
            f.CompleteResult = completes;
            return f;
        }
        string Tp((ushort Zone, string Npc, int Csid) t, Fake f)
        {
            string reply = C2MReply(C2MHandler(d, 0, trig, t.Zone, t.Npc), f);
            return $"{string.Join(",", f.Calls)} {reply}";
        }
        string blocked = "Player.SetCharVar(Mission[13][30]wasBlocked,1,0)";
        foreach (var t in tps)
        {
            string Ev(int rank6, int ghost) =>
                $"Event({t.Csid},{t.Zone},0,0,0,0,0,{rank6},{ghost}):setPriority(1005)";
            Check($"c3 R1 a land after time {t.Zone}: hasSeenEvent 0: {t.Csid} (zone, ..., rank 6 or more, " +
                  "isLionGhost) at priority 1005; rank under 6 (5) sets wasBlocked 1, rank 6 not; the own nation's " +
                  "rank only",
                  $"{blocked} {Ev(0, 0)}| {Ev(1, 0)}|{blocked} {Ev(0, 1)}| {Ev(1, 1)}",
                  $"{Tp(t, F(t.Zone, 5, false))}|{Tp(t, F(t.Zone, 6, false))}|{Tp(t, F(t.Zone, 5, true))}|" +
                  $"{Tp(t, F(t.Zone, 6, true))}");
            Check($"c3 R1 a land after time {t.Zone}: hasSeenEvent 1 (and 2): the completion, then noAction, " +
                  "whatever it answers",
                  "Mission.Complete() NoAction()|Mission.Complete() NoAction()|Mission.Complete() NoAction()",
                  $"{Tp(t, F(t.Zone, 6, false, 1))}|{Tp(t, F(t.Zone, 6, false, 1, completes: false))}|" +
                  $"{Tp(t, F(t.Zone, 5, false, 2))}");
            Check($"c3 R1 a land after time {t.Zone}: {t.Csid}'s finish completes; when that fails, hasSeenEvent 1",
                  "Mission.Complete()|Mission.Complete(),Mission.SetVar(hasSeenEvent,1)",
                  $"{C2MRun(C2MHandler(d, 0, fin, t.Zone, id: t.Csid), F(t.Zone, 6, false))}|" +
                  C2MRun(C2MHandler(d, 0, fin, t.Zone, id: t.Csid), F(t.Zone, 6, false, completes: false)));
        }
    }

    // 1-12 Fate's Call: the check's parts; the ten zones
    static void RunC3R1FatesCall()
    {
        int fc = QC.Mission.Rov.FatesCall;
        var d = new R.FatesCall().Compile();
        bool M(int current, int nation, int rank, int nationMission, int nationStatus)
        {
            var f = C3R1Fake(fc, current);
            f.NationId = nation;
            f.Ranks[nation] = rank;
            f.Ranks[(nation + 1) % 3] = 10;
            f.CurrentMissions[nation] = nationMission;
            f.MissionStatuses[nation] = nationStatus;
            f.CurrentMissions[(nation + 1) % 3] = 15;
            f.MissionStatuses[(nation + 1) % 3] = 9;
            return d.States[0].IsMissionMatch(f);
        }
        const int sl = 15, magicite = 13;
        Check("c3 R1 fate's call: rank 6 alone holds; rank 5 alone fails; rank 5 with The Shadow Lord at status 4 " +
              "holds, at 3 fails; Magicite at 4 fails; another nation's rank and Shadow Lord do not count; not " +
              "current fails",
              "True False True False False False True False",
              $"{M(fc, 0, 6, magicite, 0)} {M(fc, 0, 5, magicite, 0)} {M(fc, 1, 5, sl, 4)} {M(fc, 1, 5, sl, 3)} " +
              $"{M(fc, 2, 5, magicite, 4)} {M(fc, 2, 1, 0, 0)} {M(fc, 0, 2, sl, 9)} " +
              $"{M(QC.Mission.Rov.WhatLiesBeyond, 0, 6, sl, 4)}");
        Check("c3 R1 fate's call: Magicite 13 and SHADOW_LORD 15 (The Shadow Lord, Xarcabard Land of Truths, " +
              "The Shadow Awaits) are San d'Oria's, Bastok's and Windurst's ids",
              "13 15 13 15 13 15",
              $"{QC.Mission.Sandoria.Magicite} {QC.Mission.Sandoria.TheShadowLord} {QC.Mission.Bastok.Magicite} " +
              $"{QC.Mission.Bastok.XarcabardLandOfTruths} {QC.Mission.Windurst.Magicite} " +
              $"{QC.Mission.Windurst.TheShadowAwaits}");
        var zones = d.States[0].Handlers.Where(h => h.Kind == QuestHandlerKind.OnZoneIn).Select(h => h.Zone).ToArray();
        Check("c3 R1 fate's call: the zone-ins are Rhapsodies of Vana'diel's ten entry zones, in its order " +
              "(the Lua's rovEntryZones: Bastok Markets to Windurst Woods, by name)",
              "235 234 231 236 232 240 230 239 238 241",
              string.Join(" ", zones));
        Check("c3 R1 fate's call: the same ten as RoV 1-1's zone-ins (one list, RhapsodiesOfVanadiel.RovEntryZones)",
              string.Join(" ", new R.RhapsodiesOfVanadiel().Compile().States.SelectMany(s => s.Handlers)
                  .Where(h => h.Kind == QuestHandlerKind.OnZoneIn).Select(h => h.Zone).Distinct()),
              string.Join(" ", zones));
        Check("c3 R1 fate's call: each zone's reply 30036 (a plain event, the bridge returns 30036), each finish " +
              "completes",
              string.Join(" ", zones.Select(_ => "Event(30036)/30036/Mission.Complete()")),
              string.Join(" ", zones.Select(z =>
              {
                  var f = C3R1Fake(fc, fc);
                  var r = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, z).Reply(f);
                  string run = C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, z, id: 30036), f);
                  return $"{QuestContextFake.Describe(r)}/{QuestContextFake.DescribeZoneIn(r)}/{run}";
              })));
    }

    // 1-14 The Ties that Bind, 1-15 Impurity: the finishes
    static void RunC3R1Last()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        int tie = QC.Mission.Rov.TheTiesThatBind, imp = QC.Mission.Rov.Impurity;
        Check("c3 R1 the ties that bind, impurity: 34's and 212's finish complete, on any option",
              "Mission.Complete()|Mission.Complete()",
              $"{C2MRun(C2MHandler(new R.TheTiesThatBind().Compile(), 0, fin, QC.Zone.SeaSerpentGrotto, id: 34),
                        C3R1Fake(tie, tie, 0, 3))}|" +
              C2MRun(C2MHandler(new R.Impurity().Compile(), 0, fin, QC.Zone.YuhtungaJungle, id: 212),
                     C3R1Fake(imp, imp, 0, 3)));
    }
}
