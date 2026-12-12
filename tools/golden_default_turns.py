"""List golden-flow triggers that land on an NPC default's turn while the step comment expects the NPC's script.

An NPC with a DefaultActions entry (scripts/zones/<zone>/DefaultActions.lua) and a script whose onTrigger has a body
(npcs/<NPC>.lua, comments aside) alternates the two on each trigger: interaction_lookup.lua's onHandler plays the
highest-priority handler action (the default, unless a quest's or a mission's outranks it) when the char's
[Action][<NPC>][onTrigger]UseFallback local var is 0 and sets it to 1 (to 0 after a Progress-priority action, which
plays whatever the var), and runs the script otherwise, setting it to 0 (a script turn that starts no event and sends no
messageText falls back to the handler's next action, often the default; a showText does not count, so a script that only
shows a text is followed by the default's). Local vars clear on zoning (login, warp, rezone, zoneline, route), a flow's
`localvar [Action][<NPC>][onTrigger]UseFallback <n>` sets one, and trades take no part. On the default's turn the script
is never asked, so a step there checks nothing of the script's (a quest's or a mission's check holds there: their
handler is asked first). A flow puts a default turn before such a check (see the Too Many Chefs and Indomitable Spirit
flows).

The scan follows that alternation through each flow, per char (the bob:/dan: prefixes) and NPC, and checks it against
the trace: on a predicted default turn an event default must play its event, and a message default no event and its
message (0x036; a constant plus an offset, such as HALVER_OFFSET + 1092, resolved through the zone's IDs.lua). When the
trace disagrees (a handler above the default took the trigger, such as a mission's), it stops following that NPC in the
rest of that flow (a zone-in included, a localvar step aside) and lists the step under "not followed". It lists a
default turn as a step to look at when its comment names other events and not the default, or when its comment names
neither the default (the word "default", the event id, the message constant or its id, or "text" / "message") nor a
mission (whose handler outranks the default, so the check holds on either turn) and the char's next step (finishes and
waits aside) does not trigger the same NPC again (a pair: the next talk is the script's turn, in the same state). An NPC
is looked up in the zone the char is in, followed from the char lines (zone=; char <name> for a named char), warps,
zonelines and routes (a zone change an event makes goes unseen, so an NPC of the same name there is looked up in the old
zone). Known limits: a default turn whose comment names the default and still claims a script answer is not listed, and
an NPC is not followed past a handler's takeover (a Progress-priority action, such as a progressEvent or an
importantEvent's first play, leaves the var at 0, which the count does not model), so a later default turn of that NPC
in the rest of the flow (a zone-in included, until a localvar step) goes unseen.

usage: py -3 -I tools/golden_default_turns.py [csharp root]
"""
import glob
import os
import re
import struct
import sys

root = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
gold = os.path.join(root, "tests", "golden")

def zone_key(name):
    """A zone's folder name (Northern_San_dOria) and a flow's (NorthernSanDoria) as one key."""
    return re.sub(r"[^a-z0-9]", "", name.lower())


