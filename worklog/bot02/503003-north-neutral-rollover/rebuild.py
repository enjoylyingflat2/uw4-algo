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
x=extend(b,41380,'rollover.delta.jsonl.gz',
    '5d3ff31f1642c68cce3aa6459d3074c2ec240e9ca94b6f8bbf2252acff97ebfa',
    '5cc0f3bf399e1c6767d046ec63b983eb0b2f5d03e5572a500b853f565d0aeda2',
    'efd93ad95c828113f791e6c42ceb35da1ab6d4b923306f1c0f4bbb8b1d2520dd','rollover.jsonl')
y=extend(x,41737,'limit.delta.jsonl.gz',
    '360ebfe1ff8c56867ee2ef4ef25393c97dbc05341bc2bc55f148a39ea5e02bb4',
    '6126d48d0398ea80d219bd95b0f17cdbf2f4b6edaeaeeff102413c88e42e0bc2',
    '6bba647dc0d3e3e13c40b961f123dd6a664f4eb00b5172111a9352acc040599a','limit.jsonl')

z=extend(y,41819,'single-port.delta.jsonl.gz',
    'a33a06f447ec60f1e65c2bf89a7501b8537fc25af7047db0afac5b6ed90f4fa1',
    '532bd9f12ee055fab8eca279dc727733d13d056c99a7e05274929a5caece39af',
    'cda4434e085fc0321c324b05d8f7c766f4c1968cdc352e30e57cfde7bb786ee5','single-port.jsonl')
u=extend(z,41872,'dissolved.delta.jsonl.gz',
    '07f65cf43bde62578ac00ad0c6835825545d14c4be03aeb73f061a692e35b0c0',
    '1974acd28ec56131d2205aadf85db00fb16597e0d9a43b05c04e51ee2ca0f45a',
    'fa20a5fb0af502b58cdab30ac72b4a2c28497fce8fb3b462e7b65c38224c83b8','dissolved.jsonl')
v=extend(u,41992,'north-proof.delta.jsonl.gz',
    'fd692df3987a0b6e7d1e4972bdbf029472fd2bd1ada07c7f64d0a8f2ac54b766',
    'bfdfd260a8c43ef27c5052a2ec48abc1e78a1d34114bb50d5a00e41e6990afa3',
    '5da8afc5bd9eb4ac4f8038999bc545103642f3deb36d0750113f2909f132a1e3','north-proof.jsonl')
extend(v,44596,'stockholm.delta.jsonl.gz',
    'f74e7b196a7c2c50c217d4bfd4e15caaae6f01033154d1d931d6b64cf445dfc8',
    '16da579fcfebeb084c55a60acd633cb412d60f1822469f3d42012542d764d9c6',
    '092913dec130f0809113101937157e980cb65e59ea45ea71a7a179301fc7e2ed','stockholm.jsonl')
