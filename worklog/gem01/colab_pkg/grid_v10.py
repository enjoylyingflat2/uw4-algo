#!/usr/bin/env python3
"""
Wave 10 Colab 8-vCPU 雙階段衝破 <2,000 天大掃描：
  Phase A: Top 24 高潛力種子 × 6 組策略參數 = 144 局 (grid_v10.jsonl)
  Phase B: 300 顆全新合規種子 503350..503649 預設參數 (sweep_v10_new300.jsonl)
"""
import concurrent.futures
import json
import os
import subprocess
import time

BIN = "/content/bin_v10/Gem01Runner"
DATA = "/content"
WORKERS = 8
TIMEOUT = 180

TOP_SEEDS = [
    503110, 503039, 503010, 503038, 503060, 503191,
    503278, 503043, 503247, 503157, 503101, 503143,
    503025, 503298, 503138, 503074, 503009, 503263,
    503281, 503303, 503288, 503261, 503299, 503011,
]

PARAM_GRID = [
    ("def", []),
    ("gulf1", ["--gulfindia=1"]),
    ("c380_f80", ["--f16cap=380000", "--f16min=280000", "--f16factor=0.80"]),
    ("c480_f92", ["--f16cap=480000", "--f16min=360000", "--f16factor=0.92"]),
    ("s_ind1", ["--singleindia=1"]),
    ("gulf_c380", ["--gulfindia=1", "--f16cap=380000", "--f16min=280000", "--f16factor=0.80"]),
]


def run_job(job_id, seed, tag, extra):
    cmd = [BIN, "r2", DATA, f"/tmp/r2_v10_{job_id}", "--seed", str(seed), "--notape"] + extra
    t0 = time.time()
    try:
        p = subprocess.run(cmd, capture_output=True, text=True, timeout=TIMEOUT)
        res = None
        for line in p.stdout.splitlines():
            if line.startswith("RESULT_JSON:"):
                res = json.loads(line[len("RESULT_JSON:"):])
        if res is None:
            res = {"seed": seed, "ok": False, "day": -1, "remTick": 0, "tick": 0, "ops": 0, "gold": 0,
                   "err": f"no RESULT_JSON rc={p.returncode} {p.stderr[-160:]}", "splits": {}}
    except subprocess.TimeoutExpired:
        res = {"seed": seed, "ok": False, "day": -1, "remTick": 0, "tick": 0, "ops": 0, "gold": 0,
               "err": f"TIMEOUT>{TIMEOUT}s", "splits": {}}
    res["tag"] = tag
    res["extraArgs"] = extra
    res["wallSec"] = round(time.time() - t0, 2)
    return res


def run_phase(name, jobs, out_path):
    print(f"\n=== {name}: {len(jobs)} jobs (workers={WORKERS}) ===", flush=True)
    if os.path.exists(out_path):
        os.remove(out_path)
    t0 = time.time()
    done = 0
    oks = []
    with open(out_path, "a", encoding="utf-8") as fout:
        with concurrent.futures.ThreadPoolExecutor(max_workers=WORKERS) as ex:
            futs = [ex.submit(run_job, i, s, tag, extra) for i, (s, tag, extra) in enumerate(jobs)]
            for fut in concurrent.futures.as_completed(futs):
                r = fut.result()
                done += 1
                fout.write(json.dumps(r, ensure_ascii=False) + "\n")
                fout.flush()
                if r.get("ok"):
                    oks.append(r)
                    oks.sort(key=lambda x: (x["tick"], x["seed"]))
                best = f"BEST=D{oks[0]['day']}+{oks[0]['remTick']:02d}(s={oks[0]['seed']}/{oks[0]['tag']})" if oks else "BEST=none"
                if r.get("ok"):
                    sp = r.get("splits", {})
                    print(f"[{done:3d}/{len(jobs)}] OK   s={r['seed']} {r['tag']:9s} D{r['day']:4d}+{r['remTick']:02d} (t={r['tick']}) s4={sp.get('seg4_151')} g={r['gold']:,} {r['wallSec']}s | ok={len(oks)} {best}", flush=True)
                else:
                    print(f"[{done:3d}/{len(jobs)}] FAIL s={r['seed']} {r['tag']:9s} D{r['day']:4d} s4={r.get('splits',{}).get('seg4_151')} {r['wallSec']}s err={str(r.get('err',''))[:70]} | ok={len(oks)} {best}", flush=True)
    print(f"=== {name} DONE: {len(oks)}/{len(jobs)} OK in {time.time()-t0:.1f}s ===", flush=True)
    for i, r in enumerate(oks[:20], 1):
        print(f"  #{i:2d} s={r['seed']} {r['tag']:9s} D{r['day']:4d}+{r['remTick']:02d} t={r['tick']} g={r['gold']:,} s4={r.get('splits',{}).get('seg4_151')} extra={r['extraArgs']}", flush=True)


if __name__ == "__main__":
    phase_a = [(s, tag, extra) for s in TOP_SEEDS for tag, extra in PARAM_GRID]
    run_phase("PHASE_A_GRID_V10", phase_a, "/content/grid_v10.jsonl")
    phase_b = [(s, "def", []) for s in range(503350, 503650)]
    run_phase("PHASE_B_NEW300", phase_b, "/content/sweep_v10_new300.jsonl")
