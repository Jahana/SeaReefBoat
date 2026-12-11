using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.QuestContent;
using XI.Quests.Authoring;

// m3-finish-guard (RD1 M3): a finish marked to run as its event starts (QuestReply.FinishingAtStart) runs before the
// event packet exists, so an update, a string update or a release of its event it asks for is refused, with a script
// error line (ZoneHost.RefusedInEarlyFinish), and the event is still sent and ended as usual. A probe quest at Samia
// (Bastok Markets): a Copper Ore traded starts 902, marked; its finish calls what the char's local var EFG names (1
// updateEvent through the C# player facet, 2 updateEventString, 3 release, 4 a messageName, 0 nothing). The
// messageName (m3-batallia6): its 0x027 is held with the 0x02A / 0x036 to the event's 0x05B, sent before the 0x052
internal static partial class Program
{
    private static void RunEarlyFinishGuard()
    {
        Console.WriteLine("m3-finish-guard: an early finish's update / release refused");
        uint id = CharIds[0];
        zone.TestQuestScripts.Add(new EfgQuest());
        Lua("InteractionGlobal.reload(true)");
        Cleanup(db, id);
        Fixture(id, Zone.BastokMarkets, -296.0f, -16.0f, -157.0f, 0, (Item.ChunkOfCopperOre, 5));
        Login();
        // the refusal lines these checks make on purpose, dropped at the end (the closing check reads the rest)
        var made = new List<string>();
        try
        {
            // the ore traded with EFG set: the finishes run (before and after the event's end), whether the event
            // packet went out, an update / string update / release before it, the event open after the trade, the
            // lines logged, and an update while the event plays (the finish over, the flag cleared): sent, no line
            string Run(int efg)
            {
                Lua($"player:setLocalVar('EFG', {efg})");
                EfgQuest.Finishes = 0;
                int mark = log.Count;
                uint samia = NpcId("Samia");
                Near(samia);
                TradeItems(samia, (Item.ChunkOfCopperOre, 1));
                var sent = s.PacketList.Select(Opcode).ToList();
                int ev = sent.FindIndex(o => o is 0x032 or 0x033 or 0x034);
                bool early = sent.Take(ev < 0 ? sent.Count : ev).Any(o => o is 0x052 or 0x05C or 0x05D);
                bool open = c.IsInEvent && c.CurrentEvent.EventId == EfgQuest.Event;
                int atStart = EfgQuest.Finishes;
                var lines = log.Skip(mark).Where(IsEfgLine).ToList();
                Collect();
                int playing = log.Count;
                Lua("player:updateEvent(5)");
                bool update = s.PacketList.Any(p => Opcode(p) == 0x05C) && !log.Skip(playing).Any(IsEfgLine);
                made.AddRange(log.Skip(mark).Where(IsEfgLine));
                Finish();
                return $"{atStart}/{EfgQuest.Finishes}|{ev >= 0}|{early}|{open}|{update}|{string.Join(";", lines)}";
            }
            static string Refused(string call) =>
                $"lua: {call}: event {EfgQuest.Event}'s finish runs as the event starts (RD1 M3), before its event packet: refused";
            Check("efg:a marked finish that asks nothing: run at the trade, not again; the event sent and open",
                  "1/1|True|False|True|True|", Run(0));
            Check("efg:its updateEvent (the C# player facet): refused, the line; the event sent and open",
                  $"1/1|True|False|True|True|{Refused("updateEvent")}", Run(1));
            Check("efg:its updateEventString: refused, the line",
                  $"1/1|True|False|True|True|{Refused("updateEventString")}", Run(2));
            Check("efg:its release: refused, the line; the event still open, ended by its 0x05B",
                  $"1/1|True|False|True|True|{Refused("release")}", Run(3));
            // the finish's messageName: not sent with the event (the finish ran, the event open), sent at its 0x05B
            // before the 0x052
            string Held()
            {
                Lua("player:setLocalVar('EFG', 4)");
                EfgQuest.Finishes = 0;
                uint samia = NpcId("Samia");
                Near(samia);
                TradeItems(samia, (Item.ChunkOfCopperOre, 1));
                bool withEvent = s.PacketList.Any(p => Opcode(p) == 0x027);
                bool open = c.IsInEvent && c.CurrentEvent.EventId == EfgQuest.Event;
                Finish();
                var atEnd = s.PacketList.Select(Opcode).ToList();
                int name = atEnd.IndexOf(0x027), release = atEnd.IndexOf(0x052);
                return $"{EfgQuest.Finishes}|{open}|{withEvent}|{name >= 0}|{name >= 0 && name < release}";
            }
            Check("efg:its messageName (a 0x027): held to the event's 0x05B, sent before the 0x052",
                  "1|True|False|True|True", Held());
            Check("efg:after the trades: no event left open", "False", c.IsInEvent);
        }
        finally
        {
            Lua("player:setLocalVar('EFG', 0)");
            Logout();
            Cleanup(db, id);
            zone.TestQuestScripts.Clear();
            Lua("InteractionGlobal.reload(true)");
            foreach (var l in made) log.RemoveAll(x => x == l);
        }
    }

    private static bool IsEfgLine(string l) =>
        l.StartsWith("lua: ", StringComparison.Ordinal) && l.Contains($"event {EfgQuest.Event}'s finish", StringComparison.Ordinal);

    private sealed class EfgQuest : QuestScript
    {
        public const int Event = 902;
        public static int Finishes;

        public EfgQuest() : base(FixtureLog, FixtureConst) { }

        protected override void Build(QuestScriptBuilder b)
        {
            b.AnyState(when: q => q.Player.LocalVar("EFG") >= 0)
                .Npc(Zone.BastokMarkets, "Samia")
                .OnTrade(q => q.Trade.HasExactly(Item.ChunkOfCopperOre)
                    ? QuestReply.Event(Event).FinishingAtStart() : null)
                .OnEventFinish(Zone.BastokMarkets, Event, q =>
                {
                    Finishes++;
                    switch (q.Player.LocalVar("EFG"))
                    {
                        case 1: q.Player.UpdateEvent(1, 2); break;
                        case 2: Lua("player:updateEventString('efg')"); break;
                        case 3: Lua("player:release()"); break;
                        case 4: q.Text.MessageName(new ZoneText(q.Zone, "KEYITEM_OBTAINED"), 1); break;
                    }
                });
        }
    }
}
