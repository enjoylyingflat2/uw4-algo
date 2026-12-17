#!/usr/bin/env python3
# Post-run read only: no replay and no world access.
from pathlib import Path
import json,re,sys
folder=Path(sys.argv[1] if len(sys.argv)>1 else 'evidence-r77')
lines=(folder/'full.log').read_text().splitlines()
exit_code=int((folder/'exit-code.txt').read_text().strip())
finish=[]
for row in lines:
 m=re.fullmatch(r'\[FINISH\] tick=(\d+) rs=([a-f0-9]+) seven=True E54=True E56=True title=True',row)
 if m:finish.append((int(m[1]),m[2]))
result=[json.loads(row[12:]) for row in lines if row.startswith('RESULT_JSON:')]
tail=[]
for row in lines:
 if row.startswith('[R54] ') and '"reason":"split seg5_end"' in row:
  tail.append(json.loads(row[row.index('{'):]))
ok=False
if exit_code==0 and len(finish)==len(result)==len(tail)==1:
 t,rs=finish[0]; z=result[0]; end=tail[0]
 certs=end.get('certs',[])
 ok=z.get('ok') is True and z.get('seed')==503003 and t==z.get('tick')==48*z['day']+z['remTick'] and end.get('rules')==rs\
   and end.get('screen')=='TitleView' and all(end.get(k) is True for k in ('E54','E56','title'))\
   and len(certs)==7 and all(c.get('held') is True for c in certs) and sorted(c.get('id') for c in certs)==list(range(148,155))
 r72_ops=re.search(r'^\[R54\] t=(\d+) n=(\d+) campaign milestone \{"reason":"split seg5_end"',next(row for row in lines if row.startswith('[R54] ') and '"reason":"split seg5_end"' in row))
 ok=ok and r72_ops is not None and int(r72_ops[1])==t and int(r72_ops[2])==z['ops'] and end['gold']==z['gold']
 if ok: print(json.dumps({'complete':True,'exit':exit_code,'t':t,'n':z['ops'],'D':z['day'],'rem':z['remTick'],'gold':z['gold'],'sig':rs,'vsR71':t-52852,'sec':z['sec'],'notape':True}))
if not ok:
 print(json.dumps({'complete':False,'exit':exit_code,'finish_rows':len(finish),'result_rows':len(result),'title_proof_rows':len(tail),'actual_last':lines[-1][:480] if lines else None,'notape':True}))
