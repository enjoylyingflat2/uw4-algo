#!/usr/bin/env python3
"""W21 control with the tested #105→#102 cash relay only (503003, no tape).
Usage: python3 w21-cash.py W21_GENERATED GAME NEW_STAGE
"""
from pathlib import Path
import sys
assert len(sys.argv)==4 and not Path(sys.argv[3]).exists()
def once(s,k,v):
    assert s.count(k)==1,k
    return s.replace(k,v,1)
def adjust(q):
    f=q/"MainCampaign.cs"
    s=f.read_text()
    f.write_text(once(s,'R6Open.Cash(ts,105,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));','R6Open.Cash(ts,105,2350000);'))
    f=q/"R6Open.cs"
    s=f.read_text()
    s=once(s,'  if(prize==105){','  if(prize is 105 or 102){')
    s=once(s,'   if(!Held(prize)||port!=47)throw new Exception("missing prize #105");','   if(!Held(prize)||!(prize==105?port==47:port is >=17 and <=25))throw new Exception("missing local prize");')
    s=once(s,'   ts.SellGuildItem(prize,"麻六甲#105");sold++;','   ts.SellGuildItem(prize,"轉資出售");sold++;')
    s=once(s,'prize==94?40000:76000','prize==94?40000:prize==105?76000:240000')
    s=once(s,'''  if(prize is 105 or 102){''','''  int old=Array.IndexOf(ts.World.FlagshipCabinPersonIds,(byte)14);
  int oldPurser=ts.World.FlagshipCabinPersonIds[19];
  if(prize!=94) MainCampaign.SeatOfficer(ts,14,19,"任主計");
  if(prize is 105 or 102){''')
    s=once(s,'  ts.Phase=phase;','  ts.Phase=phase;if(prize!=94&&old>=0) MainCampaign.SeatOfficer(ts,14,old,"復原"); else if(prize!=94&&oldPurser!=236) MainCampaign.SeatOfficer(ts,oldPurser,19,"復原原主計");')
    f.write_text(s)
    f=q/"CampaignMed.cs"
    s=f.read_text()
    k='''        ts.DepartManual(true,"熱那亞直抵雅典");
        sail.SailToPort(19,mode,40,"雅典");
        ts.BuyGuildItem(164,"神殿地圖");
        ts.DepartManual(true,"雅典直抵亞力山卓");
        sail.SailToPort(25,mode,30,"亞力山卓");
'''
    s=once(s,k,'''        ts.DepartManual(true,"觸發 E80");
        sail.SailToPort(23,mode,30,"E80");
        LogM($"[W21-CASH] T23 E80={ts.Session.EventRecordState(80).Completed} #102 flags={ts.World.Items[102].Flags}");
        if(!ts.Session.EventRecordState(80).Completed)ts.VisitFacilityForEvent(0,"E80 廣場");
        if(!ts.Session.EventRecordState(80).Completed)throw new InvalidOperationException("E80 absent at T23");
        ts.DepartManual(true,"撈鍋");
        sail.SailToSearchItem(102,mode,28,"#102");
        if(!Held(ts,102))throw new InvalidOperationException("#102 absent");
        LogM($"[W21-CASH] #102 held");
        sail.SailToPort(19,mode,40,"雅典");
        ts.BuyGuildItem(164,"神殿地圖");
        bool CanBoost(int port) => new PlazaRules(ts.Rules).Shops(port).Any(shop => shop.CommodityId==106 || !ts.World.Towns[port].TrendSlots.Any(x=>x.CommodityId!=106 && ts.World.Commodities[x.CommodityId].CategoryId==ts.World.Commodities[shop.CommodityId].CategoryId));
        int refill=CanBoost(19)?19:25;
        if(refill==25&&!CanBoost(25)){
            var alternate=new[]{22,20,21,17,24,23,18};
            int nextMarket=alternate.FirstOrDefault(i=>ts.Rules.Town.IsFacilityOpen(i,5)&&CanBoost(i));
            if(nextMarket>0){
                ts.DepartManual(true,"雅典與亞歷山大流行，轉資改鄰近港");
                sail.SailToPort(nextMarket,mode,25,"普通商店");
                if(CanBoost(nextMarket)){
                    if(nextMarket==22)ts.VisitFacilityForEvent(5,"伊斯坦堡 E195");
                    refill=nextMarket;
                }
            }
        }
        LogM($"[W21-CASH] #102 unblocked T{refill}");
        if(refill!=25) R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));
        if(refill==19) ts.Reach(1,1390); else if(refill==22) {ts.DepartManual(true,"低價港");sail.SailToPort(21,mode,15,"T21 低價酒館");ts.Reach(1,1390);}
        ts.DepartManual(true,"雅典直抵亞力山卓");
        sail.SailToPort(25,mode,30,"亞力山卓");
        if(refill==25) {
            for(int d=0;d<3&&!CanBoost(25);d++)ts.RestAtInn("等廣場換貨");
            if(!CanBoost(25))throw new InvalidOperationException("無普通店舖");
            R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));
        }
''')
    f.write_text(s)
sys.argv[4:]=["503003"]
p=Path(__file__).resolve().with_name("w11-seeds.py")
a=p.read_text()
k='    s=stage/"R2Options.cs"'
a=once(a,k,'    adjust(stage)\n'+k)
a=once(a,'env=dict(os.environ,BOT02_MODE=', 'env=dict(os.environ,R3WIND_START="loan",BOT02_MODE=')
exec(compile(a,str(p),"exec"))
