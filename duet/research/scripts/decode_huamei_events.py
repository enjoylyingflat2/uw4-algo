#!/usr/bin/env python3
"""Decode Huamei (scenario 3) trigger records and event scripts into readable text.
Mirrors Uw4.Core/Events/EventTriggerSpec.cs (Decode), EventConditions*.cs (Evaluate classes),
EventEngine.cs (Play / ApplyWorldEffect / ApplyVariable) and EventWorldEffects.cs (Apply).
Read-only. Usage: python3 -I decode_huamei_events.py DATA_DIR [event numbers...] [--scripts]
"""
import json, sys, os

DATA = sys.argv[1]
args = sys.argv[2:]
show_scripts = '--scripts' in args
evs = [int(a) for a in args if a.isdigit()]

T = json.load(open(os.path.join(DATA, 'event_all_triggers_3.json')))
S = json.load(open(os.path.join(DATA, 'event_all_scripts_3.json')))
X = json.load(open(os.path.join(DATA, 'event_all_texts_3.json')))['texts']
items = {i['id']: i['name'] for i in json.load(open(os.path.join(DATA, 'items.json')))}
towns = {t['id']: t for t in json.load(open(os.path.join(DATA, 'town_statics.json')))}
areas = {a['id']: a for a in json.load(open(os.path.join(DATA, 'sea_area_prices.json')))}
persons = {p['id']: p['name'] for p in json.load(open(os.path.join(DATA, 'persons.json')))}
forces = {f['id']: f['name'] for f in json.load(open(os.path.join(DATA, 'forces.json')))}
comms = {c['id']: c['name'] for c in json.load(open(os.path.join(DATA, 'commodities.json')))}
vill = {v['id']: v['name'] for v in json.load(open(os.path.join(DATA, 'supply_villages.json')))['villages']}
POOL = T['condition_pool_words']
FAC = ["廣場", "交易所", "造船廠", "碼頭", "酒館", "同業公會", "王宮", "總督府", "旅館", "遺跡", "教堂", "城門"]
KIND = {0: '種類0', 1: '進入遭遇', 2: '離開遭遇', 3: '首次看見', 4: '答應入港', 5: '回街上', 6: '出港', 7: '進設施', 8: '補給村'}
GRP = {0: '<(結果0)', 1: '==(結果1)', 2: '>(結果2)', 3: '<=(0或1)', 4: '!=(0或2)', 5: '>=(1或2)'}

def tn(t): return f"{towns[t]['name']}({t})" if t in towns else f"town{t}"
def it(i): return f"#{i}{items.get(i,'?')}"
def pn(p): return f"{persons.get(p,'P'+str(p))}#{p}"
def fn(f): return f"{forces.get(f,'F'+str(f))}#{f}"
def region_of(t): return areas[towns[t]['sea_area_id']]['region_index']

