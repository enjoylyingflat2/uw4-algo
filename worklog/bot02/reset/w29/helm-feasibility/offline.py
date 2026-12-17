import calendar, functools, hashlib, json, math, pathlib, re, struct
base=pathlib.Path('verified-package/uw4-game/data')
run=pathlib.Path('w29-verified-run/s503003/run.log')
assert hashlib.sha256(run.read_bytes()).hexdigest()=='3b2909ea26d9a840435b20e308964cc06ebc3532d0064150c8751ad4c2b2fb2c'
logs=run.read_text()
sin=json.loads((base/'sail_tables.json').read_text(encoding='utf-8-sig'))['sin_quarter']
ty=next(x for x in json.loads((base/'ship_types.json').read_text(encoding='utf-8-sig')) if x['id']==29)
clim=(base/'climate_zones.bin').read_bytes()
cur=(base/'ocean_currents.bin').read_bytes()
cells=(base/'world_cellclass.bin').read_bytes()
assert len(cells)==2500*1250
assert 'ShipType=27 Figurehead=114 SpecialFlags=0' in logs
assert '[7型旗艦] type=29 req=74 rooms=' in logs
for l in logs.splitlines():
 if '[7型旗艦]' in l: assert 'rooms=0,0,0,1,2,2,2,3,4,7,7,8,12,13,5,6,9,7,9,20,14,15,9,9,21,10,10,9,16,17,22' in l
# Observed canonical 29-type full rig and fittings, also logged explicitly on the unchanged early f65 prefix in W27.
p=pathlib.Path('w27-corrected-run/s503003/run.log').read_text()
assert '"sail_config":[13,13,13],"equipment_flags":3' in p
assert ty['crew_capacity_base']==10 and ty['hull_weight']==10 and '"sailor_count":84' in p
FR,MAIN,MIZ,LAT=30,20,110,134
n360=256/(2*math.pi)
def d(a):
 a &=255
 if a<=64:return sin[a]
 if a<=128:return sin[128-a]
 if a<=192:return -sin[a-128]
 return -sin[256-a]
def az(dx,dy): return round(math.atan2(dx,-dy)*n360)&255
def td(n,q): return n//q if n>=0 else -((-n)//q)
@functools.lru_cache(None)
def v(h,wa,ws,cd,cs):
 diff=abs(h-wa)
 a=MAIN+FR if diff>=32 else MAIN*diff//32+FR
 b=LAT+MIZ if diff>=32 else LAT*diff//32+MIZ
 best=-1
 for s in [*range(64),*range(193,256)]:
  d1,d2=d(s+64),d(s+h-wa+64)
  raw=td((d1*d2*b if 42<s<214 else (d1*a+(b<<7))*d2)*ws,131072)
  thrust=96 if raw<=0 else raw+b+192
  if thrust>best: best=thrust
 fast=math.isqrt(best*best+cs*cs+td(d(cd-h+64)*cs*best,256))
 fast+=fast//10 # valid mounted eagle; no oars, adequate crew; optimistic full sail
 return td(d(h)*fast,256)/128,-td(d(h+64)*fast,256)/128,fast
