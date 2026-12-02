"""Decode the campaign map (S2C 0x071 INFLUENCE::CAMPAIGN, mode 2) in RetailTap captures.

The RetailTap reference library is a separate repo (H:/023-FFXI-server/retailtap); this only reads its captures
(captures/retailtap-<ts>.jsonl, one JSON packet a line: ts, dir, id, hex). Capture times are US Central local time,
not UTC, whatever meta.json's "Z" says. Run it with python -I.

  python -I tools/retailtap_campaign.py summary <captures dir>     every half's fields, by region (design R2-R13)
  python -I tools/retailtap_campaign.py order <captures dir>       what each C2S 0x05A gets back, and half 13's delay (R1)
  python -I tools/retailtap_campaign.py half <capture.jsonl> [n]   the n-th half of a capture decoded (default the last)
  python -I tools/retailtap_campaign.py seed <capture.jsonl>       the last pair as sql/ INSERT rows and CampaignMap's seeds
  python -I tools/retailtap_campaign.py hex <capture.jsonl>        the last pair's 204 bytes (the XI.Verify.Map fixture)

The layout is src/XI.Map/S2cInfluenceCampaign.cs's (the compiler oracle's): body = the bytes after the 4-byte header;
mode @0, Length @2 (0xC4), a byte retail sets to 1 @4, the zone offset @5 (0 or 13), allied notes @8, the controlled
areas word @12 (5 bits each), seven army words @16 (reconnaissance 4 bits, 14 unknown bits, morale 7, prosperity 7),
13 regions @44 of 12 bytes: word 1 (battle 1, owner 3 = army + 1, fortifications 10, resources 10, heroism 8), the
four influence bytes, word 2 (max fortifications 10, max resources 10, 12 flags whose top bit repeats the battle flag).
"""

import collections
import glob
import json
import os
import struct
import sys
from datetime import datetime

ZONES = [80, 81, 82, 83, 84, 85, 175, 87, 88, 89, 90, 91, 92, 171, 94, 95, 96, 97, 98, 99, 164, 136, 137, 138, 155, 156]
ARMIES = ["Sandoria", "Bastok", "Windurst", "Orcish", "Quadav", "Yagudo", "Kindred"]


def bits(w, pos, width):
    return (w >> pos) & ((1 << width) - 1)


def packets(path):
    with open(path, encoding="utf-8") as f:
        for line in f:
            try:
                p = json.loads(line)
            except ValueError:
                continue
            yield p


def raw(p):
    return bytes.fromhex(p["hex"].replace(" ", ""))


def is_campaign(p):
    if p.get("dir") != "S2C" or p.get("id") != "0x0071":
        return False
    b = raw(p)
    return len(b) > 4 and b[4] == 2


def decode(b):
    """A half (the whole packet, header included) as a dict."""
    d = b[4:]
    ca = struct.unpack_from("<I", d, 12)[0]
    armies = []
    for i in range(7):
        w = struct.unpack_from("<I", d, 16 + 4 * i)[0]
        armies.append(dict(recon=bits(w, 0, 4), unknown=bits(w, 4, 14), morale=bits(w, 18, 7), prosperity=bits(w, 25, 7)))
    regions = []
    for i in range(13):
        o = 44 + 12 * i
        r1 = struct.unpack_from("<I", d, o)[0]
        r2 = struct.unpack_from("<I", d, o + 8)[0]
        regions.append(dict(id=d[5] + i, battle=bits(r1, 0, 1), owner=bits(r1, 1, 3), fort=bits(r1, 4, 10),
                            res=bits(r1, 14, 10), hero=bits(r1, 24, 8), inf=tuple(d[o + 4:o + 8]),
                            maxfort=bits(r2, 0, 10), maxres=bits(r2, 10, 10), flags=bits(r2, 20, 12)))
    return dict(pad05=d[1], length=struct.unpack_from("<H", d, 2)[0], byte4=d[4], offset=d[5],
                notes=struct.unpack_from("<i", d, 8)[0],
                ca=(bits(ca, 0, 5), bits(ca, 5, 5), bits(ca, 10, 5), bits(ca, 15, 5), bits(ca, 20, 12)),
                armies=armies, regions=regions)


def halves(path):
    return [(p["ts"], raw(p)) for p in packets(path) if is_campaign(p)]


def last_pair(path):
    """The last snapshot: the last half 13 and the last half 0 before it (one 0x05A's reply)."""
    hs = halves(path)
    for j in range(len(hs) - 1, -1, -1):
        if hs[j][1][9] != 13:
            continue
        for i in range(j - 1, -1, -1):
            if hs[i][1][9] == 0:
                return hs[i], hs[j]
    sys.exit("no pair of halves in " + path)


def captures(folder):
    return sorted(glob.glob(os.path.join(folder, "*.jsonl")))


