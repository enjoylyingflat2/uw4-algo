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
caribbean=extend(b,29362,root('caribbean-single-port')/'f19.delta.jsonl.gz',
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

east=extend(caribbean,30528,root('caribbean-two-gates') / 'east.delta.jsonl.gz',
    'ce053e0fa9bb0d0b105c2af5fd6a17b2bd7830a45e445d207f1000d957f146ee',
    '1f3b37025a2382e1f9caa3d27a6acad302ef3606f01160791c101df57964e9be',
    '95713f9c1ad617d091dc7f45ede77cf5296b1c22561cea1dafa71a83c6b4a0f1','east.jsonl')
for n,tick,sig in [(31602,30135,'3088c0953d3a804e'),(32081,30548,'6c0df33d4e34423c'),
                   (33318,31907,'1bd5e871181f9e90'),(33703,32181,'8347b9f5c8b89707'),
                   (34214,32754,'de72fa13a2a1a535'),(34683,33055,'2b95e2cc6dd8505f'),
                   (34695,33151,'cb7c99aec11f6876'),(34963,33566,'99deb00272e46194')]:
    row=json.loads(east.splitlines()[n])
    assert (row['n'],row['tick'],row['rs'])==(n,tick,sig)
print('OK: 8 more checkpoints; n34963. Run pinned CLI to verify gameplay.')

ghost=extend(east,34963,root('caribbean-ghost')/'ghost.delta.jsonl.gz',
    '330632587158caf960753eaac857863c405874898dbd9da0d61d238927e70a92',
    '9c2857b8a998d779fc60205ea902dc89bdf33785abb278dd100433133134ed14',
    '0c6206a1e48bbefbb20039a6b2b7c94aff27cce8f94c2bbb5edea042ca2d6e0f','ghost.jsonl')
for n,tick,sig in [(34981,33566,'55bbd26358e5f5ec'),(34998,33566,'d3db9ddefcffd59e'),
                   (35090,34334,'d8ec54c8c7954d66'),(35133,34334,'723a3925f996a6a1'),
                   (35249,34430,'070df009fd96b872'),(35416,34596,'3efcdd40d5dbc010'),
                   (35417,34596,'23f1eaa1118599c0')]:
    row=json.loads(ghost.splitlines()[n])
    assert (row['n'],row['tick'],row['rs'])==(n,tick,sig)
print('OK: 7 more checkpoints; n35417. Run pinned CLI to verify gameplay.')

# Branch at n35249, first genuine E34 screen. The previous retreat is not carried over.
victory=extend(ghost,35249,root('caribbean-180')/'havana.delta.jsonl.gz',
    '7c28df109793cca6f917062e247b71571e33bfdee81c01860bc93899875c0ed3',
    '25d94032a0aaf38e70bf1e5e8dfa37c8df6dba967ceed18c9a0fe225a61e8fdc',
    '595f4ccf903c7c366d6705f028705427ec1431f93d7f5e3cb765628839d17f39','havana.jsonl')
for n,tick,sig in [(35469,34635,'ce50c403ca5bd830'),(35803,34944,'66bacf9790942741'),
                   (35881,35010,'af223f5b8508c7e3'),(36010,35118,'109df1e33450be5d')]:
    row=json.loads(victory.splitlines()[n])
    assert (row['n'],row['tick'],row['rs'])==(n,tick,sig)
for n,g in [(35962,211101),(35963,276101),(35985,276101),(35986,276101),(36008,276101),(36009,300101)]:
    assert json.loads(victory.splitlines()[n])['gold']==g
print('OK: n36010, T61. Run pinned CLI for gameplay and Program.cs for F1 and F3 balances.')


proxy=extend(victory,36010,root('caribbean-proof')/'proxy.delta.jsonl.gz',
    '29bc423d90e242319ea12b279504acca05ff98cd8ce9496ea5944fd150677b7e',
    '3fab52eaa9c9f103f40cda3ebff642f8417425cb507222eb8886157fc6385e9a',
    '6215118a51b0fa7d848cffdf7c5f7aa5ae8784b82cfe65c744b6d39de3b7792c','proxy.jsonl')
for n,tick,sig in [(36014,35166,'d1124dc3ec25e733'),
                   (36063,35550,'07932e6accedae2d'),
                   (36100,35646,'86921c2f2cc88bc3'),
                   (36140,35646,'db11b06eeda838a1'),
                   (36172,35646,'bc6c584be38be177'),
                   (37123,36480,'204498c6c59658c2'),
                   (37603,36883,'544013ad3db168bf'),
                   (38032,37294,'3c8a886a01579513'),
                   (38660,37832,'4c49f239673da9cf'),
                   (38714,37868,'dace56ebd0e0529c'),
                   (39385,38423,'47d4464ad30ceb73'),
                   (40271,39190,'6f1ea71466c960ac'),
                   (40488,39391,'7a73672662de39fa'),
                   (40952,39836,'92e634a5a9029a54'),
                   (41111,39981,'06145e8ffefd9e03'),
                   (42011,40752,'4acfef0fd333604c'),
                   (42289,40997,'0a4a325732cebc92'),
                   (42862,41482,'c50e9e091351c651'),
                   (44296,42735,'00ef720058e3ec99')]:
    row=json.loads(proxy.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)


twoproxy=extend(proxy,36140,root('dual-caribbean')/'twoproxy.delta.jsonl.gz',
    '957c4d141268a48eaa8893409d1ff1328ad5df617c7dcefed536305c0efae9a1',
    'ce1770f87e52bc4ef87463017481d9d3e44900fbd1c8d6f41066d7a5c119dd26',
    'd86c55a40a6c0426822ba8de4bfb8281ee9905bb9030c05ea6e59473aa58e28e','twoproxy.jsonl')
for n,tick,sig in [(36194,35934,'5cea098f46c44e56'),
                   (36202,35934,'89058a0d997c57de'),
                   (36275,35934,'e2c3db47eedee142'),
                   (37241,36755,'4a810316728cdc41'),
                   (39235,38375,'a984976fd9eaeacb'),
                   (40223,39182,'6d9b5cd0b2e5f2e6'),
                   (40274,39221,'dc05b0e0929c13fe'),
                   (41761,40536,'22471a033f2b49c8'),
                   (42409,41103,'464b215e0df9b12b'),
                   (44040,42570,'d6d3824bbe1c6ec6')]:
    row=json.loads(twoproxy.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

duallondon=extend(twoproxy,44040,root('dual-london')/'duallondon.delta.jsonl.gz',
    'ca0f5fb012de0cab0bab04fe09e10ee34fd4cb4e6b498bad7323444628d6f57f',
    '9b14bf2b3d35ddb16e0e9ddbfcd1f64825617e5b9aaf563196fdb5df2d51be30',
    '2995159ecfdf20b91388c73b75ebd0b9e1cc5a08b088d39acdb96c0b6fc21f9b','duallondon.jsonl')
for n,tick,sig in [(45012,43461,'84e199657335acd6'),
                   (46004,44292,'db4c7e8515f1c0c0'),
                   (47790,45723,'bd106f5a97576a14'),
                   (47874,45746,'7abb9a7e0d227af1'),
                   (47996,46178,'37d750853bd0b351'),
                   (48064,46610,'50f72babd87c5ac0'),
                   (48167,46946,'816ba3808fc76be0'),
                   (48240,47330,'06b90f74dde53d26'),
                   (48501,47901,'c75355662ef6e0d3'),
                   (48560,47939,'53ff6aa2ad7b4b99'),
                   (48910,48234,'9d971c7d5bcaca02'),
                   (48962,48522,'ca4c2e7f98100d02'),
                   (48968,48570,'f2c9ac42f2712ad7'),
                   (49050,48906,'7b0fe901272001ac'),
                   (49163,49482,'4e353de000782a32'),
                   (49716,49912,'2c94be75f45383a2'),
                   (50222,50304,'47e6aedd5cd5e71b'),
                   (50339,50377,'2de77bc78cfaf8a6'),
                   (50794,50736,'905d46905b11858f'),
                   (50924,50934,'203be654f28f2d06'),
                   (51228,51168,'252628c1a596d8e3'),
                   (51273,51192,'4bcc4140330c865d'),
                   (51615,51460,'a9159781f9680598')]:
    row=json.loads(duallondon.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualcargo=extend(duallondon,51615,root('dual-cargo')/'dualcargo.delta.jsonl.gz',
    '40229c5e4c11e22c7c16cd868a768ef664666f70a3dba1a4ba29b8a922c3cfdf',
    '532a31c600a9231615fde7a0402205da28502e4b783136ff4ffca4206163f894',
    '267fc46ee9f2f9822d7e985b2df77c7a077a7e312c065f5ee23d43488e7634b4','dualcargo.jsonl')
for n,tick,sig in [(52003,51729,'a549ae2cd7804298'),
                   (52369,52305,'781e768a85c3ef04'),
                   (52509,52426,'a6061e09337e0565'),
                   (52775,52788,'f9397cf85d3b0082'),
                   (53662,53507,'5ce0b733e774c039'),
                   (53715,53795,'e205bc1f42533193'),
                   (53982,54122,'3d2e8180ecbe9b5e'),
                   (54317,54513,'53f242d7db7d7410'),
                   (54425,55041,'261f7213b3e34206'),
                   (54493,55425,'04b21d464fb36493'),
                   (54814,56445,'242ddba16dc278cc'),
                   (55066,56901,'fe5aadb230d43b79'),
                   (55274,56986,'c2a8cd12dac2e44c')]:
    row=json.loads(dualcargo.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualmoz=extend(dualcargo,55274,root('dual-mozambique')/'dualmoz.delta.jsonl.gz',
    '213adb7e53a13e039a3e1eee622ff0857364e6ce18ef84ff95bf1517d7c3a4d4',
    '007a593c062dfb2f8ca57b312b88192586d0fe01cb0338b3936954f2293c08f7',
    'f5bdc004ced462afe15bbda162a0516c8ebaaafe91b18a36b8dcebb362eadb1f','dualmoz.jsonl')
for n,tick,sig in [(56792,58306,'bb4f583b16c781b8'),
                   (56856,58594,'06f06a42f5c5a8c7'),
                   (57363,59031,'8c5a458825ef280d'),
                   (57489,59415,'53319ce0d0d60cc3'),
                   (58043,60204,'f8d13ad0b9740c74'),
                   (58252,61260,'bf6d541bd3782ace'),
                   (58338,61644,'164a3ff2229a9532'),
                   (58483,61726,'0667eafa157195dc'),
                   (58907,62324,'feeb9456b7e9318f'),
                   (58985,62396,'96649717fa101d50'),
                   (59266,62993,'9ea5dca1093308e5')]:
    row=json.loads(dualmoz.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualsaf=extend(dualmoz,59266,root('dual-sofala')/'dualsaf.delta.jsonl.gz',
    '030a53e1cc684ef532ae4ce81413b43996cca38440ff357a71faeb4bae6a782b',
    'b79d59a1a848009b8c1e243b8492e2e82a82636fa3b1af6e29a6808f598b83db',
    'f211cb02b2e0fbd29c5fe22b58db23e2b07bf70e47a0ab9ffc3eb2b60af584b9','dualsaf.jsonl')
for n,tick,sig in [(59760,63419,'0959f0849b00ced2'),
                   (59819,63524,'e7deba77c991562a'),
                   (60030,63840,'43a45c9ef70aae8f'),
                   (60184,63932,'86c11014574658df'),
                   (60216,63956,'3db1b6ea584a63fe'),
                   (60326,64108,'b6439282a806c2e8'),
                   (60388,64348,'dcf8a3a4ba73577e'),
                   (60881,64799,'dadbd4890a49dfd2'),
                   (60988,65087,'f096d234306e1cba'),
                   (61036,65471,'d70b465184c12188'),
                   (61162,65759,'6fe590439caa0f7d'),
                   (61309,66239,'e1e8d2773b754f27'),
                   (61641,66521,'f25a3c9233ea915b')]:
    row=json.loads(dualsaf.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualind=extend(dualsaf,61641,root('dual-india')/'dualind.delta.jsonl.gz',
    'd3396cb9a8fc259348fb97a3a3c053f27440fd4eb45fe90e2690b7e062442d4f',
    '0875e0aa087a33fdbc33014bcde19eaf25b3eabf4f0e7e6eceb5cece06688d79',
    '17c97ba92f8c2e1362e4817970576195ac092fb7c21f1a4f88722c27993f54b4','dualind.jsonl')
for n,tick,sig in [(62102,66898,'61fad9fda0bf6998'),
                   (62529,67268,'8a197b5576284236'),
                   (62929,67585,'10995bf65a823085'),
                   (63328,67987,'6fdb15a44a68999a'),
                   (63798,68390,'11053866db01153a'),
                   (63810,68438,'4ac54f87d150e15e'),
                   (63882,68918,'5a62143425012c83'),
                   (63955,69158,'a9d2f4876b44cce1'),
                   (64020,69542,'78fe42bc008753d3'),
                   (64148,70022,'58ee37483a4377eb'),
                   (64209,70166,'877ec3128e4b1fcd'),
                   (64290,70355,'1ba5e3055c69e0a5'),
                   (64308,70372,'555658750c316c7c'),
                   (65071,71230,'c3dc2e6d07217964'),
                   (65101,71326,'ce1d5fa8e4f12a63'),
                   (65113,71422,'0cca1fa7f37a111b'),
                   (65125,71518,'24da10f67f83286f'),
                   (65147,71662,'43a59fa3f0062526'),
                   (65261,71760,'eae639bced25a042'),
                   (65369,72073,'1a54ece46954b872'),
                   (65393,72121,'0e6340c59b3ea607'),
                   (65679,72336,'0d389d5e4869f6ed')]:
    row=json.loads(dualind.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualleaf=extend(dualind,65679,root('dual-veda')/'dualleaf.delta.jsonl.gz',
    '406371a9ab7d040c0fb06ac0ddf64974629f9f4071295fb60754563d9a7c9434',
    '41e5a53ca26399fcfe2caf938a708d49a65b01c016c87f23296fa630098e7156',
    '0a11b680fbdfb8f475baffca914b18a3571faa388ebfa6c3f5fdb86b4bc75782','dualleaf.jsonl')
for n,tick,sig in [(65976,72641,'f65a2ef1532acff5'),
                   (66373,72974,'d648784d8d0fc211'),
                   (66682,73296,'d5187665e93efac9'),
                   (66871,73456,'2be641e7faa1cb4b')]:
    row=json.loads(dualleaf.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualsea=extend(dualleaf,66871,root('dual-malacca')/'dualsea.delta.jsonl.gz',
    '2c557669dfaf6ea3d7bd4b6c29826c3c0937cff2df287d4ed937a6d78b6baf7c',
    'fd51fc7384f60bc762f028ecba8d0e53d1086f0d79a5c465abfefe836bd44e31',
    '6b5739316baab14beca781366d1dd0bf5610bdc2d10180d87ab0e8e397b246a4','dualsea.jsonl')
for n,tick,sig in [(67582,74070,'96280ce8175875d5'),
                   (67609,74118,'f426cdb6cc46d83f'),
                   (67805,74222,'f35d418c29d33b31'),
                   (67807,74222,'df44fc595d0eb6dd'),
                   (67927,74287,'1046db5cc96e1f1f'),
                   (68345,74697,'488e23a4f218349b'),
                   (68365,74697,'f8c372eb5fee2f0d'),
                   (68475,75321,'0ee3f340dc45af17'),
                   (68614,75849,'3aca56c47a4f1b5a'),
                   (68752,76065,'9dd3d87b4b953127'),
                   (68904,76230,'64fb749c7cd5bd05'),
                   (68954,76518,'b749d33a45447e01'),
                   (68998,76710,'5dd17a5537e48356'),
                   (69245,77048,'fcce6bd99c06c823'),
                   (69246,77048,'747f43998af65e04'),
                   (69288,77048,'93ce49121edab02b'),
                   (69348,77336,'a6627817255f9824')]:
    row=json.loads(dualsea.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualshark=extend(dualsea,69348,root('dual-shark')/'dualshark.delta.jsonl.gz',
    'a40f8899253f04c61afcb6752c10bb4fa8b1385f37958010e075254823b43baa',
    '9a070e61cdb554d4bc6fa948c27d64f7dbb1ceec7ecf32d89e89951024219133',
    '94af130055a2f9d4f7c5789607a8029ce7d681d1e896c67b615e33ad819a2c91','dualshark.jsonl')
for n,tick,sig in [(69409,77720,'56affebd9165849c'),
                   (69446,77720,'04448c838da0cabe'),
                   (69555,77786,'0efc96d19a58acff'),
                   (69564,77786,'e91b64ec7db4e0f6'),
                   (69689,77906,'fe98ed979d5cbd01'),
                   (69841,78026,'0fd5184f0d3013a5'),
                   (69876,78056,'c7ba55b5577ea099'),
                   (70677,78720,'9c3511209f1233f8'),
                   (70726,78767,'3e67ea5cd757f12d'),
                   (70872,78887,'0405c78b6b329228'),
                   (71020,78981,'4c90e8bc2a4cffcb')]:
    row=json.loads(dualshark.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualeast=extend(dualshark,71020,root('dual-east')/'dualeast.delta.jsonl.gz',
    '5c9b8d403234e2a0af5091ac04be11afdad9339c34c53a5ecf4094398eefd1dc',
    '5bb0e049623b41ecb7ed4b7f2e1c8077e60871e2128286399924128ef4e6e9d4',
    'c9e1b80c16cfda3b76cdab7ef167a4e7df0d83c78eb609337644bc2354590a9c','dualeast.jsonl')
for n,tick,sig in [(71089,79029,'b0fa5f8f237cd4d4'),
                   (71121,79043,'6d06e7a27ef8c3f9'),
                   (71247,79210,'bbc2314e0c2433c4'),
                   (71282,79210,'7d06e0790ce338d5'),
                   (71671,79547,'466602532c37a210'),
                   (71986,80001,'38deb14563437cb9'),
                   (72177,80136,'08df7344acf7e3eb'),
                   (72287,80239,'5e72b3500246bda2'),
                   (72803,80928,'d4f1c321013ac906'),
                   (73467,81604,'571a5ec54b0a85cb'),
                   (73783,81802,'b505fa7a8f8e701b')]:
    row=json.loads(dualeast.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualspice=extend(dualeast,73783,root('dual-spice')/'dualspice.delta.jsonl.gz',
    '877f2f5f06dc2241a1304f21fe47603a90f661a8623f4f19b411d3942521ad67',
    'e2a460137f996fb1f4210cf17eb8fba23df76c7494741c6df4ceb7d17d5eb3ec',
    '0c880275a08906ceee8e071e6c6a10672458ec5ce40af234fa9b00e168dd28d3','dualspice.jsonl')
for n,tick,sig in [(74281,82242,'a5546faac59b7191'),
                   (74355,82626,'4c0669d1123dc572'),
                   (74375,82674,'fc8d37c5da0dd420'),
                   (74538,82775,'ba82e98f78cb1733'),
                   (74568,82798,'34c956fa411c43a2'),
                   (74601,82821,'2a35235ff6d6df05'),
                   (74806,82968,'5f6c57463a1fadd5'),
                   (75146,83274,'013e6f97bdaa553c'),
                   (75180,83514,'ea3e39380ba6d0ad'),
                   (75266,83898,'851c0fabad75803f'),
                   (75535,84133,'27e4e551cdc392fc'),
                   (75581,84373,'11c878d526d9cb99'),
                   (76044,84752,'93c49aae50f5cf6a'),
                   (76257,85224,'1c5f76a83b4b411e'),
                   (76263,85272,'cef7d1166e5205a1'),
                   (76371,85800,'5a658ea5b9269559'),
                   (76459,86232,'10d89d00fe4c6c79')]:
    row=json.loads(dualspice.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualguam=extend(dualspice,76459,root('dual-guam')/'dualguam.delta.jsonl.gz',
    '9d1770b81dc4db8358c19c4c92c5150c78b7cd7b40eb0aad8fd4651841dcc130',
    '4306bd9782d5dbc746852eceab0d051749dbdcd1aa5dd3fb61ef571b58508f5c',
    '43a0d879952d5c9f20570c6f0c8ef9d91a42df29169b0384557478456599ab8b','dualguam.jsonl')
for n,tick,sig in [(77223,86869,'7b23dd5760860a5b'),
                   (77667,87255,'b89493c00681c4cb'),
                   (78720,88212,'bb89a6254ff0c574')]:
    row=json.loads(dualguam.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

dualpacific=extend(dualguam,78720,'dualpacific.delta.jsonl.gz',
    '15ac8eae0cadc9ac4801c3168728142de5492e051ef792069a7695e4afb75ec6',
    'f17aa2fe739835076469211dcf745f614864588ec6594c74f402116dfa22cbfd',
    'dcb2d18f08b029038b2ea69f11c94d9f44ac29bc409a9c0a08a3e313e0381d68','dualpacific.jsonl')
for n,tick,sig in [(80008,89419,'90d566eab4e13e8a'),
                   (80744,90181,'5b8c005e6c871aaf'),
                   (81154,90464,'80470b268f82ecea'),
                   (81395,90653,'f968d84bb01355e1'),
                   (82333,91472,'6c15a79797666b1d'),
                   (82933,92016,'d7b328656ea209e6'),
                   (83346,92378,'115b5c145c2ec191'),
                   (83627,92636,'617d3cb7fbef4d27'),
                   (84159,93015,'6d8f28fcd84d38bd')]:
    row=json.loads(dualpacific.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)
print("OK: n84159. Run pinned CLI to verify gameplay.")

