"""將正式錄帶轉成操作表；只查兩種禁用輸入，並非 A 驗收器。"""
import argparse
import gzip
import json
import re
from itertools import groupby

SCREENS = dict(TitleView="標題", ScenarioSelectView="選角色", PlayerStatusView="人物狀態",
               TownSceneView="城鎮街道", PlazaMenu="廣場", TradingView="交易",
               PierMenu="碼頭", DepartMenu="出港方式", OceanSceneView="海上",
               NavalBattleView="海戰", YesNoDialog="是非選擇", EventDialog="劇情對話")

def screen(fs):
    p = re.search(r"\|p([^|]+)", fs)
    key = p[1].split("/")[-1] if p else "見畫面"
    msg = re.search(r"\|q(\d+)", fs) or re.search(r"\|dq\d+#(\d+)", fs)
    return SCREENS.get(key, key) + (f" 對話 #{msg[1]}" if msg else "")

def rows(f):
    head = json.loads(next(f, "{}"))
    if head.get("format") != "uw4-video-tape/1" or head.get("t") != "head":
        raise ValueError("不是 uw4-video-tape/1")
    before, tick, n = screen(head["fs0"]), 0, 0
    for line in f:
        op = json.loads(line)
        if op["t"] == "end":
            if op["ops"] != n or next(f, None) is not None:
                raise ValueError("尾筆或步數不一致")
            return
        n += 1
        if op["t"] != "op" or op["n"] != n:
            raise ValueError(f"第 {n} 步序號不符")
        act, args = op.get("act"), op.get("args") or {}
        if act == "SelectAutoSailTarget" or (act == "SailStep" and args.get("FramePhase") is not None):
            raise ValueError(f"第 {n} 步禁用輸入：" + ("SailStep.FramePhase" if act == "SailStep" else act))
        if not op["ok"]:
            raise ValueError(f"第 {n} 步未獲接受")
        after = screen(op["fs"])
        key = (op.get("phase") or "未標記", before.split(" 對話 #")[0], op["k"], act, op.get("yes"),
               json.dumps({k:v for k,v in args.items() if not (act=="SailStep" and k=="Ticks")}, sort_keys=True))
        yield key, op, before, after, tick
        before, tick = after, op["tick"]
    raise ValueError("缺 end 尾筆")

def operation(o):
    a, p = o.get("act"), o.get("args") or {}
    if o["k"] == "y":
        return "選「是」" if o["yes"] else "選「否」"
    if o["k"] == "c": return "等鏡頭推進"
    if o["k"] == "d": return "讀完關閉對話"
    if a == "AdvanceDialog": return "按下一句"
    if a == "SailStep":
        h = p.get("Heading")
        text = "維持航向" if h is None else "朝" + "北 東北 東 東南 南 西南 西 西北".split()[((h+16)//32)%8] + f"（{h}/256）"
        return text + (f" 每步 {p['BattleFrames']} 戰鬥幀" if p.get("BattleFrames") else "")
    if a == "TurnSail": return ("向右轉帆" if p["Delta"]>0 else "向左轉帆") + f"（{p['Delta']:+}）"
    if a == "ToggleHalfSail": return "半帆" if p["Enabled"] else "全帆"
    return (o.get("doing") or a) + (" 〔" + "，".join(f"{k}={v}" for k,v in p.items()) + "〕" if p else "")

def chunks(stream):
    # 同一選項＋關閉其對話是可重複的兩步組；不跨其他輸入。
    pending = None
    for row in stream:
        if pending:
            if row[1]["k"] == "d" and pending[1]["phase"] == row[1]["phase"]:
                yield (pending[0], True), pending, row
                pending = None
                continue
            yield (pending[0], False), pending, pending
            pending = None
        if row[1].get("act") == "ChooseMenuItem":
            pending = row
        else:
            yield (row[0], False), row, row
    if pending: yield (pending[0], False), pending, pending

def clean(s):
    return " ".join(s.split()).replace("|", r"\|")

def render(f):
    lines = ["# 玩家操作表（非合規證明）", "", "步號含對話與鏡頭。提示取自錄帶，片段和文字沿用錄製端，若與畫面不符以重播核對。航向 0 北、64 東、128 南、192 西；刻數是實際經過的遊戲時間。"]
    phase = None
    for (key, pair), group in groupby(chunks(rows(f)), key=lambda item:item[0]):
        _, first, last = next(group)
        count = 1
        for _, _, last in group: count += 1
        _, o, start, _, tick = first
        _, end, _, stop, _ = last
        if phase != key[0]:
            phase = key[0]
            lines.extend(["", "## " + clean(phase), "", "|步號|看到|怎麼做|停在|", "|---|---|---|---|"])
        number = str(o["n"]) if o["n"] == end["n"] else f'{o["n"]}–{end["n"]}'
        action = operation(o)
        if pair and count > 1: action = re.sub(r"\s*\d+/\d+(?= 〔|$)", "", action)
        if pair: action += " → 關閉對話"
        if count > 1: action += f" × {count}"
        if o.get("act") == "SailStep": action += f'，共 {end["tick"]-tick} 刻'
        if o["k"] in ("d","y") or o.get("act")=="AdvanceDialog":
            start += "：" + (o.get("doing") or "")
            if count > 1: stop += "（末句：" + (end.get("doing") or "") + "）"
        lines.append(f"|{number}|{clean(start)}|{clean(action)}|{stop}，t{end['tick']}|")
    return "\n".join(lines)

if __name__ == "__main__":
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("tape")
    path = ap.parse_args().tape
    try:
        with (gzip.open if path.endswith(".gz") else open)(path, "rt", encoding="utf-8-sig") as f:
            print(render(f))
    except (ValueError, KeyError, OSError) as e:
        ap.error(str(e))
