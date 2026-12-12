#!/usr/bin/env python3
"""Build the submission tables from a finished uw4-video-tape/1 tape (duet/huamei-a).

usage: mkpkg.py run.tape.jsonl outdir [scan.txt]

Writes outdir/a_compliance.csv, a_steps.md, segments.csv and prints counts for summary.json.

How a_compliance.csv is counted (README section 2):
- The tape is cut into units. A unit starts at a player op that does something on its own
  (see COUNTED below) and runs until the next such op; dialog pages ('d'), yes/no answers ('y')
  and pure UI steps (NAV) belong to the unit before them and are not counted separately.
- A unit is zero-tick when WorldTick is the same before its first op and after its last op.
  Sailing, inn stays and investments (which end the day) pass ticks, so they never count.
- Quantity steps inside one trade / remodel screen (BuySpecialty, MoveCargoToSell, RemodelAction ...)
  are part of the one ConfirmX that closes it.
- The crew-allocation screen (OpenCrewAlloc/AdjustCrewAlloc/ConfirmCrewAlloc) is the screen the game
  opens after hiring, buying a ship or leaving port; it rolls nothing and is not counted on its own.
- Investments: the palace menu choice is the start; the amount pad and dialogs belong to it.
  An investment ends the day, so it is never zero-tick.
- Group = (action, purpose). action is the act name, with the menu index for menus and the
  screen it was pressed on for ChooseMenuItem. purpose is the route step (goal) the op served.
"""
import csv, json, re, sys, collections, os

# A unit starts at one of these (the player chooses to do something), and takes in the dialog pages,
# yes/no answers and sub-choices that follow it, until a screen change (NAV) or the next start.
START_MENUS = {'SelectTavernMenu': {0, 1, 2, 3}, 'SelectGuildMenu': {2, 3, 4}, 'SelectInnMenu': {0, 1}}
START_ACTS = {'ConfirmTrade', 'ConfirmRemodel', 'OpenExplore',
              'ConfirmDockShipSwap', 'ConfirmShipName'}
# ChooseMenuItem starts a unit only on these screens (index -> what it is); elsewhere it is a sub-choice.
START_SCREENS = {'Menu/PalaceMenu': {0, 1, 2, 3, 4, 5, 6}, 'Menu/VillageMenu': {0, 1, 2, 3}, 'Menu/PlazaMenu': {0, 1, 2, 3, 4, 5, 6}}
CONT_ACTS = {'AdvanceDialog', 'ChooseMenuItem', 'CommercialInvest', 'SelectPerson'}


def screen(fs):
    m = re.search(r'\|p([^|]+)', fs or '')
    return m.group(1) if m else '?'


def starts_unit(o, prev_fs):
    a = o.get('act')
    if o.get('k') != 'a' or a is None:
        return False
    if a in START_MENUS:
        return o['args'].get('Index') in START_MENUS[a]
    if a == 'ChooseMenuItem':
        return o['args'].get('Index') in START_SCREENS.get(screen(prev_fs), ())
    return a in START_ACTS


def continues(o):
    return o.get('k') in ('d', 'y') or o.get('act') in CONT_ACTS


def label(o, prev_fs):
    a = o['act']
    if a in START_MENUS:
        return f"{a}#{o['args'].get('Index')}"
    if a == 'ChooseMenuItem':
        return f"ChooseMenuItem#{o['args'].get('Index')}@{screen(prev_fs)}"
    return a


