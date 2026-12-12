"""依產帶器記錄的完整嘗試區間，彙整 A 版零刻動作；不是整局合規認證。"""
import argparse
import csv
import gzip
import json
import sys

from steps import rows


def summarize(tape, attempts):
    # 標題起始為 0；第 n 筆 tick 是執行後的值。
    ticks = [0]
    for _, op, _, _, _ in rows(tape):
        ticks.append(op["tick"])
    groups = {}
    previous = 0
    for line in attempts:
        a = json.loads(line)
        start, end = a["start_op"], a["settle_op"]
        if not previous < start <= end < len(ticks):
            raise ValueError(f"發起步號重複、未排序或區間越界：{start}–{end}")
        previous = start
        key = a["action"], a["purpose_id"]
        if not all(isinstance(s, str) and s.strip() for s in (*key, a["purpose"])):
            raise ValueError(f"第 {start} 步缺動作或目的")
        if not all(isinstance(a[k], bool) for k in ("consumed_rng", "had_effect")):
            raise ValueError(f"第 {start} 步耗骰及效果須為布林值")
        before, after = ticks[start - 1], ticks[end]
        if a.get("tick_before", before) != before or a.get("tick_after", after) != after:
            raise ValueError(f"第 {start} 步與錄帶刻數不符")
        if before == after and (a["consumed_rng"] or a["had_effect"]):
            groups.setdefault(key, (a["purpose"], []))[1].append(start)
    if previous == 0:
        raise ValueError("缺產帶器的目的紀錄，不能由錄帶或 goal 推測")
    return groups


def write_csv(groups, out):
    writer = csv.writer(out, lineterminator="\n")
    writer.writerow("action,purpose_id,purpose,first_op,last_op,count,op_ids".split(","))
    exceeded = False
    for (action, pid), (purpose, ids) in groups.items():
        writer.writerow([action, pid, purpose, ids[0], ids[-1], len(ids), " ".join(map(str, ids))])
        if len(ids) > 20:
            print(f"超限：{action}/{pid} {len(ids)} 次，第 21 次發起步號 {ids[20]}", file=sys.stderr)
            exceeded = True
    return int(exceeded)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("tape")
    parser.add_argument("purposes", help="必填：同一局產帶器輸出的 canonical purpose JSONL")
    args = parser.parse_args()
    try:
        opener = gzip.open if args.tape.endswith(".gz") else open
        with open(args.purposes, encoding="utf-8-sig") as purposes, opener(args.tape, "rt", encoding="utf-8-sig") as tape:
            groups = summarize(tape, purposes)
        sys.exit(write_csv(groups, sys.stdout))
    except (OSError, ValueError, KeyError, TypeError) as e:
        parser.error(str(e))