def summary(folder):
    stats = collections.defaultdict(set)
    battle_mirror = collections.Counter()
    total = 0
    for f in captures(folder):
        for _, b in halves(f):
            total += 1
            h = decode(b)
            stats["byte4"].add(h["byte4"])
            stats["length"].add(h["length"])
            stats["pad05"].add(h["pad05"])
            stats["ca"].add(h["ca"])
            stats["notes"].add(h["notes"])
            for i, a in enumerate(h["armies"]):
                stats[("unknown", i)].add((a["unknown"] & 127, a["unknown"] >> 7))
            for r in h["regions"]:
                k = r["id"]
                stats[("owner", k)].add(r["owner"])
                stats[("flags", k)].add(r["flags"] & 0x7FF)
                battle_mirror[(r["battle"], r["flags"] >> 11)] += 1
    print("campaign halves", total)
    print("Length", sorted(stats["length"]), "byte 4", sorted(stats["byte4"]), "byte 1 (padding05)", sorted(stats["pad05"]))
    print("controlled areas (S, B, W, beastmen, unused)", sorted(stats["ca"]))
    print("allied notes", sorted(stats["notes"]))
    print("(battle bit, flags bit 11) pairs", dict(battle_mirror))
    for i, name in enumerate(ARMIES):
        print("army %d %-8s unknown (low, high) %s" % (i, name, sorted(stats[("unknown", i)])))
    for k in range(26):
        print("r%02d zone %3d owners %s flags (low 11 bits) %s" % (k, ZONES[k], sorted(stats[("owner", k)]),
                                                                  sorted(stats[("flags", k)])))


def order(folder):
    seqs = collections.Counter()
    delays = collections.Counter()
    for f in captures(folder):
        cur = None
        for p in packets(f):
            ts = datetime.fromisoformat(p["ts"])
            if p.get("dir") == "C2S" and p.get("id") == "0x005a":
                if cur:
                    seqs[tuple(t for t, _ in cur)] += 1
                cur = []
                continue
            if p.get("dir") != "S2C" or cur is None:
                continue
            tag = None
            if p.get("id") == "0x005e":
                tag = "05E"
            elif p.get("id") == "0x0071":
                b = raw(p)
                tag = {2: "CAMPAIGN%d" % b[9], 3: "COLONIZATION"}.get(b[4], "071 mode %d" % b[4])
            if not tag:
                continue
            cur.append((tag, ts))
            if tag == "CAMPAIGN13":
                first = [t for g, t in cur if g == "CAMPAIGN0"]
                if first:
                    delays[(ts - first[-1]).total_seconds()] += 1
            if len(cur) == 4:
                seqs[tuple(t for t, _ in cur)] += 1
                cur = None
        if cur:
            seqs[tuple(t for t, _ in cur)] += 1
    for k, v in seqs.most_common():
        print(v, " ".join(k) if k else "(nothing)")
    print("half 13 after half 0, s (the capture clock has whole seconds):", sorted(delays.items()))


def show(path, n=None):
    hs = halves(path)
    ts, b = hs[-1 if n is None else n]
    h = decode(b)
    print(ts, "offset", h["offset"], "byte 1", h["pad05"], "byte 4", h["byte4"], "notes", h["notes"], "areas", h["ca"])
    for i, a in enumerate(h["armies"]):
        print("  army %d %-8s recon %2d morale %3d prosperity %3d unknown %5d (%d, %d)" % (
            i, ARMIES[i], a["recon"], a["morale"], a["prosperity"], a["unknown"], a["unknown"] & 127, a["unknown"] >> 7))
    for r in h["regions"]:
        print("  r%02d battle %d owner %d fort %4d/%4d res %4d/%4d hero %3d inf %-20s flags %4d" % (
            r["id"], r["battle"], r["owner"], r["fort"], r["maxfort"], r["res"], r["maxres"], r["hero"], r["inf"], r["flags"]))


def control(owner):
    return {1: 2, 2: 4, 3: 6}.get(owner, 8)


def seed(path):
    (t0, b0), (t13, b13) = last_pair(path)
    h0, h13 = decode(b0), decode(b13)
    print("-- the retail snapshot of %s and %s (US Central), %s; battles start off" % (t0, t13, os.path.basename(path)))
    regions = h0["regions"] + h13["regions"]
    for r in regions:
        print("INSERT INTO `campaign_map` VALUES (%d,%d,0,%d,%d,%d,%d,%d,%d,%d,%d,%d,%d);" % (
            r["id"], ZONES[r["id"]], control(r["owner"]), r["hero"], *r["inf"], r["fort"], r["res"], r["maxfort"],
            r["maxres"]))
    for i, a in enumerate(h0["armies"]):
        print("INSERT INTO `campaign_nation` VALUES (%d,%d,%d,%d); -- %s" % (i, a["recon"], a["morale"], a["prosperity"],
                                                                          ARMIES[i]))
    print("SeedRegionFlags = { %s }" % ", ".join(str(r["flags"] & 0x7FF) for r in regions))
    print("SeedArmyUnknown = { %s }" % ", ".join(str(a["unknown"]) for a in h0["armies"]))


def hexdump(path):
    for ts, b in last_pair(path):
        print(ts, b[:204].hex().upper())


def main(argv):
    if len(argv) < 3:
        sys.exit(__doc__)
    cmd, arg = argv[1], argv[2]
    if cmd == "summary":
        summary(arg)
    elif cmd == "order":
        order(arg)
    elif cmd == "half":
        show(arg, int(argv[3]) if len(argv) > 3 else None)
    elif cmd == "seed":
        seed(arg)
    elif cmd == "hex":
        hexdump(arg)
    else:
        sys.exit(__doc__)


if __name__ == "__main__":
    main(sys.argv)