# (zone, NPC name) -> {"event": {ids}, "msg": {constant names}, "msgid": {ids}}, for NPCs whose script has an onTrigger
defaults, names = {}, set()
for f in glob.glob(os.path.join(root, "scripts", "zones", "*", "DefaultActions.lua")):
    zone = zone_key(os.path.basename(os.path.dirname(f)))
    text = open(f, encoding="utf-8", errors="replace").read()
    for m in re.finditer(r"\[\s*'([^']+)'\s*\]\s*=\s*\{\s*([a-zA-Z]+)\s*=\s*([^,}]+)", text):
        script = os.path.join(os.path.dirname(f), "npcs", m.group(1) + ".lua")
        if not os.path.exists(script):
            continue
        body = re.search(r"entity\.onTrigger\s*=\s*function\s*\([^)]*\)(.*?)\nend",
                         open(script, encoding="utf-8", errors="replace").read(), re.S)
        if not body or not re.sub(r"--[^\n]*", "", body.group(1)).strip():
            continue
        d = defaults.setdefault((zone, m.group(1)), {"event": set(), "msg": set(), "msgid": set()})
        names.add(m.group(1))
        value = m.group(3).strip()
        if m.group(2) == "event" and value.isdigit():
            d["event"].add(int(value))
        else:
            mm = re.match(r"(?:\w+\.)*(\w+)\s*(?:\+\s*(\d+))?$", value)
            name, offset = (mm.group(1), int(mm.group(2) or 0)) if mm else (value.split(".")[-1], 0)
            d["msg"].add(f"{name} + {offset}" if offset else name)
            ids = os.path.join(os.path.dirname(f), "IDs.lua")
            if os.path.exists(ids):
                for n in re.findall(r"\b" + re.escape(name) + r"\s*=\s*(\d+)", open(ids, encoding="utf-8", errors="replace").read()):
                    d["msgid"].add(int(n) + offset)

# packets.store: hash -> event id (0x032 cs at 12, 0x034 cs at 44), hash -> message id (0x036, at 10)
events, messages = {}, {}
with open(os.path.join(gold, "packets.store"), encoding="utf-8", errors="replace") as f:
    for line in f:
        if len(line) < 22 or line[17:21] not in ("032:", "034:", "036:"):
            continue
        h, rest = line[:16], line[17:].strip()
        op, hx = rest.split(":", 1)
        try:
            b = bytes.fromhex(hx.replace("<CHARID>", "00000000"))
        except ValueError:
            continue
        if op == "032" and len(b) >= 14:
            events[h] = struct.unpack_from("<H", b, 12)[0]
        elif op == "034" and len(b) >= 46:
            events[h] = struct.unpack_from("<H", b, 44)[0]
        elif op == "036" and len(b) >= 12:
            messages[h] = struct.unpack_from("<H", b, 10)[0] & 0x7FFF

ZONING = {"login", "warp", "rezone", "zoneline", "route"}
STEP = re.compile(r"^(?:(\w+):\s+)?(\S+)\s*(\S*)")
TRIGGER = re.compile(r"(?:\w+:\s+)?trigger\s+(\S+)")


# numbers that are no event: a status, var, level, rank, page or option, a mission number (9-2), a comparison
NOT_EVENT = re.compile(r"(?i)(?:status|var|level|lv|prog|rank|page|option|<|>|=)\s*\d+|\d+\s*(?:<|>|=)|\d+-\d+")


def names_default(comment, d):
    c = comment.lower()
    if "default" in c or "text" in c or "message" in c:
        return True
    if {int(n) for n in re.findall(r"\d+", comment)} & (d["event"] | d["msgid"]):
        return True
    return any(name in comment for name in d["msg"])


def names_other(comment, d):
    """The comment names events (two to five digits), and not the default."""
    return bool(re.findall(r"\b\d{2,5}\b", NOT_EVENT.sub("", comment))) and not names_default(comment, d)


def expects_script(comment, d):
    """False when the comment names the default, or checks a mission (a mission's handler outranks the default)."""
    return not names_default(comment, d) and "mission" not in comment.lower()


def script_turn_next(lines, ln, who, npc):
    """The next step of this char after line ln (finishes and waits aside) triggers the same NPC: a pair whose second
    talk is the script's turn, in the same state."""
    for l in lines[ln:]:
        body = l.partition("#")[0].strip()
        m = STEP.match(body)
        if not body or not m or (m.group(1) or "") != who:
            continue
        if m.group(2) in ("finish", "finish-if-event", "wait", "tick"):
            continue
        return m.group(2) == "trigger" and m.group(3) == npc
    return False


