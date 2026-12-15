import csv,gzip,json,collections,sys
from pathlib import Path
tape=Path(sys.argv[1]) if len(sys.argv)>1 else Path('../bot02-ref/formal/submissions/20261215_A_94082_bot01_r1/run.tape.jsonl.gz')
rows=[json.loads(l) for l in gzip.open(tape,'rt')]
a=rows[1:-1]; by={r['n']:r for r in a}
assert len(a)==85571 and a[-1]['tick']==94082 and rows[-1]['rs']=='fe6a55452ffa1ffe'
prev=0
elapsed=[]
for row in a:
    t=row['tick']; assert t>=prev
    c='sail_tagged' if row.get('act')=='SailStep' and row.get('sea') else 'other_time'
    if t>prev: elapsed.append((prev,t,c))
    prev=t
def count(x,y):
    d=collections.Counter()
    for u,v,c in elapsed:
        z=max(0,min(v,y)-max(u,x))
        d[c]+=z
    return d['sail_tagged'], d['other_time']
def day(t):return f'{t//48}+{t%48}'
# Public worklogs label endpoints; ticks are exact ops, not inferred water-grid boundaries.
cross=[
 ('EA→SEA; T55→T81',1323,1887),
 ('SEA→India; T47→T42',2622,3376),
 ('India→Africa; T42→T37',4721,5114),
 ('Africa→Mediterranean; T32→T30',7702,8221),
 ('Mediterranean→North; T13→T4',15988,16459),
 ('North→Mediterranean; T0/E257→T11',18529,18901),
 ('Mediterranean→Africa; T11→T32',18901,19298),
 ('Africa→New World; T32→T71',20529,21105),
 ('New World→North; T63→V13→T0',42819,44292),
 ('North→Africa; T0→T32',52788,53507),
 ('Africa→India; #150 sea find→T39',66521,66898),
 ('India→SEA; T76→T80',73563,74070),
 ('SEA→EA; #152 sea find→T60',88224,89113)]
sail_other=[
 ('First #21 southern approach: exact T32 to public sea find and back T32',19298,20529),
 ('West Africa to East Africa (same region), T29 departure after E99 → T35',57082,58210),
 ('New World south loop: T69 to Callao V17',36755,38375),
 ('New World south loop: V17 to T69/E128',38375,41055),
 ('T69/E128 to actual #154 (same region)',41055,42570),
 ('Med mandatory E92/E93 T22→T12→T22',13788,15147),
 ('EA story local: Osaka first to Macau and back to Osaka',89889,90846),
 ('EA story local: Osaka second to Korf and back through Korean coast to Hangzhou',90846,93319),
 ('New World first confirmed T71 through proof (contains South loop above)',21105,42570),
 ('All first sail extract, strict definition',0,94082)]
lines=[]
print('verified point groups')
for label,x,y in cross+sail_other:
    s,n=count(x,y); assert s+n==y-x
    lines.append((label,x,y,day(x),day(y),s,n,s/48,n/48))
    print(f'{label}: {day(x)}–{day(y)} sailing {s}={day(s)} other {n}')
ss=sum(count(x,y)[0] for _,x,y in cross); non=sum(count(x,y)[1] for _,x,y in cross); whole=count(0,94082)[0]
print(f'CROSS {ss} {day(ss)} other {non}; OUTSIDE BOUNDARY {whole-ss} {day(whole-ss)}; total {whole} {day(whole)}')
with open(Path(__file__).with_name('windows.csv'),'w') as f:
 w=csv.writer(f);w.writerow(['window','tick_start','tick_end','D_start','D_end','sail_ticks','other_ticks','sail_days','other_days']);w.writerows(lines)
