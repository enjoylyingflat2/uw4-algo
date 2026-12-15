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

north=extend(proxy,44296,root('north-reentry')/'north.delta.jsonl.gz',
    'c2dadda4202cf967d26e455d0d49294ea37b9f25ee1690035cf008d494a4297b',
    'd5cd17291b6d4a96ea81756e602a9494bb76586789f7f3edd41f8cc40abc8c70',
    '653dcb2fd761348b75902053b22fa0fc2547cdb781c14b5c22850ae5e5c2bf81','north.jsonl')
for n,tick,sig in [(44324,42758,'d858ca5343acc9f2'),
                   (44657,43055,'a9a5d50366a1d00a'),
                   (45329,43681,'6dad16294f3de399'),
                   (45433,43776,'4c26f1288ee8e58c'),
                   (46124,44385,'71aebd72bb5b9655'),
                   (46490,44751,'d3ee02a8af39027d'),
                   (46958,45126,'8d7bf5028f041dd0'),
                   (47717,45730,'2ba667ba3a9c1dc8'),
                   (47838,45787,'9af8473327f717a2'),
                   (48045,45974,'1b90bda98cc36e9b'),
                   (48946,46624,'b1460a64840b66b0'),
                   (49029,46720,'8d8514eff49849b8'),
                   (49043,46912,'34a1970d135c2274'),
                   (49107,47152,'a6d58cd0198b817f'),
                   (49123,47248,'6e64cf661ab5518a'),
                   (49190,47536,'8319725e9a2fa72c'),
                   (49203,47584,'edfafb279820182c')]:
    row=json.loads(north.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

bristol=extend(north,49203,root('north-single-port')/'bristol.delta.jsonl.gz',
    'd1198b5fe5024b85b4726febca13b40d9d62b21a59a3feb883ad09fd177d33e4',
    '11e6d50ec8f3423812cfc6db93142fd43e94feaa417906a6d0422827939e885f',
    '2e63a7d55257f4beb3363da4a3f32f4536c782a67a998d0e7d927cab1449a840','bristol.jsonl')
for n,tick,sig in [(49269,47824,'dfff51d2b85c13cc'),
                   (49466,47946,'9bfc23ab2758470f'),
                   (49708,48130,'99672b280dcbcd87'),
                   (49737,48227,'8ccd3ca36fd1bd82'),
                   (49766,48419,'8d7a025aef8c5e19'),
                   (49816,48659,'a53c74772d5cbeec'),
                   (49828,48755,'7e72e7b5022bcd5e'),
                   (49862,48947,'325b69a43d8d72fa'),
                   (49880,48995,'91eb23ea740ab0a1'),
                   (49922,49139,'8cdc247b7bd08cf4'),
                   (49954,49235,'2916d346595e8cd0'),
                   (50017,49619,'c1312328e72dab6b')]:
    row=json.loads(bristol.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

baltic=extend(bristol,50017,root('north-third-proof')/'baltic.delta.jsonl.gz',
    'c73f32caeb74bcb358751d48a949dd1a78f1b2943a82b77d8e4278f0d2105ca6',
    '600e70422919f8a7c29e8da9d1d25aac42422d1c7793cec47057ba10a6018d7f',
    'a20bad834b335a64fa718f4b5e93c0caaf8be4e4e33b5aa1f4296b33affcae23','baltic.jsonl')
for n,tick,sig in [(50462,49943,'374e1a2e32950a39'),
                   (51041,50399,'ab3eca8064394918'),
                   (51607,50964,'0ea626ff358f69ce'),
                   (52197,51439,'dddeaf198d59ef9d')]:
    row=json.loads(baltic.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

oslo=extend(baltic,52197,root('oslo-cape-verde')/'oslo.delta.jsonl.gz',
    '16ee701955ed22f74da70c49d48f331748870ea3abad31428cb2ff8c31f06234',
    'd96ca3fbd233c6ee83cc9138793627ff36416d0d89efeabeffcacc9ea79d5383',
    '2d4f8ce6211268b54df38c0007471842c608aed3a6de1bf3a2bd590d3b7af7d1','oslo.jsonl')
for n,tick,sig in [(52801,51919,'50786bef9a35ec31'),
                   (52881,52303,'f736451811bf777b'),
                   (53453,52748,'d7e983b664d4f106'),
                   (53464,52796,'b429d87677293692'),
                   (53474,52796,'2eff0aec7d186b67'),
                   (53673,53019,'8287308707f53b91'),
                   (53716,53163,'486a0bc66b6d4a98'),
                   (53741,53211,'052220dfbab6b46c'),
                   (54454,53789,'fc85e2422df324a1'),
                   (54786,54044,'79cbacd799877475'),
                   (54795,54044,'1b5ac2cefa64b03d'),
                   (54874,54428,'e4291e1ec62601b9')]:
    row=json.loads(oslo.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

george=extend(oslo,54874,root('africa-saint-george')/'george.delta.jsonl.gz',
    '174edf06e0a1324ea513ef7aa95c06f0964ae8214d0990c76c587ee4f06ec15b',
    'd58b4b43810f220647b1b6a7d8278654b80eaeb47a74c03f6787e3f256bdb0b9',
    '7176782eaa8462c3eddcd5cf4cfbd8ad8a034fdcb687e2ae56785933cf1dc137','george.jsonl')
for n,tick,sig in [(55090,54654,'f590fad2713468e0'),
                   (55419,54948,'5c0532ac69e11137'),
                   (55445,55092,'768323b9c6cf9488'),
                   (55526,55476,'3f51ab7660406e07'),
                   (55558,55716,'1e4f8abe1b15f946'),
                   (55761,55825,'e0a198ebd09dda1f'),
                   (55840,56209,'82259783d585dd40'),
                   (55916,56737,'950e588c2806752f'),
                   (56162,56950,'29502d0f1b247b34'),
                   (56347,57310,'72594815ed126cb2'),
                   (56492,58366,'71a68954a9a9b778'),
                   (56974,58852,'4da319926720edb5'),
                   (57186,59386,'f5acde51cc095dd3'),
                   (57447,59686,'403af64448fe8bef'),
                   (57529,59830,'e75884e66868a0b6'),
                   (57569,59830,'256f45a6fe066164')]:
    row=json.loads(george.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

cape=extend(george,57569,root('africa-cape-sofala')/'cape.delta.jsonl.gz',
    '22fc29a6b6e5a341f8803a40daf962c13ce33d7976f0c4d70ddce5f5190637f4',
    '41f4ccb67ed23035b73a9ba783b6494218082c698f83e76611b76a5581774037',
    '436756993634951713ff37a79937605d64317b70f9114feec23fc44ecb7a7e1b','cape.jsonl')
for n,tick,sig in [(57592,59878,'200183b2ca6c331c'),
                   (58886,60864,'3004f5f32b781f0e'),
                   (59343,61314,'c15f916de823f4b6'),
                   (59386,61554,'bcdd72d41aee2a3a'),
                   (59713,61816,'f4f3ece6b8cb75ee'),
                   (59751,61960,'8865b4f8a44ad30d'),
                   (59760,61960,'180c635185f534b4'),
                   (59819,62152,'2a79d11700f20eb3'),
                   (59857,62344,'143dc6cab8575610'),
                   (59893,62440,'1b3d5dd8f7607d2a'),
                   (60176,62777,'0263b5b59a4a3277')]:
    row=json.loads(cape.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

moz=extend(cape,60176,root('africa-mozambique')/'moz.delta.jsonl.gz',
    '5cceeeb8304dea8e11412198efdf1700225eb3ba86495c475035c51225108556',
    '73fd8cdf7bfa5732b87a13dea94a91de472a01c6ca1c510054ee707e95e362b4',
    '449f8622842cce77fe21aed5ea4200dd6de65f2b7a594651e39ce1e2dc3eec21','moz.jsonl')
for n,tick,sig in [(60321,63497,'73caf32f50ec4084'),
                   (60401,63881,'df0d64485d3606f0'),
                   (60630,64270,'eef042fdf6965912'),
                   (60681,64462,'5331a3daa2f520cc'),
                   (61553,65308,'cec9f7ef079a48ed'),
                   (62001,65701,'f5dbe3bf6f6a5ba2'),
                   (62063,65760,'374dc3ba9b086af8'),
                   (63234,66720,'15892ce5437f301b'),
                   (63307,66817,'19a37b0135c100e5'),
                   (63977,67442,'bd99cc2c0907e369'),
                   (64067,67874,'bb184b4ce29cdb14'),
                   (64095,67970,'1b898de5fd793c6e')]:
    row=json.loads(moz.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

sofala=extend(moz,64095,root('africa-sofala-map')/'sofala.delta.jsonl.gz',
    '1886c4fa9997ecec121f70168cd02a1738258dda3db478d4e3b1f537da2e1bbb',
    'd77181e823cf0ec2e1abeaef577c167969a5bfe216a3a59fae28f0e7a6c2f9cb',
    'cb3b5a8653db8096a9ae0c7b66c434646f9eb30ae2e2aa2cb0f179cd7c29f452','sofala.jsonl')
for n,tick,sig in [(65121,68893,'ec2b5744dffe7cb0'),
                   (65487,69226,'34b542197180e6d2'),
                   (65820,69617,'57326e26547ad2ed'),
                   (65873,69905,'866640ede93cd3f6'),
                   (65929,70145,'19e75df769d38e70'),
                   (65973,70145,'952d6578793cb462'),
                   (66772,70896,'055beffeac19b208'),
                   (66917,71025,'6f2961cc3dc726c4')]:
    row=json.loads(sofala.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

calicut=extend(sofala,66917,root('india-calicut')/'calicut.delta.jsonl.gz',
    '57ac89203c3c5dd84e0e39b9d7dbee07650b7387c8db8fdb15dc2c136b1d2986',
    '29fc686595f63e8ed425a97b83b26c9ec0b3eeeb24ee0f235def6c6fb7da542f',
    'bda3f73668879f18b14b119996d7be5f60565f01dcdf099636f6f5f52c7048e9','calicut.jsonl')
for n,tick,sig in [(67633,71666,'44ef9948b9539b90'),
                   (67940,71952,'43ecdb549d414142'),
                   (68071,72061,'d4c00c571890709e'),
                   (68083,72061,'ca20ed2b194075d7'),
                   (68153,72301,'5dafb524c96c5f73'),
                   (68227,72733,'e3dd961825e15ff3'),
                   (68285,72925,'1e062c756fdef81b'),
                   (68383,73309,'1f04c2c911890948'),
                   (68755,73663,'bbafb034cef18614'),
                   (68955,73820,'78382f2894b6136b'),
                   (69010,74156,'9d70c1706068e9f5')]:
    row=json.loads(calicut.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

muscat=extend(calicut,69010,root('india-muscat')/'muscat.delta.jsonl.gz',
    '241533fde058778aa5c652b85bc4ac9dd09c7c26aa897edd0a6f9a8ad1f02302',
    '0e84428d9ced2a2010173fcb35a1020201eb42b976521a684ff6189538e7f32a',
    '75500d9c42b423ff7cd8c7c22dfd6cb54db146ed31820fc2c6735c7e9f200287','muscat.jsonl')
for n,tick,sig in [(69038,74156,'f36636f613f2bff8'),
                   (69050,74252,'ef32083fe2e8ffc4'),
                   (69224,74400,'d03b8ce5b8e3cdc2'),
                   (69412,74575,'10cecc24373d8c83'),
                   (69724,75063,'d7f326d16fbdd200'),
                   (69984,75301,'d19b96bc752abc4b'),
                   (70078,75373,'ee0957ef564fc9e8'),
                   (70354,75632,'23588484dbaf69d7'),
                   (70506,75750,'b12e4ab559170320'),
                   (70868,76089,'e36ef4c65c4955db'),
                   (71169,76470,'6824945223166dc5')]:
    row=json.loads(muscat.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

hormuz=extend(muscat,71169,root('india-fifth-proof')/'hormuz.delta.jsonl.gz',
    '165701369198a3bad352e45da5144cfdb2b34a67cc2145e1f1f392cbacc931c8',
    '4e3b5ceaed4e9ddf46ad728fb17c6cadd7a381d1488ba9f90287461006906f17',
    '88aa16473d71740d2e31111876351c1d384c29cc7bbf813266b32ac7bdf0aba6','hormuz.jsonl')
for n,tick,sig in [(71309,76854,'14fa9a874e96bf72'),
                   (71427,76992,'5f16f5e2d3c29d90'),
                   (71717,77187,'ac136abb0d41133d'),
                   (71853,77361,'236730d038de7eff'),
                   (71898,77505,'b2038aac2078c53f'),
                   (72318,77802,'12f1792b8f16c59e'),
                   (72373,77898,'9a235e699cd624d9'),
                   (72758,78253,'a5667dbeb2c716e8')]:
    row=json.loads(hormuz.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)

aceh=extend(hormuz,72758,'aceh.delta.jsonl.gz',
    'f5a2978e0ca8dcc8ace3cdfd1041bd2dce836f35a7be2467c5c25d0bc345f2c3',
    'c59851694d02a84dbd15603f0fc0bfeb4a16063115e5835c5521ee0fca5e2eb5',
    '93aec9c3f767160d0f1345e7a04b29f5eb44c8d3934f8d2adf37fa73f0372c5e','aceh.jsonl')
for n,tick,sig in [(72892,78418,'2a134c771c35d109'),
                   (73748,79208,'ae9007914cafdaa5'),
                   (74465,79818,'9c763df7a8489e8d'),
                   (74556,80202,'b4466c235974f2f0'),
                   (74685,80293,'19520c490a0df093'),
                   (74918,80486,'55e1f2f14f09796c'),
                   (74994,80544,'9477849088dcd8f8'),
                   (75183,80809,'590d17e91cb274e4'),
                   (75661,81230,'fc6f98350cb4f725'),
                   (75833,81378,'40df7009b05c9c76'),
                   (76129,81673,'dbd8d4522478e7d6'),
                   (76778,82200,'42a82870fd0874b5'),
                   (76790,82200,'0bc77721fe811316'),
                   (77362,82803,'ab831ca988d1c0c9'),
                   (77528,83013,'cc319340505cb209'),
                   (78178,83430,'38e6454beb8cbdc9')]:
    row=json.loads(aceh.splitlines()[n])
    assert (row["n"],row["tick"],row["rs"])==(n,tick,sig)
print("OK: n78178. Run pinned CLI to verify gameplay.")
