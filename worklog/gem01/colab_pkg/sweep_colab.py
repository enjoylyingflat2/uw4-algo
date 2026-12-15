#!/usr/bin/env python3
"""
gem01 R2 Colab 8-vCPU 多種子／策略參數大掃描工具
用法：
  python3 sweep_colab.py --bin ./bin/Gem01Runner --data . --seeds 503003,503004,... --workers 8 --out results.jsonl
  python3 sweep_colab.py --bin ./bin/Gem01Runner --data . --start 500001 --count 250 --workers 8 --out results.jsonl
"""
import argparse
import concurrent.futures
import json
import os
import subprocess
import sys
import time


def run_one(bin_path, data_root, seed, extra_args, timeout_sec):
    cmd = [bin_path, "r2", data_root, f"/tmp/r2_out_{seed}", "--seed", str(seed), "--notape"] + extra_args
    t0 = time.time()
    try:
        p = subprocess.run(cmd, capture_output=True, text=True, timeout=timeout_sec)
        res = None
        for line in p.stdout.splitlines():
            if line.startswith("RESULT_JSON:"):
                res = json.loads(line[len("RESULT_JSON:"):])
        if res is None:
            res = {
                "seed": seed,
                "ok": False,
                "day": -1,
                "remTick": 0,
                "tick": 0,
                "ops": 0,
                "gold": 0,
                "sec": round(time.time() - t0, 2),
                "err": f"no RESULT_JSON (rc={p.returncode}) stderr={p.stderr[-200:]}",
                "splits": {},
            }
        res["wallSec"] = round(time.time() - t0, 2)
        res["extraArgs"] = extra_args
        return res
    except subprocess.TimeoutExpired:
        return {
            "seed": seed,
            "ok": False,
            "day": -1,
            "remTick": 0,
            "tick": 0,
            "ops": 0,
            "gold": 0,
            "sec": timeout_sec,
            "wallSec": timeout_sec,
            "err": f"TIMEOUT>{timeout_sec}s",
            "splits": {},
            "extraArgs": extra_args,
        }


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--bin", default="./bin/Gem01Runner")
    ap.add_argument("--data", default=".")
    ap.add_argument("--seeds", default="")
    ap.add_argument("--start", type=int, default=503000)
    ap.add_argument("--count", type=int, default=200)
    ap.add_argument("--workers", type=int, default=os.cpu_count() or 8)
    ap.add_argument("--timeout", type=int, default=180)
    ap.add_argument("--out", default="sweep_results.jsonl")
    ap.add_argument("--extra", nargs="*", default=[])
    args = ap.parse_args()

    if args.seeds:
        seeds = [int(x.strip()) for x in args.seeds.split(",") if x.strip()]
    else:
        seeds = list(range(args.start, args.start + args.count))

    print(f"[SWEEP] total={len(seeds)} workers={args.workers} bin={args.bin} extra={args.extra}", flush=True)
    done = 0
    ok_list = []
    t_start = time.time()

    with open(args.out, "a", encoding="utf-8") as fout:
        with concurrent.futures.ThreadPoolExecutor(max_workers=args.workers) as ex:
            futs = {ex.submit(run_one, args.bin, args.data, s, args.extra, args.timeout): s for s in seeds}
            for fut in concurrent.futures.as_completed(futs):
                r = fut.result()
                done += 1
                fout.write(json.dumps(r, ensure_ascii=False) + "\n")
                fout.flush()
                if r.get("ok"):
                    ok_list.append(r)
                    ok_list.sort(key=lambda x: (x["tick"], x["seed"]))
                best = ok_list[0] if ok_list else None
                best_str = f"BEST=D{best['day']}+{best['remTick']:02d}(s={best['seed']})" if best else "BEST=none"
                if r.get("ok"):
                    sp = r.get("splits", {})
                    print(
                        f"[{done:3d}/{len(seeds)}] OK   seed={r['seed']} D{r['day']:4d}+{r['remTick']:02d} (t={r['tick']}) "
                        f"s2b2={sp.get('seg2b2_154')} s3={sp.get('seg3_148')} s4={sp.get('seg4_151')} "
                        f"gold={r['gold']:,} {r['wallSec']}s | ok={len(ok_list)} {best_str}",
                        flush=True,
                    )
                else:
                    print(
                        f"[{done:3d}/{len(seeds)}] FAIL seed={r['seed']} D{r['day']:4d} {r['wallSec']}s err={str(r.get('err',''))[:90]} | ok={len(ok_list)} {best_str}",
                        flush=True,
                    )

    elapsed = time.time() - t_start
    print(f"\n=== SWEEP DONE: {len(ok_list)}/{len(seeds)} OK in {elapsed:.1f}s ===", flush=True)
    for i, r in enumerate(ok_list[:15], 1):
        sp = r.get("splits", {})
        print(
            f"  #{i:2d} seed={r['seed']} D{r['day']:4d}+{r['remTick']:02d} tick={r['tick']} gold={r['gold']:,} "
            f"splits={sp}",
            flush=True,
        )


if __name__ == "__main__":
    main()
