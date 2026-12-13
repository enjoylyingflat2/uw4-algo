"""D465 503004-early-atlantic-charlie #21997. F19免費退出，關閉港86/96不算。
凍價分數股只算即時勢力，忽略成長；月結另試各港在一個月內完成、
零初池、無搶股、免航費與等月成本，非實跑或全域最優。"""
# T: 商、軍、首契、F18
ports={61:(1592,1000,648,77),62:(1559,700,564,87),63:(1058,800,464,50),
64:(1752,500,563,57),65:(2547,2600,1286,0),66:(1889,900,697,0),
67:(171,200,92,0),68:(1135,700,458,0),69:(700,1100,450,0),
70:(612,300,228,0),71:(300,200,125,0)}
def gain(d,p):
    # TownEconomyRules.ConvertPool, 獨占 step=10
    v=d
    while p>0 and v<9999:
        b=v//1000+1
        n=min(b*1000-v,max(1,p//(10*b)))
        v+=n
        p-=10*b*n
    return min(v,9999)-d

for keep in (True,False):
    print('F18保留' if keep else 'F18亦免費退出')
    rows=[]
    dp={0:(0,0,[])}
    for t,(e,m,f,h) in ports.items():
        n=100-h*keep
        a,b=max(1,e//2),max(1,m//2)
        k=e+m+1000
        rows.append((k/min(f,a,b),k,min(f,a,b),n))
        print(t,'契商軍',f,a,b,'最低',min(f,a,b),'空',n)
        if n<100: continue
        # 限定完整獨占套餐：首契20，接4筆20，選商/軍比例；另算補投。
        opts=[]
        for j in range(5):
            x,y=10*f+20*j*a,10*f+20*(4-j)*b
            g=5*(k//100)+(gain(e,x)+gain(m,y))//20
            opts.append((g,x+y,j))
        print('  5日最低價套餐 分/價/商筆',min(opts,key=lambda p:p[1]))
        for extra in range(1,7):
            for j in range(5+extra):
                x,y=10*f+20*j*a,10*f+20*(4+extra-j)*b
                g=5*(k//100)+(gain(e,x)+gain(m,y))//20
                opts.append((g,x+y,j,extra))
        nxt=dp.copy()
        for s,(c,d,l) in dp.items():
            for g,z,j,*more in opts:
                extra=sum(more)
                v=min(2000,s+g)
                nxt[v]=min(nxt.get(v,(10**9,)),(c+z,d+5+extra,l+[(t,j,4+extra-j,g)]))
        dp=nxt
    print('即時全購凍價/分',sum(p*n for _,k,p,n in rows),sum(k*n for _,k,p,n in rows)/2000)
    for cash in (93722,160000,400000):
        b=cash-30000
        score=0
        for _,k,p,n in sorted(rows,reverse=True):
            pay=min(b,p*n)
            score+=k*pay/p/2000
            b-=pay
        print(cash,'留3萬即時樂觀分',round(score,3))
    print('限定套餐月結達標 價/日/(港,商筆,軍筆,含月結分)',dp.get(2000,'未達'))