look, lost_at, flows, turns = [], [], 0, 0
for flow in sorted(glob.glob(os.path.join(gold, "flows", "*.flow"))):
    key = os.path.basename(flow)[:-5]
    trace = os.path.join(gold, key + ".trace")
    if not os.path.exists(trace):
        continue
    lines = open(flow, encoding="utf-8", errors="replace").read().split("\n")
    if not any((m := TRIGGER.match(l)) and m.group(1) in names for l in lines):
        continue
    flows += 1
    steps, cur = [], None  # trace trigger steps in order: [char prefix, npc, [event ids], [message ids]]
    for l in open(trace, encoding="utf-8", errors="replace"):
        if l.startswith("step "):
            m = re.match(r"step (?:(\w+):\s+)?trigger (\S+)", l)
            cur = [m.group(1) or "", m.group(2), [], []] if m else None
            if cur:
                steps.append(cur)
        elif cur is not None:
            m = re.match(r"\s+03[246] @([0-9a-f]{16})", l)
            if m and m.group(1) in events:
                cur[2].append(events[m.group(1)])
            elif m and m.group(1) in messages:
                cur[3].append(messages[m.group(1)])
    var, lost, i, zone = {}, set(), 0, {}
    for ln, l in enumerate(lines, 1):
        body, _, comment = l.partition("#")
        m = STEP.match(body.strip())
        if not body.strip() or not m:
            continue
        who, verb, npc = m.group(1) or "", m.group(2), m.group(3)
        args = re.sub(r"^\w+:\s+", "", body.strip()).split()[1:]
        if verb == "char":  # char [<name>] zone=<zone> ...: a named char's line sets that char's zone
            z = re.search(r"\bzone=(\S+)", body)
            zone[args[0] if args and "=" not in args[0] else who] = zone_key(z.group(1)) if z else None
        elif verb == "warp" and len(args) >= 2:  # warp <x,y,z> <zone> [open | option=<n> | ...]
            zone[who] = zone_key(args[1])
        elif verb in ("zoneline", "route") and args:  # zoneline <zone>; route <zone> <zone> ...: the last
            zone[who] = zone_key(args[-1] if verb == "route" else args[0])
        elif verb == "localvar":
            v = re.search(r"\[Action\]\[([^\]]+)\]\[onTrigger\]UseFallback\s+(\d+)", body)
            if v:
                var[(who, v.group(1))] = int(v.group(2))
                lost.discard((who, v.group(1)))
            continue
        if verb in ZONING:
            for k in [k for k in var if k[0] == who]:
                del var[k]
            continue
        if verb != "trigger":
            continue
        if i >= len(steps) or steps[i][:2] != [who, npc]:
            lost_at.append(f"{key}:{ln} the flow's triggers and the trace's differ here; flow skipped")
            break
        evs = steps[i][2]
        i += 1
        k, dk = (who, npc), (zone.get(who), npc)
        if dk not in defaults or k in lost:
            continue
        if var.get(k, 0) == 1:
            var[k] = 0  # the script's turn
            continue
        var[k] = 1  # the default's turn
        turns += 1
        d = defaults[dk]
        played, said = (evs[0] if evs else None), steps[i - 1][3]
        if (d["event"] and played not in d["event"]) or (
            not d["event"] and (played is not None or (d["msgid"] and not d["msgid"] & set(said)))
        ):
            lost.add(k)
            lost_at.append(f"{key}:{ln} {npc}: the default's turn by the count, but the trace plays "
                           f"{played if played is not None else 'no event' if d['event'] else 'messages ' + str(said)}")
            continue
        if names_other(comment, d) or (expects_script(comment, d) and not script_turn_next(lines, ln, who, npc)):
            kind = ", ".join(map(str, sorted(d["event"]))) or ", ".join(sorted(d["msg"]))
            look.append(f"{key}:{ln} {(who + ': ') if who else ''}{npc} (default {kind}): {comment.strip()[:100]}")

print(f"== the default's turn, the comment expecting the script ({len(look)})")
print("\n".join(look))
print(f"== not followed ({len(lost_at)})")
print("\n".join(lost_at))
print(f"-- {flows} flows, {turns} default turns by the count ({len(lost_at)} of them not followed)")