def half(words, start, k): return (words[start + k // 2] >> (0 if k % 2 == 0 else 16)) & 0xFFFF

def decode(rec):
    w = rec['record_words']; kind = rec['record_group']; w1 = w[1]
    pos = 2; req = []; forb = []
    if w1 & (1 << 24):
        h = half(w, pos, 0); r, f = h >> 8, h & 0xFF
        for k in range(r + f):
            (req if k < r else forb).append(half(w, pos, 1 + k))
        pos += (2 * (r + f) + 5) // 4
    dmode = (w1 >> 22) & 3; dword = None
    if dmode: dword = w[pos]; pos += 1
    rword = None
    if kind == 2: rword = w[pos]; pos += 1
    tset = None
    if 4 <= kind <= 7 and ((w1 >> 16) & 3) == 3: tset = w[pos:pos+4]; pos += 4
    flags = []
    for b in (29, 28, 27, 26):
        if w1 & (1 << b): flags.append((b, w[pos])); pos += 1
    terms = []; clauses = []
    if w1 & (1 << 25):
        counts = [(w[pos] >> (24 - 8 * c)) & 0xFF for c in range(4)] + [(w[pos+1] >> (24 - 8 * c)) & 0xFF for c in range(3)]
        pos += 2; k = 0
        for g in range(6):
            for n in range(counts[g]): terms.append((g, half(w, pos, k))); k += 1
        for cl in range(counts[6]):
            hd = half(w, pos, k); k += 1; its = []
            for nib in range(4):
                v = (hd >> (12 - 4 * nib)) & 0xF
                if v: its.append((v - 1, half(w, pos, k))); k += 1
            clauses.append(its)
        pos += (k + 1) // 2
    assert pos == len(w), (rec['event_number'], pos, len(w))
    return dict(kind=kind, param=(w1 >> 8) & 0xFF, sub=(w1 >> 16) & 3, fac=(w1 >> 18) & 0xF, dmode=dmode, dword=dword,
                rword=rword, tset=tset, flags=flags, req=req, forb=forb, terms=terms, clauses=clauses,
                lock=bool(w1 & (1 << 31)), edge=bool(w1 & (1 << 30)))

def cond(word):
    cls = word >> 28
    if cls == 0: return f"擲1000<{word & 0x3FF}（機率）"
    if cls == 1: return f"旗標{word & 0xFF}已設"
    if cls == 2: return f"寶物{it(word & 0xFF)} Flags bit0（已取得/事件記號）"
    if cls == 3:
        p, b = word & 0xFF, (word >> 8) & 0xFF
        if b in (254, 255): return f"{pn(p)}屬玩家勢力" + ("且未帶別支艦隊" if b == 254 else "")
        return f"{pn(p) if p<235 else '任何人'}職務={b}"
    if cls == 4: return f"寶物{it((word>>16)&0xFF)}在玩家/裝備中"
    if cls == 6: return f"日期字{word:#x}"
    if cls == 7:
        p, a, v = (word >> 16) & 0x1FF, (word >> 8) & 0xFF, word & 0xFF
        nm = {12: '說服標記', 29: '勢力', 10: '狀態', 11: '人物類型'}.get(a, f'屬性{a}')
        return f"{pn(p)} {nm} 比 {v}"
    if cls == 8:
        k, c, v = (word >> 24) & 15, (word >> 16) & 0xFF, word & 0xFFF
        if k == 0: return f"艦隊貨艙放商品{c}{comms.get(c,'')}的格數 比 {v}"
        return f"艦隊種類{k} 比 {v}"
    if cls == 9:
        byf = (word >> 24) & 1; i = (word >> 16) & 0xFF; k = (word >> 25) & 7; b = (word >> 8) & 0xFF; v = word & 0xFF
        who = fn(i) if byf else pn(i)
        if k == 1:
            loc = {0: f'城鎮{tn(v)}', 1: f'海域{v}', 2: f'大海域{v}', 3: '任一港'}[b & 3]
            return f"{who}艦隊在港於{loc}"
        return f"{who}艦隊狀態種類{k} b={b} v={v}"
    if cls == 10:
        f = (word >> 16) & 0x1F; k = (word >> 24) & 0xF; b = (word >> 8) & 0x1F
        if k == 0: return f"{fn(f)}存在(本據地≠98)"
        if k == 1: return f"{fn(f)}國庫 比 {((word>>3)&0x1FFF)*10**(word&7)}"
        if k == 2: return f"{fn(f)}宗主=={fn(b) if b<25 else '任意'}"
        if k == 3: return f"{fn(f)}與{fn(b)}外交狀態=={(word>>5)&7}"
        if k == 4: return f"{fn(f)}對{fn(b)}友好度 比 {word & 0x7F}"
        if k == 5:
            sub = (word >> 22) & 3; s = (word >> 13) & 7
            if sub == 1: return f"{fn(f)}是大海域{s}影響力第一名"
            if sub == 2: return f"{fn(f)}大海域{s}影響力 比 {(word&0x1FFF)*10}"
            if sub == 3: return f"{fn(f)}七海總影響力 比 {(word&0x1FFF)*10}"
        return f"勢力條件 k={k}"
    if cls == 11: return f"城鎮條件 {word:#x}"
    if cls == 12: return f"計謀清單 {word:#x}"
    if cls == 13:
        slot = (word >> 24) & 3
        if word & (1 << 16): return f"暫存槽{slot}記的日子到今天已過天數 比 {word & 0xFFFF}（未設→結果0）"
        return f"暫存槽{slot}值 比 {word & 0xFFFF}"
    if cls == 14: return f"遺跡{word & 31}已探索"
    return f"類別{cls}預設1"

def place(d):
    k = d['kind']
    if k in (0, 8): return f"{KIND[k]} {vill.get(d['param'], d['param']) if k==8 else d['param']}"
    if k in (1, 2, 3): return f"{KIND[k]} 參數{d['param']}(sub{d['sub']}:0指揮官/1勢力/2船型)"
    s = KIND[k]
    if k == 7: s += f" {FAC[d['fac']] if d['fac']<12 else d['fac']}"
    if d['sub'] == 0: s += " 任一城鎮" if d['param'] == 255 else f" {tn(d['param'])}"
    elif d['sub'] == 1: s += f" 海域{d['param']}({areas[d['param']]['name']})"
    elif d['sub'] == 2: s += f" 大海域{d['param']}"
    else: s += " 城鎮集合"
    return s

def trig_text(e):
    rec = T['records'][e - 1]; d = decode(rec)
    out = [f"E{e} [{place(d)}] lock={d['lock']} edge={d['edge']} words={rec['record_words']}"]
    if d['req']: out.append("  前置(已完成): " + ", ".join(f"E{x+1}" for x in d['req']))
    if d['forb']: out.append("  禁止(未完成): " + ", ".join(f"E{x+1}" for x in d['forb']))
    if d['dmode']: out.append(f"  日期 mode{d['dmode']} {d['dword']:#010x}")
    if d['rword'] is not None: out.append(f"  結果字 {d['rword']:#010x} 允許結果 {[r for r in range(4) if d['rword'] & (1 << (31 - r))]}")
    if d['tset']:
        ts = [t for t in range(128) if d['tset'][3 - t // 32] & (1 << (t % 32))]
        out.append("  城鎮集合: " + ",".join(tn(t) for t in ts if t in towns))
    for b, wd in d['flags']:
        fl = [(wd >> (8 * i)) & 0xFF for i in range(4)]; fl = [f for f in fl if f != 0xFF]
        out.append(f"  旗標集合 bit{b}({ {29:'全設',28:'至少一',27:'全未設',26:'非全設'}[b] }): {fl}")
    for g, idx in d['terms']:
        out.append(f"  池[{idx}]={POOL[idx]:#010x} 組{g}{GRP[g]}: {cond(POOL[idx])}")
    for cl in d['clauses']:
        out.append("  OR{ " + " | ".join(f"池[{idx}] 組{g}{GRP[g]}: {cond(POOL[idx])}" for g, idx in cl) + " }")
    return "\n".join(out)

def effect(word):
    cls = word >> 28; sub = (word >> 24) & 0xF; b2 = (word >> 16) & 0xFF; low = word & 0xFFFF
    if cls == 0: return f"旗標{low & 0xFF} ← {(word>>16)&1}"
    if cls == 1: return f"寶物{it(low&0xFF)} Flags bit0 ← {(word>>16)&1}"
    if cls == 2: return f"人物{pn(word&0xFF)} {'加入' if (word>>16)&1 else '離開'}"
    if cls == 3: return f"寶物{it(b2)} {'給玩家' if low&0xFF else '收走'}"
    if cls == 5: return f"**過 {low} 天**"
    if cls == 6:
        k, v = low >> 8, low & 0xFF
        return f"人物{pn(b2)} 屬性{k} 值{v}"
    if cls == 7: return f"主角艦隊 sub{sub} b2={b2} amt={(low if low<32768 else low-65536)}" + (f" 商品{comms.get(b2,'')}" if sub==0 else '')
    if cls == 8: return f"人物/勢力艦隊 sub{sub} 對象{b2} low={low:#x}"
    if cls == 9:
        if sub == 0: return f"勢力{fn(b2)} 消滅"
        if sub == 1:
            m = (word >> 3) & 8191
            if m & 4096: m -= 8192
            return f"勢力{fn(b2)} 國庫 {m*10**(word&7):+}"
        if sub == 2: return f"勢力{fn(b2)} 宗主←{low>>8}"
        if sub == 3: return f"勢力{fn(b2)} 與{low>>8} 外交←{(low&0xFF)>>5}"
        if sub == 4:
            d = low & 0xFF; d = d - 256 if d > 127 else d
            return f"勢力{fn(b2)} 對{low>>8} 友好{d:+}"
        if sub == 7:
            reg = low >> 13; d = low & 0x1FFF; d = d - 0x2000 if d >= 0x1000 else d
            return f"勢力{fn(b2)} 大海域{reg} 影響力{d*10:+}"
        return f"勢力{fn(b2)} sub{sub} low={low:#x}"
    if cls == 10:
        if sub == 0:
            d = low & 0xFF; d = d - 256 if d > 127 else d
            return f"城鎮{tn(b2)} 勢力{low>>8} 佔有率{d:+}"
        if sub == 2: return f"城鎮{tn(b2)} 設施{FAC[(low>>8)&0xF]} ← {'開' if low&1 else '關'}"
        if sub == 3: return f"寶物{it(low)} 放到城鎮{tn(b2)}"
        return f"城鎮{tn(b2)} sub{sub} low={low:#x}"
    if cls == 11: return f"加計謀 {word:#x}"
    if cls == 12:
        slot = (word >> 24) & 3
        if word & (1 << 23): return f"暫存槽{slot} ← 今天日序"
        c = word & 0x1FFFF
        if c & 0x10000: c -= 0x20000
        if word & (1 << 22): return f"暫存槽{slot} ← {c}"
        return f"暫存槽{slot} += {c}"
    return f"類別{cls} {word:#x}"

def script_text(e):
    seg = S['segments'][e - 1]; out = [f"--- S E{e} ({seg['instruction_count']} 指令)"]
    for ins in seg['instructions']:
        c = ins['code']; i = ins['i']
        if c == '2.0':
            out.append(f"  i{i} say {ins.get('speaker_name','')}: {X.get(ins.get('text',''),'')[:50]}")
        elif c in ('1.1', '1.2'):
            out.append(f"  i{i} 選擇: " + " / ".join(f"[{k}]{X.get(o,o)}" for k, o in enumerate(ins['options'])))
        elif c == '4.0':
            out.append(f"  i{i} 條件 {ins['word']:#010x}: {cond(ins['word'])}")
        elif c == '4.1':
            out.append(f"  i{i} 測記錄 E{ins['flag_id']+1} 已完成")
        elif c.startswith('0.') and ins['op'] == 'skip_ahead':
            out.append(f"  i{i} 跳 {ins['when']} → i{ins['to_index']}")
        elif c == '0.0':
            out.append(f"  i{i} {'結束並改寫記錄事件號→'+str(ins['to_index']&0x7FFF) if ins['op']=='jump' else '結束'}")
        elif c == '5.0':
            out.append(f"  i{i} 改世界 {ins['word']:#010x}: {effect(ins['word'])}")
        elif c in ('6.2', '6.4', '6.5', '6.6', '6.3', '6.1'):
            out.append(f"  i{i} {c} {ins['op']} arg={ins.get('arg')}")
    return "\n".join(out)

if __name__ == '__main__':
    targets = evs or range(1, 307)
    for e in targets:
        print(trig_text(e))
        if show_scripts: print(script_text(e))
        print()
