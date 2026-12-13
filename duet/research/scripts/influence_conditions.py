#!/usr/bin/env python3
"""List every trigger condition about sea-area influence / force existence / overlord
in a hero's event trigger table (event_all_triggers_N.json).

Decoding follows Uw4.Core:
  - Events/EventTriggerSpec.cs  (groups c0..c5, OR clauses: nibble v -> group v-1)
  - Events/EventConditions.cs   (word >> 28 = category; category 10 -> ForceCondition)
  - Events/EventConditions.Fleet.cs ForceCondition / InfluenceCondition
Read-only; prints a table.  Usage: python3 -I influence_conditions.py <triggers.json>
"""
import json
import sys

GROUP = {0: "<", 1: "==", 2: ">", 3: "<=", 4: "!=", 5: ">="}
# kind 5 / kind 0 etc. return values: Compare() gives 0 smaller,1 equal,2 bigger; boolean gives 0/1
REGION = {0: "北海", 1: "地中海", 2: "非洲", 3: "印度洋", 4: "東南亞", 5: "東亞", 6: "新大陸"}


def decode_force(word):
    force = (word >> 16) & 0x1F
    kind = (word >> 24) & 0xF
    b = (word >> 8) & 0x1F
    if kind == 0:
        return f"F{force} 存在(本據地≠98)"
    if kind == 1:
        return f"F{force} 國庫 cmp {((word >> 3) & 0x1FFF) * 10 ** (word & 7)}"
    if kind == 2:
        return f"F{force} 宗主==F{b}" if b < 25 else f"F{force} 有宗主"
    if kind == 3:
        return f"F{force} 與 F{b} 外交狀態=={(word >> 5) & 7}"
    if kind == 4:
        return f"F{force} 對 F{b} 友好度 cmp {word & 0x7F}"
    if kind == 5:
        sub = (word >> 22) & 3
        s = (word >> 13) & 7
        written = (word & 0x1FFF) * 10
        if sub == 1:
            return f"F{force} 是 {REGION.get(s, s)} 勢力第一(嚴格大於,同分小編號勝)"
        if sub == 2:
            return f"F{force} {REGION.get(s, s)} 勢力 cmp {written}"
        if sub == 3:
            return f"F{force} 七海總勢力 cmp {written}"
        return f"F{force} 文化圈(未用)"
    if kind == 6:
        return f"F{force} 態勢[0]=={(word >> 8) & 0xFF}"
    if kind == 7:
        return f"F{force} 攻擊目標==F{b}"
    return f"F{force} kind{kind}"


def allowed(group, kind):
    """Human text of what the group accepts for this condition kind."""
    if kind in (0, 2, 3, 6, 7) or kind == 5:
        pass
    return GROUP[group]


def main(path):
    d = json.load(open(path, encoding="utf-8"))
    pool = d["condition_pool_words"]
    for r in d["records"]:
        ev = r["event_number"]
        lines = []
        # plain terms
        idx = 0
        terms = []
        counts = r.get("condition_counts") or {}
        cw = r.get("condition_words") or []
        # condition_words are listed in group order c0..c5 (matches Decode)
        k = 0
        for g in range(6):
            for _ in range(counts.get(f"c{g}", 0)):
                if k < len(cw):
                    terms.append((g, cw[k]["pool_index"], cw[k]["word"]))
                k += 1
        for g, pi, w in terms:
            if (w >> 28) == 10:
                kind = (w >> 24) & 0xF
                lines.append(f"  AND 組{g}({GROUP[g]}) pool{pi} 0x{w:08X}: {decode_force(w)}")
        for cl in r.get("or_clauses") or []:
            hdr = cl["clause_header"]
            items = []
            j = 0
            for nib in range(4):
                v = (hdr >> (12 - 4 * nib)) & 0xF
                if v:
                    pi = cl["indices"][j]
                    j += 1
                    w = pool[pi]
                    desc = decode_force(w) if (w >> 28) == 10 else f"cat{w >> 28} 0x{w:08X}"
                    items.append(f"組{v - 1}({GROUP[v - 1]}) pool{pi} 0x{w:08X}: {desc}")
            if any("F" in x and "cat" not in x.split(":")[1] for x in items):
                lines.append("  OR[ " + " | ".join(items) + " ]")
        if lines:
            req = [x + 1 for x in r.get("required_events") or []]
            forb = [x + 1 for x in r.get("forbidden_events") or []]
            print(f"E{ev} kind{r['record_group']} fac{r['facility_code']} req{req} forb{forb}")
            for ln in lines:
                print(ln)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "/home/claude/ws/uw4-game/data/event_all_triggers_3.json")
