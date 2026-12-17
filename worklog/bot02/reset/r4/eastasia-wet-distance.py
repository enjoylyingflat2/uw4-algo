import math, json, heapq
c=open("data/world_cellclass.bin","rb").read(); t=json.load(open("data/town_statics.json"))
W=2500; assert len(c)==W*1250
points={"T59":(35032,6168),"V18":(35724,5286),"V22":(38380,3318),"goal":(32371,7741),"T54":(33480,6632),"T55":(33320,7176),"T56":(32680,7544),"T42":(28441,8853),"T47":(31320,9736),"T81":(31944,8840),"T57":(34056,6008)}
p={name:y//16*W+x//16 for name,(x,y) in points.items()}
def water(a):
    dest=set(p.values()); q=[(0,p[a])];cost={p[a]:0}; parent={}
    while dest and q:
        d,i=heapq.heappop(q)
        if d!=cost[i]:continue
        dest.discard(i)
        if not(1710<i%W<2450 and 185<i//W<730):continue
        for dx,dy in ((0,1),(0,-1),(1,0),(-1,0),(1,1),(1,-1),(-1,1),(-1,-1)):
            j=i+W*dy+dx
            if c[j]==2 or c[i+dx]==2 or c[i+W*dy]==2:continue
            dd=d+(16*math.sqrt(2) if dx*dy else 16)
            if dd>=cost.get(j,math.inf): continue
            cost[j]=dd;parent[j]=i;heapq.heappush(q,(dd,j))
    if dest:raise RuntimeError(dest)
    return {b:cost[p[b]] for b in p}

r={k:water(k) for k in ("T59","V18","V22","T54","goal","T56","T81","T47")}
late=2*r["T56"]["T59"]
print("W11 Osaka–Macau–Osaka",round(late))
print("T81→first Osaka→Macau→T47 vs straight T81→T47 net after removing late loop",
      round(r["T81"]["T59"]+r["T59"]["T56"]+r["T56"]["T47"]-r["T81"]["T47"]-late))
print("T47→first Osaka→Macau→T42 vs straight T47→T42 net after removing late loop",
      round(r["T47"]["T59"]+r["T59"]["T56"]+r["T56"]["T42"]-r["T47"]["T42"]-late))
print("Osaka with/without V18",round(r["T59"]["V18"]+r["V18"]["V22"]),round(r["T59"]["V22"]))
print("proof→Hangzhou wet distance",round(r["goal"]["T54"]))
for t in ('T54','T55','T56'):
 print("V22→port→proof",t,round(r["V22"][t]+r["goal"][t]))