def open_point(px,py):
 def wet(x,y):
  return 0<=y<1250 and cells[y*2500+x%2500]!=2
 for a,b in ((0,0),(32,0),(-32,0),(0,32),(0,-32)):
  x,y=int((px+a)//16),int((py+b)//16)
  if any(not wet(x+dx,y+dy) for dx,dy in ((0,0),(1,0),(-1,0),(0,1),(0,-1))):return False
 return True
def local(x,y,t):
 gx,gy=math.floor(x/800)%50,max(0,min(24,math.floor(y/800)))
 dy=(math.floor(t/48)%365)
 layer=int(dy>=181)
 w=struct.unpack_from('<H',clim,2*(gx+50*(gy+25*layer)))[0]
 c=struct.unpack_from('<H',cur,2*(gx+50*gy))[0]
 return (w&15)*16,((w>>4)&15)+6,(c&15)*16,(c>>4)&15
@functools.lru_cache(None)
def calc(h,wa,ws,cd,cs,maxturn,window):
 between=(16,32,48)
 all_off=(0,16,-16,32,-32,48,-48,64,-64)
 angle=h/n360
 u=(math.sin(angle),-math.cos(angle))
 l=(math.cos(angle),math.sin(angle))
 def components(hh):
  dx,dy,sp=v(hh&255,wa,ws,cd,cs)
  return dx*u[0]+dy*u[1],dx*l[0]+dy*l[1],sp
 straight=components(h)[0]
 greedy_off=max(all_off,key=lambda off:components(h+off)[2]*math.cos(off/n360)-abs(off)*4)
 greedy=components(h+greedy_off)[0]
 upper=straight
 with_turn=straight
 win=None
 for pos in between:
  for neg in between:
   vx1,vy1,_=components(h+pos)
   vx2,vy2,_=components(h-neg)
   if not(vy2<-1e-7 and vy1>1e-7):continue
   g=(-vy2*vx1+vy1*vx2)/(vy1-vy2)
   if g>upper:upper=g
   for first,second in [(pos,-neg),(-neg,pos)]:
    x=y=0
    turns=0
    for a,b in [(0,first),(first,second),(second,0)]:
     sign=1 if b>a else -1
     while a!=b:
      vx,vy,_=components(h+a)
      x+=vx;y+=vy;turns+=1
      a+=sign*min(maxturn,abs(b-a))
    if x>=window:continue
    rhs=(window-x,-y)
    en=vx1*vy2-vx2*vy1
    f=(rhs[0]*vy2-rhs[1]*vx2)/en
    s=(vx1*rhs[1]-vy1*rhs[0])/en
    if f<0 or s<0:continue
    rate=window/(f+s+turns)
    if rate>with_turn:with_turn,win=rate,(pos,-neg,round(f,2),round(s,2),turns)
 return straight,greedy,upper,with_turn,greedy_off,win,max(components(h+o)[0] for o in all_off)
legs=[
 ('London-Cayenne',12339,13174,(20138,4279),(14112,9383),'R3赴卡恩內',11,41),
 ('Pernambuco-154',24286,25574,(16152,10896),(10949,8996),'海搜新大陸第二證 #154',11,37),
 ('148-CapeVerde',31627,32824,(22493,3479),(18055,8351),'奧斯陸→綠角(T32)',12,49),
]
def chpts(name,start,end,a,b,label,maxturn,count):
 pts=[(start,*a)]
 exp=re.compile(r'\[航行 '+re.escape(label)+r'\] D(\d+)\+(\d+) pos=\((\d+),(\d+)\)')
 for line in logs.splitlines():
  m=exp.search(line)
  if not m:continue
  day,h,x,y=map(int,m.groups())
  t=day*48+h
  if start<t<end:pts.append((t,x,y))
 pts.append((end,*b))
 return pts
cases=[(a,g) for a in [-16,-8,0,8,16] for g in [0,1,2]]
# Same visible track sampled as chords, rejecting chart near-land neighborhoods. Allocation is measured split ticks by linear distance.
def estimate(leg,wind_add,gust):
 name,start,end,a,b,label,mt,wp=leg
 track=chpts(*leg)
 qualified=0
 out=[0.,0.,0.,0.,0.,0.,0.]; best_example=None
 eligible=0
 for (t1,x1,y1),(t2,x2,y2) in zip(track,track[1:]):
  n=max(1,math.ceil(math.hypot(x2-x1,y2-y1)/100))
  h=az(x2-x1,y2-y1)
  measure=(t2-t1)/n
  for i in range(n):
   k=(i+.5)/n
   x=x1+(x2-x1)*k;y=y1+(y2-y1)*k;t=t1+(t2-t1)*k
   if not open_point(x,y):continue
   wa,ws,cd,cs=local(x,y,t)
   a0,gr,u,b0,off,pair,max_vmg=calc(h,(wa+wind_add)&255,ws+gust,cd,cs,mt,240)
   # Same track, optimistic best for every sampled portion, and projected turn sequence with exact native MaxTurn.
   u=max(a0,u)
   qualified+=measure
   out[0]+=measure*(1-a0/u)
   out[1]+=measure*(1-a0/max(b0,a0))
   out[2]+=measure*max(0,1-gr/max(b0,gr))
   out[3]+=measure*max(0,1-gr/max(u,gr))
   if pair is not None:eligible+=measure
   # Screen 30–76px disabled, up to 110 in short extremes; no actual fraction from these sparse logs.
   out[4]+=measure*(1-a0/max(b0,a0))*76/240
   out[5]+=measure*(1-a0/max(max_vmg,a0))
   out[6]+=measure*(1-a0/max(max_vmg,a0))*76/240
   benefit=1-a0/max(b0,a0)
   if pair and (best_example is None or benefit>best_example[0]):best_example=(benefit,round(t,1),round(x,1),round(y,1),h,(wa+wind_add)&255,ws+gust,cd,cs,pair,a0,gr,u,b0)
 return [qualified,*out,eligible],best_example
print('Configuration: SqTr type29 Front/Main/Mizzen/Lateen=30/20/110/134, Eagle, 84>=74, no rowing; W29 log anchored',run)
print('metrics: qualified_t, ideal-pair gain vs A* direct, pair+turn gain vs A* direct, only net beyond greedy proj after turn, net beyond greedy proj before turn, 76/240 pair scenario, any current heading optimistic VMG (even lateral drift), 76/240 any heading scenario, benefiting_slices')
totals=[]
for leg in legs:
 name,start,end,a,b,label,mt,wp=leg
 pts=chpts(*leg)
 canonical,c_eg=estimate(leg,0,1)
 both=[estimate(leg,*z) for z in cases]
 alt=[s for s,e in both]
 eg=max((e for _,e in both if e is not None),default=None)
 mx=[max(c[i] for c in alt) for i in range(len(canonical))]
 print(name,'meas',end-start,'raw chord',round(math.hypot(b[0]-a[0],b[1]-a[1]),1),'wp_count',wp,'mt',mt)
 print('pts',pts)
 print('static+gust1',*(round(x,1) for x in canonical))
 print('scenario maxima',*(round(x,1) for x in mx))
 print('illustrative pair',eg)
 totals.append(mx)
print('sum each-leg maxima',*(round(sum(x[i] for x in totals),1) for i in range(len(totals[0]))))
for case,wa,ws in [('W29 HUD pre',253,9),('W29 HUD post',109,10)]:
 for ray,dest in [('same goal',(33480,6632)),('old next',(37992,4728)),('new next',(37976,4600))]:
  h=az(dest[0]-38160,dest[1]-4503)
  print(case,ray,h,calc(h,wa,ws,144,2,12,240))
