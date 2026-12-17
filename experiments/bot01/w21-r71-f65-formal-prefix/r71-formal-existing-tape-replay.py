#!/usr/bin/env python3
"""Approved continuation: preflight and official CLI on existing immutable recording; no recorder."""
import json, sys
from pathlib import Path
base=Path(__file__).resolve().parent
source=base/'r71-formal-sample.py'
preamble=source.read_text().split('\nmode=sys.argv[1]',1)[0]
old='    require(not result.exists(),\'result directory exists; preserve the first attempt\')'
new='    require(result.is_dir(),\'original sealed prefix result directory unavailable\')'
last="                    'missing signatures or labels')\n"
assert preamble.count(old)==preamble.count(last)==1
scope={'__file__':str(source)}
# Original approved launcher remains byte-identical. It already recorded successfully.
# Only fix structural validator accumulator; reuse original process/time limits and preflight.
exec(preamble.replace(old,new).replace(last,last+'            last=x\n'),scope)
require,sha=scope['require'],scope['sha']
require(sys.argv[1:]==['--only-official-replay'],'explicit continuation mode absent')
result=scope['result']
tape=result/'prefix.tape.jsonl'
frozen='1628b124771f713d8373faff2f269584aaff7a70edf485c937773e07b0fee57c'
require(sha(tape)==frozen,'original sealed tape SHA differs')
for name in ('tape-validation.json','replay.process.json','replay.stdout.txt','replay.metrics.json',
             'prefix.tape.selfreplay.txt','comparison.json','validator-continuation.json'):
    require(not (result/name).exists(),'possible previous validation/replay attempt '+name)
read=lambda p:json.loads(p.read_text())
record=read(result/'record.metrics.json')
proc=read(result/'record.process.json')
require(record['pid']==proc['pid']==28 and record['exit_code']==0 and not record['timed_out'],'initial recording not verified complete')
require(record['wall_s']<=300 and record['wait4_maxrss_kib']>0,'original recording metrics')
env=scope['preflight']()
struct=scope['validate'](tape)
require(struct['ops']==32768 and struct['bytes']==10334753 and struct['tail']['rs']=='06651b8d2f89aa08','unexpected original boundary')
write=scope['writej']
write(result/'tape-validation.json',struct)
write(result/'validator-continuation.json',{
  'source_sha256':sha(source),'outer_first_exit':1,'outer_first_report':'DENY tape bounded operation count',
  'cause':'last was initialized to None and the op branch lacked last=x',
  'original_tape_sha256':frozen,'record_restarted':False,'official_cli_previously_started':False,
  'correction':'set last=x after each independently validated op; run official CLI only on original tape',
})
print(f'existing prefix verified ops={struct["ops"]} bytes={struct["bytes"]} sha256={frozen}',flush=True)
scope['no_game']()
game=scope['game']; cli=scope['official']; runtime=scope['runtime']
replay=scope['child']('replay',[str(runtime),str(cli),'video-tape','--replay',str(tape)],game,env,900)
report=tape.with_suffix('.selfreplay.txt')
require(report.is_file(),'official replay report missing')
s=dict(l.split('=',1) for l in report.read_text().splitlines() if '=' in l)
end=struct['tail']
require(s['total']==s['matched']==str(struct['ops']) and s['first_diff'].strip()=='none','official CLI mismatch')
require(s['end_ok']=='True' and s['end_rule']==end['rs'] and s['end_flow']==end['fs'],'official tail mismatch')
require(sha(tape)==frozen,'input bytes changed during replay')
write(result/'comparison.json',{'record':record,'replay':replay,'official_cli':s,'verified':True,'completion':'PREFIX_NOT_FINISH'})
print('PASSED f65 official CLI for bounded prefix, not a race finish')
