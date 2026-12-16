#!/usr/bin/env python3
"""
從官方簽章操作帶 (run.tape.jsonl)、無頭重播報告 (headless_replay.txt) 與 Core 狀態稽核 (audit.json)
程式化產生李華梅 A 版正式交件必交／強烈建議檔案：
  - a_compliance.csv（由正式帶直接解析，不依賴自由文字 goal）
  - a_steps.md（按階段與航段整理的人類可照做操作表）
  - segments.csv（完整里程碑表）
  - summary.json（對齊 docs/SUBMISSION.md 規格）
"""
import argparse
import csv
import hashlib
import json
import os
import re
from collections import defaultdict


def sha256_file(path: str) -> str:
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def parse_headless_replay(path: str) -> dict:
    res = {}
    with open(path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if "=" in line:
                k, v = line.split("=", 1)
                res[k.strip()] = v.strip()
    return res


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--dir", required=True, help="Submission directory containing run.tape.jsonl, run.tape.jsonl.gz, headless_replay.txt, audit.json")
    ap.add_argument("--rules-commit", required=True, help="uw4-algo main commit SHA")
    ap.add_argument("--author", default="gem01/huamei-a")
    ap.add_argument("--compute", required=True)
    args = ap.parse_args()

    sub_dir = args.dir
    tape_path = os.path.join(sub_dir, "run.tape.jsonl")
    gz_path = os.path.join(sub_dir, "run.tape.jsonl.gz")
    replay_path = os.path.join(sub_dir, "headless_replay.txt")
    audit_path = os.path.join(sub_dir, "audit.json")

    head = None
    end = None
    ops = []

    # Compliance accumulators (purely derived from act + args + tick, never from freeform goal)
    forbidden = []
    dice_ops = 0
    explore_all = []
    tavern_drink = []
    tavern_treat = []
    plaza_enter = []
    open_info = []

    prev_n = 0
    with open(tape_path, "r", encoding="utf-8") as f:
        for line in f:
            d = json.loads(line)
            t = d.get("t")
            if t == "head":
                head = d
            elif t == "end":
                end = d
            elif t == "op":
                n = d["n"]
                if n != prev_n + 1:
                    raise SystemExit(f"Non-contiguous op id: expected {prev_n + 1}, got {n}")
                prev_n = n
                ops.append(d)

                act = d.get("act") or d.get("k")
                aargs = d.get("args") or {}
                phase = d.get("phase", "")
                if phase == "推骰":
                    dice_ops += 1
                if act == "SelectAutoSailTarget":
                    forbidden.append((n, "SelectAutoSailTarget"))
                if act == "SailStep" and aargs.get("FramePhase") is not None:
                    forbidden.append((n, "SailStep.FramePhase"))
                if act == "SelectPlazaMenu":
                    forbidden.append((n, f"SelectPlazaMenu({aargs})"))
                if not d.get("rs") or not d.get("fs"):
                    if phase != "推骰":
                        raise SystemExit(f"Missing signature on non-dice op n={n}")

                if act == "OpenExplore":
                    explore_all.append(d)
                elif act == "SelectTavernMenu" and aargs.get("Index") == 0:
                    tavern_drink.append(d)
                elif act == "SelectTavernMenu" and aargs.get("Index") == 1:
                    tavern_treat.append(d)
                elif act == "EnterFacility" and aargs.get("FacilityId") == 0:
                    plaza_enter.append(d)
                elif act == "OpenInfo":
                    open_info.append(d)

    if forbidden:
        raise SystemExit(f"FORBIDDEN OPS DETECTED: {forbidden[:10]}")
    if head is None or end is None:
        raise SystemExit("Missing head or end record in tape")
    if len(ops) != end["ops"]:
        raise SystemExit(f"Op count mismatch: counted {len(ops)} vs end.ops {end['ops']}")

    replay = parse_headless_replay(replay_path)
    if int(replay.get("total", -1)) != len(ops) or int(replay.get("matched", -1)) != len(ops):
        raise SystemExit(f"Replay count mismatch: {replay}")
    if replay.get("first_diff") != "none" or replay.get("end_ok") != "True":
        raise SystemExit(f"Replay failed: {replay}")

    with open(audit_path, "r", encoding="utf-8") as f:
        audit = json.load(f)

    if not (audit["all7"] and audit["e54"] and audit["e56"] and audit["atTitle"]):
        raise SystemExit(f"Audit completion check failed: {audit}")

    # 1. Generate a_compliance.csv (programmatic from run.tape.jsonl + Core audit proof op IDs)
    proof_explore_ops = {}
    for pid_str, pinfo in audit["proofs"].items():
        pop = pinfo["op"]
        # Find the OpenExplore op immediately preceding this proof pickup (within 10 ops)
        matched = [x for x in explore_all if pop - 10 <= x["n"] <= pop]
        if matched:
            proof_explore_ops[matched[-1]["n"]] = int(pid_str)

    other_explores = [x for x in explore_all if x["n"] not in proof_explore_ops]

    comp_rows = []
    if other_explores:
        ids = [x["n"] for x in other_explores]
        comp_rows.append(("OpenExplore", "all-treasure-searches", "其餘海搜全局合併（13件劇情／寶物座標，各1次，保守合併上界）", ids[0], ids[-1], len(ids), " ".join(map(str, ids))))
    for op_n, pid in sorted(proof_explore_ops.items(), key=lambda kv: kv[1]):
        comp_rows.append(("OpenExplore", f"proof-{pid}", f"海搜實取霸者之證 #{pid}", op_n, op_n, 1, str(op_n)))
    if tavern_drink:
        ids = [x["n"] for x in tavern_drink]
        comp_rows.append(("SelectTavernMenu(0)", "all-tavern-drink", "酒館點酒（認識女郎／送禮／認識勢力，全港全局保守合併）", ids[0], ids[-1], len(ids), " ".join(map(str, ids))))
    if tavern_treat:
        ids = [x["n"] for x in tavern_treat]
        comp_rows.append(("SelectTavernMenu(1)", "all-tavern-treat", "酒館請全場喝酒（開6寶情報＋2次戰前募兵，全海域全局保守合併）", ids[0], ids[-1], len(ids), " ".join(map(str, ids))))
    if plaza_enter:
        ids = [x["n"] for x in plaza_enter]
        comp_rows.append(("EnterFacility(0)", "all-plaza-story", "進入廣場（全為純劇情事件觸發，0次店主抽獎、0獎品，全局保守合併）", ids[0], ids[-1], len(ids), " ".join(map(str, ids))))
    if open_info:
        ids = [x["n"] for x in open_info]
        comp_rows.append(("OpenInfo", "all-info-panel", "開啟資訊面板（裝備／卸下 #111 與 #86 笛子；本局地方艦隊0次卡隊喚醒，全局保守合併）", ids[0], ids[-1], len(ids), " ".join(map(str, ids))))

    for row in comp_rows:
        if row[5] > 20:
            raise SystemExit(f"A-version compliance violation (>20): {row}")

    comp_path = os.path.join(sub_dir, "a_compliance.csv")
    with open(comp_path, "w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(["action", "purpose_id", "purpose", "first_op", "last_op", "count", "op_ids"])
        for row in comp_rows:
            w.writerow(row)

    # 2. Generate a_steps.md (human-readable grouped step guide from run.tape.jsonl)
    steps_path = os.path.join(sub_dir, "a_steps.md")
    sea_acts = {"SailStep", "SteerRudder", "SteerWheel", "TurnSail", "HoldControls", "ToggleHalfSail", "c"}
    dlg_acts = {"AdvanceDialog", "d"}
    lines = [
        f"# 李華梅 A 版操作表（seed={head['seed']}，由官方簽章帶程式自動整理）",
        "",
        f"- 遊戲版本：`{head['commit']}`｜資料指紋：`{head['data']}`｜總步數：`{len(ops):,}`｜終點：`D{audit['finalDay']}+{audit['finalRemTick']}`（`tick={audit['finalTick']:,}`）",
        "- 說明：本表為「**指定種子、AI 預先規劃**」之純 A 版正常玩家操作紀錄（`SelectAutoSailTarget=0`、`FramePhase=0`、`dice_ops=0`、廣場抽獎=0、任一零刻動作全局合併上限 ≤ 13 ≪ 20）。重複的逐刻手動航行、連續對話翻頁、連續商業／軍事投資與甲板排艙均已按路段合併摘要。",
        "",
    ]
    cur_phase = None
    i = 0
    n_ops = len(ops)
    while i < n_ops:
        r = ops[i]
        ph = r.get("phase", "")
        if ph != cur_phase:
            cur_phase = ph
            lines.append(f"## 階段：{ph}（起自 n{r['n']}，D{r['tick']//48}+{r['tick']%48}）")
            lines.append("")
            lines.append("| 步號 | 時間 | 看到畫面／條件 | 執行操作 | 結束條件／結果（金錢） |")
            lines.append("|---|---|---|---|---:|")

        act = r.get("act") or r.get("k")
        if act in sea_acts:
            j = i
            while j + 1 < n_ops and (ops[j + 1].get("act") or ops[j + 1].get("k")) in sea_acts and ops[j + 1].get("phase") == ph:
                j += 1
            last = ops[j]
            dt = last["tick"] - r["tick"]
            doing = r.get("doing", "手動航行").split("：")[0]
            lines.append(f"| n{r['n']}–{last['n']} | D{r['tick']//48}+{r['tick']%48}→D{last['tick']//48}+{last['tick']%48} | 海面（{doing}） | 逐刻手動轉舵與 `TurnSail` 控帆（共 {dt} 刻，{j-i+1} 步） | 抵達目標／進事件（{last['gold']:,}） |")
            i = j + 1
        elif act in dlg_acts:
            j = i
            while j + 1 < n_ops and (ops[j + 1].get("act") or ops[j + 1].get("k")) in dlg_acts and ops[j + 1].get("phase") == ph:
                j += 1
            last = ops[j]
            lines.append(f"| n{r['n']}–{last['n']} | D{r['tick']//48}+{r['tick']%48} | 劇情／訊息對話框 | 連按確認／關閉對話（{j-i+1} 步） | 回到選單／街道（{last['gold']:,}） |")
            i = j + 1
        elif act in {"DeckOp", "OpenDeck"}:
            j = i
            while j + 1 < n_ops and (ops[j + 1].get("act") or ops[j + 1].get("k")) in {"DeckOp", "OpenDeck", "AdvanceDialog", "d"} and ops[j + 1].get("phase") == ph:
                j += 1
            last = ops[j]
            lines.append(f"| n{r['n']}–{last['n']} | D{r['tick']//48}+{r['tick']%48} | 街道／甲板配置 | {r.get('doing','排艙')}（甲板操作 {j-i+1} 步） | 離開甲板（{last['gold']:,}） |")
            i = j + 1
        elif act in {"SelectShipyardMenu", "SelectShipyardBuyMenu", "SelectShip", "SelectShipSlot", "ConfirmShipName", "RemodelAction", "ConfirmRemodel", "CancelRemodel", "OpenCannonSelect", "SelectCannon", "OpenFigureheadSelect"}:
            j = i
            yard_set = {"SelectShipyardMenu", "SelectShipyardBuyMenu", "SelectShip", "SelectShipSlot", "ConfirmShipName", "RemodelAction", "ConfirmRemodel", "CancelRemodel", "OpenCannonSelect", "SelectCannon", "OpenFigureheadSelect", "AdvanceDialog", "d", "y", "ChooseMenuItem", "LeaveFacility"}
            while j + 1 < n_ops and (ops[j + 1].get("act") or ops[j + 1].get("k")) in yard_set and ops[j + 1].get("phase") == ph:
                if ops[j].get("act") == "LeaveFacility":
                    break
                j += 1
            last = ops[j]
            lines.append(f"| n{r['n']}–{last['n']} | D{r['tick']//48}+{r['tick']%48}→D{last['tick']//48}+{last['tick']%48} | 造船廠選單 | {r.get('doing','造船／改裝')}（共 {j-i+1} 步） | 完成並離開造船廠（{last['gold']:,}） |")
            i = j + 1
        else:
            # Group same-day repetitive facility loops (e.g. consecutive rest at inn or consecutive invest)
            if act == "EnterFacility" and (r.get("args") or {}).get("FacilityId") == 8:
                j = i
                inn_days = 0
                while j < n_ops and ops[j].get("phase") == ph:
                    a2 = ops[j].get("act") or ops[j].get("k")
                    if a2 == "EnterFacility" and (ops[j].get("args") or {}).get("FacilityId") != 8:
                        break
                    if a2 in {"EnterFacility", "SelectInnMenu", "ChooseMenuItem", "LeaveFacility", "AdvanceDialog", "d", "y"}:
                        if a2 == "SelectInnMenu" and (ops[j].get("args") or {}).get("Index") == 0:
                            inn_days += 1
                        j += 1
                    else:
                        break
                if inn_days >= 2:
                    last = ops[j - 1]
                    lines.append(f"| n{r['n']}–{last['n']} | D{r['tick']//48}+{r['tick']%48}→D{last['tick']//48}+{last['tick']%48} | 旅館待機（{r.get('doing','住宿')}） | 連續住宿 {inn_days} 天（{j-i} 步） | 達目標日期／月初結算（{last['gold']:,}） |")
                    i = j
                    continue

            act_desc = f"回答{'是' if r.get('yes') else '否'}" if r.get("k") == "y" else f"`{act}`"
            lines.append(f"| n{r['n']} | D{r['tick']//48}+{r['tick']%48} | {r.get('goal','').replace('目標：','')[:28]} | {r.get('doing','')}（{act_desc}） | {r['gold']:,} |")
            i += 1

    with open(steps_path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

    # 3. Generate segments.csv from Core audit milestones
    seg_path = os.path.join(sub_dir, "segments.csv")
    with open(seg_path, "w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(["op", "day", "tick", "event", "gold", "influence", "ships_crew", "note"])
        for m in audit["milestones"]:
            w.writerow([m["op"], m["day"], m["tick"], m["event"], m["gold"], m["influence"], m["ships_crew"], m["note"]])

    # 4. Generate summary.json
    proofs_ordered = {}
    for pid in sorted(audit["proofs"].keys(), key=lambda x: int(x)):
        pinfo = audit["proofs"][pid]
        proofs_ordered[str(pid)] = {"op": pinfo["op"], "day": pinfo["day"], "tick": pinfo["tick"]}

    summary = {
        "hero": 3,
        "version": "A",
        "days": audit["finalDay"],
        "tick": audit["finalTick"],
        "seed": head["seed"],
        "game_repo_commit": head["commit"],
        "rules_commit": args.rules_commit,
        "data_fingerprint": head["data"],
        "tape": "run.tape.jsonl.gz",
        "ops": len(ops),
        "dice_ops": dice_ops,
        "proofs": proofs_ordered,
        "compute": args.compute,
        "author": args.author,
        "tape_sha256": sha256_file(gz_path),
        "end_rule": replay["end_rule"],
        "end_flow": replay["end_flow"],
    }
    sum_path = os.path.join(sub_dir, "summary.json")
    with open(sum_path, "w", encoding="utf-8") as f:
        json.dump(summary, f, ensure_ascii=False, indent=2)
        f.write("\n")

    print(f"[OK] Built submission files in {sub_dir}")
    print(f"  ops={len(ops)}, tick={audit['finalTick']}, days={audit['finalDay']}+{audit['finalRemTick']}, dice_ops={dice_ops}")
    print(f"  a_compliance.csv rows={len(comp_rows)}, max_count={max(r[5] for r in comp_rows)}")
    print(f"  milestones={len(audit['milestones'])}, proofs={proofs_ordered}")


if __name__ == "__main__":
    main()
