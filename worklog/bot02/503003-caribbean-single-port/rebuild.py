from pathlib import Path
import gzip,hashlib,json
here=Path(__file__).resolve().parent
def root(k):return here.parent/('503003-'+k)
d=root('malacca-light-fleet')
r=gzip.decompress((d/'fleet.jsonl.gz').read_bytes()).splitlines(True)
for block in """malacca-light-fleet 2933 calicut 3888 basra 4902 eagle 5510 mogadishu 5952 mozambique
africa-west 6077 light-intercept 6840 light-t29-main 8278 light-lisbon 9654 light-madeira-lisbon 10071 light-madeira-ceuta 10381 light-madeira-genoa 11151 light-madeira-t23-rumors 11850 light-madeira-t25-treasures 12529 light-madeira-t25-sales 12719 light-madeira-cyprus 13103 light-madeira-athens 13427 light-madeira-levant 13986 light-madeira-med-rank-first 14693 light-madeira-istanbul-ready 15239 ceuta-west-pass 16764 light-madeira-med-proof 17229 light-madeira-seville 17746 light-nantes-london 19113 light-london-treasure 20236 light-london-lime-rumor 20723 light-sao-tome-lime
early-west 22211 veracruz-three-fleet-floor
jamaica-first 25543 jamaica-monthly-target 26486 merida-pass-by-siege
havana-prep 27641 havana-crew-and-necklace-rumor 29870 all-three-treasures-sold 33856 e298-buffer-1 35732 e249-veracruz-payment 36510 london-via-azoros-loan-start
north-port-prefill 38700 neutral-port-prefill-and-174
north-truce-window 41215 truce-window""".splitlines():
 k,*p=block.split()
 for n,name in zip(p[0::2],p[1::2]):
  x=gzip.decompress((root(k)/(name+'.delta.jsonl.gz')).read_bytes()).splitlines(True)
  assert len(r)>=int(n) and json.loads(x[0])['n']==int(n),(n,name,len(r))
  r=r[:int(n)]+x
tail=(root('north-truce-window')/'README.md').read_text().split('```json\n')[1].split('\n')[0]
b=b''.join(r)+tail.encode()+b'\n'
s=hashlib.sha256(b).hexdigest()
print('size',len(r),s)
assert s=='4ba7736577d27b23cd8b9c2f7939105e74c4f5c75bb5d391b50333dfcc4a3f61'
Path("proof.jsonl").write_bytes(b)
def extend(src,n,name,prefix,delta_sha,full,dest):
    header=b''.join(src.splitlines(True)[:n+1])
    assert hashlib.sha256(header).hexdigest()==prefix
    delta=gzip.decompress((here/name).read_bytes())
    assert hashlib.sha256(delta).hexdigest()==delta_sha
    rows=delta.splitlines()
    assert json.loads(rows[0])["n"]==n+1
    assert json.loads(rows[-1])["ops"]==n+len(rows)-1
    data=header+delta
    assert hashlib.sha256(data).hexdigest()==full
    Path(dest).write_bytes(data)
    print(dest,full)
    return data

# Branch at D575+10. No result from the later Northern proof enters the new state.
caribbean=extend(b,29362,'f19.delta.jsonl.gz',
    '33f774887a94d9544a7d7ac8e50689bbb4bac0d24f99010fc2f8a28f1bbd622b',
    'bc9599921e499c37f887be5ab7c5b8757a5ac96f8003bd4fd6f9ec6fdbd6223c',
    'afeeddbd1bddc0812df898ff98bae1597608e24ae2c8d98a7d4ee8c60aec4ce0','f19.jsonl')
for n,tick,sig in [(29362,27610,'6b9c3aa681c5d7c2'),(29419,27850,'9c2babe172b4cd2e'),
                   (29778,28176,'c5b879db955e9e58'),(29943,28268,'3f99a554b6984e04'),
                   (30018,28604,'040985695a6e4f2d'),(30404,28902,'d871119c8f35157e'),
                   (30513,29027,'f03c33c5b7f75b91'),(30528,29075,'1a26b2feef490d15')]:
    row=json.loads(caribbean.splitlines()[n])
    assert (row['n'],row['tick'],row['rs'])==(n,tick,sig)
print('OK: 8 checkpoints, n30528. Run pinned CLI to verify gameplay.')
