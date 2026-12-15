"""Build metadata and conservative zero-tick groups from the unmodified final tape."""
import csv,gzip,hashlib,json,re
from pathlib import Path
p=Path(__file__).resolve().parent
raw=gzip.decompress((p/'run.tape.jsonl.gz').read_bytes())
records=[json.loads(x) for x in raw.splitlines()]
head,*ops,tail=records
by={a['n']:a for a in ops}
assert len(by)==tail['ops']==85571 and all(a['ok'] and a.get('rs') and a.get('fs') and a['n']==i for i,a in enumerate(ops,1))
assert tail['rs']=='fe6a55452ffa1ffe' and 'TitleView' in tail['fs']
# BOT02 same prefix milestone maps each sea search to an item. For each,
# pinned SeaSearchFlow.ClaimAsync sets possession when the card closes, not
# when OpenExplore starts, it says yes, or the +influence message is dismissed.
checkpoints={149:17228,154:44040,148:51615,150:61641,151:66871,152:78944,153:85018}
proofs={}
for item,done in checkpoints.items():
    op=done-1
    a,b=by[op],by[op-1]
    assert a['act']=='AdvanceDialog' and a['rs']!=b['rs'] and a['tick']==b['tick']==by[done]['tick']
    assert by[op-3]['act']=='OpenExplore' and by[op-2]['k']=='y'
    proofs[item]={'op':op,'day':a['tick']//48,'tick':a['tick']}
summary=dict(hero=head['hero'],version='A',days=tail['days'],tick=ops[-1]['tick'],
    seed=head['seed'],game_repo_commit=head['commit'],
    rules_commit='20e6694debadd3404d6cff7c8889d62b432ae3ad',
    rules_commit_evidence='BOT01 continuation kickoff main; offline starter checkout was f080656552071dbd78c560bff6421528de5dc1d3',
    data_fingerprint=head['data'],tape='run.tape.jsonl.gz',ops=len(ops),
    dice_ops=sum(x.get('phase')=='推骰' for x in ops),proofs=proofs,
    compute='Dot Linux cloud, .NET 10.0.404; .NET runtime per leg recorded, aggregate CPU-hours not measured, excludes BOT02 inherited computation',
    author='bot01/huamei-a (derivative of BOT02 Title503003 prefix, not an independent BOT01 opening)',
    reference_prefix=dict(commit='f17a7b636f2f57894aed8d93ed6281abfe75a626',ops=76459,rule_sig='10d89d00fe4c6c79'),
    tape_sha256=hashlib.sha256(raw).hexdigest(),end_rule=tail['rs'])
(p/'summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
# No freely-entered goal/doing text is consulted. Count at initiation and use the
# return to the initiating interface as settlement. Conservatively combine ALL
# searches other than the seven independently item-mapped ones; likewise all
# regions for drinking and treating, so geography cannot manufacture a reset.
proof_starts={entry['op']-3:item for item,entry in proofs.items()}
groups={}
for i,a in enumerate(ops):
    act,arg=a.get('act'),a.get('args',{})
    prev=ops[i-1] if i else head
    fs=prev.get('fs','')
    if act=='OpenExplore':
        item=proof_starts.get(a['n'])
        purpose=f'proof-{item}' if item else 'all-other-searches'
        desc=f'實拿霸者之證 #{item}' if item else '其餘海搜全局合併（各寶物未分組，保守上界）'
        marker='pAction/OceanSceneView'
    elif act=='SelectTavernMenu' and arg.get('Index') in (0,1,2) and 'pMenu/TavernMenu' in fs:
        ix=arg['Index']; purpose={0:'all-drink',1:'all-treat',2:'all-recruit'}[ix]
        desc={0:'喝一杯／邀請，全港累計',1:'請喝酒，全海域合計',2:'募集水手，全港累計'}[ix]
        marker='pMenu/TavernMenu'
        act=f'{act}({ix})'
    elif act=='ChooseMenuItem' and 'pMenu/PlazaMenu' in fs and arg.get('Index')!=7:
        purpose,desc,marker='all-plaza-repeat','廣場一切非離開的選項，全港合計','pMenu/PlazaMenu'
    else:
        continue
    settles=next((q for q in ops[i:i+100] if marker in q.get('fs','') and '|dq0' in q['fs']),None)
    if settles is not None and settles['tick']>a['tick']: continue
    groups.setdefault((act,purpose,desc),[]).append(a['n'])
with (p/'a_compliance.csv').open('w',newline='',encoding='utf-8') as f:
    out=csv.writer(f);out.writerow(['action','purpose_id','purpose','first_op','last_op','count','op_ids'])
    for (act,purpose,desc),ids in sorted(groups.items()):
        assert len(ids)<=20,(act,purpose,ids)
        out.writerow([act,purpose,desc,min(ids),max(ids),len(ids),' '.join(map(str,ids))])
for a in ops:
    assert a.get('act') not in ('SelectAutoSailTarget','ConfirmAutoSailMove','SelectSaveLoadSlot')
    assert a.get('act')!='SailStep' or a.get('args',{}).get('FramePhase') is None
assert not any('pMenu/PlazaMenu' in ops[i-1].get('fs','') and a.get('act')=='ChooseMenuItem' and a.get('args',{}).get('Index')!=7 for i,a in enumerate(ops) if i)