def main():
    tape, out = sys.argv[1], sys.argv[2]
    os.makedirs(out, exist_ok=True)
    head, ops, end = None, [], None
    with open(tape, encoding='utf-8') as f:
        for line in f:
            o = json.loads(line)
            t = o.get('t')
            if t == 'head': head = o
            elif t == 'op': ops.append(o)
            elif t == 'end': end = o
    assert head and end, 'tape must have head and end'
    assert [o['n'] for o in ops] == list(range(1, len(ops) + 1)), 'ops must be numbered 1..N'
    assert end.get('ops') == len(ops), f"end.ops {end.get('ops')} != {len(ops)}"

    # ---- units and compliance groups
    units = []  # (start_index, end_index)
    fs = lambda i: ops[i - 1].get('fs') if i > 0 else head.get('fs0')
    st = [starts_unit(o, fs(i)) for i, o in enumerate(ops)]
    for i in range(len(ops)):
        if not st[i]:
            continue
        k = i
        while k + 1 < len(ops) and not st[k + 1] and continues(ops[k + 1]):
            k += 1
        units.append((i, k))
    groups = collections.OrderedDict()
    purposes = collections.OrderedDict()
    for i, k in units:
        o = ops[i]
        before = ops[i - 1]['tick'] if i > 0 else 0
        if ops[k]['tick'] != before:
            continue
        act = label(o, fs(i))
        purpose = o.get('goal') or o.get('phase') or ''
        pid = purposes.setdefault(purpose, f"P{len(purposes) + 1:03d}")
        groups.setdefault((act, pid, purpose), []).append(o['n'])
    over = 0
    with open(os.path.join(out, 'a_compliance.csv'), 'w', newline='', encoding='utf-8') as f:
        w = csv.writer(f)
        w.writerow(['action', 'purpose_id', 'purpose', 'first_op', 'last_op', 'count', 'op_ids'])
        for (act, pid, purpose), ns in groups.items():
            w.writerow([act, pid, purpose, ns[0], ns[-1], len(ns), ' '.join(map(str, ns))])
            if len(ns) > 20:
                over += 1
                print(f"OVER20 {act} | {purpose} | {len(ns)}")
    print(f"groups={len(groups)} over20={over} max={max((len(v) for v in groups.values()), default=0)}")

    # ---- a_steps.md: one line per run of the same goal
    lines = ['# a_steps：照帶子按的操作表（由 duet/tools/mkpkg.py 從正式帶產生）', '',
             '每一段：步號範圍、遊戲日、這段要做的事、這段按了什麼。航行段的「轉向」是每刻按左右舵的次數，',
             '「前進刻數」是讓船往前走的刻數；實際每一步的舵角與刻數照帶子原樣按。', '']
    i = 0
    while i < len(ops):
        g = ops[i].get('goal')
        j = i
        while j + 1 < len(ops) and ops[j + 1].get('goal') == g:
            j += 1
        c = collections.Counter()
        ticks = 0
        for o in ops[i:j + 1]:
            a = o.get('act') or {'d': '翻對話', 'y': '回答是／否'}.get(o.get('k'), o.get('k'))
            c[a] += 1
            if a == 'SailStep':
                ticks += o['args'].get('Ticks', 0)
        desc = '、'.join(f"{a}×{n}" for a, n in c.most_common(8))
        if ticks:
            desc += f"（前進 {ticks} 刻）"
        lines.append(f"- 步 {ops[i]['n']}–{ops[j]['n']}，第 {ops[i]['day']}–{ops[j]['day']} 天：{g}。{desc}")
        i = j + 1
    with open(os.path.join(out, 'a_steps.md'), 'w', encoding='utf-8') as f:
        f.write('\n'.join(lines) + '\n')

    # ---- segments.csv from scan output (first item/event ops) plus goal changes
    seg = []
    if len(sys.argv) > 3:
        for line in open(sys.argv[3], encoding='utf-8'):
            m = re.match(r'first (\S+) op=(\d+) day=(\d+) tick=(\d+) gold=(\d+)', line)
            if m:
                name = {'item148': '北海霸者之證 #148', 'item149': '地中海霸者之證 #149', 'item150': '非洲霸者之證 #150',
                        'item151': '印度洋霸者之證 #151', 'item152': '東南亞霸者之證 #152', 'item153': '東亞霸者之證 #153',
                        'item154': '新大陸霸者之證 #154'}.get(m[1], m[1])
                seg.append([int(m[2]), int(m[3]), int(m[4]), '取得 ' + name if m[1].startswith('item') else '事件 ' + m[1], int(m[5])])
    seg.sort()
    with open(os.path.join(out, 'segments.csv'), 'w', newline='', encoding='utf-8') as f:
        w = csv.writer(f)
        w.writerow(['op', 'day', 'tick', 'event', 'gold', 'influence', 'ships_crew', 'note'])
        prev = 0
        for op, day, tick, ev, gold in seg:
            w.writerow([op, day, tick, ev, gold, '', '', f'距上一個里程碑 {day - prev} 天'])
            prev = day

    dice = sum(1 for o in ops if o.get('phase') == '推骰')
    print(json.dumps({'ops': len(ops), 'dice_ops': dice, 'end_tick': end.get('tick'), 'last_op_tick': ops[-1]['tick'],
                      'data': head.get('data'), 'commit': head.get('commit'), 'seed': head.get('seed')}, ensure_ascii=False))


if __name__ == '__main__':
    main()
