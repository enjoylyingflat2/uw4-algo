#!/usr/bin/env python3
"""R6.13: fish one wrong guild target, then try the same port again after #191 clears.
If first #21 obtained, Seville→Amsterdam→London without the Nantes share detour,
then cross to Cayenne. Normal resources, visible steering, no tape."""
import afvisible,os
base=afvisible.base
old=base.apply
os.environ["R610_DIRECT"]="1"
def apply(f,s):
    s=old(f,s)
    if f=="CampaignMed.cs":
        a=s.index('        ts.DepartManual(true, "離聖喬治→綠角");')
        b=s.index('        var legMad =',a)
        s=s[:a]+'''
        bool directLime = (ts.World.Items[51].Flags&3)==1;
        if(directLime){
            ts.DepartManual(true,"聖喬治直搜銀盔，不先停綠角");
            var leg51=sail.SailToSearchItem(51,mode,20,"聖喬治直搜銀盔");
            LogM($"[R612] #51={ts.World.Items[51].Flags} seaTicks={leg51.Ticks}");
            sail.SailToPort(29,mode,20,"銀盔後直回聖喬治");
            int target=CampaignNorthLime.TryGuildLime(ts,32,true);
            if(target==9){
                var q=ts.World.Items[9];
                if((q.Flags&3)!=1)throw new Exception("R613 no informed coffee location");
                var town=ts.World.TownStatics[29];
                double chord=Math.Sqrt(Math.Pow(q.PosX-town.SeaEntryX,2)+Math.Pow(q.PosY-town.SeaEntryY,2));
                Console.WriteLine($"[R613] coffee group accepted and canceled, mapFlags={ts.World.Items[191].Flags} chord={chord:F0}");
                if(chord<=2500){
                    ts.DepartManual(true,"離聖喬治處理咖啡樹地圖");
                    var pickup=sail.SailToSearchItem(9,mode,22,"先撈咖啡樹釋放地圖");
                    LogM($"[R613] settled coffee flags={q.Flags} mapFlags={ts.World.Items[191].Flags} legTicks={pickup.Ticks}");
                    if(!Held(ts,9)||(ts.World.Items[191].Flags&4)!=0)throw new Exception("R613 coffee map did not clear");
                    var back=sail.SailToPort(29,mode,20,"清掉錯目標後同港再開公會");
                    LogM($"[R613] return T29 backTicks={back.Ticks}");
                    target=CampaignNorthLime.TryGuildLime(ts,24,false);
                }else LogM("[R613] 咖啡樹距離超過預算，不繞路");
            }
            if(target==21){
                ts.DepartManual(true,"離聖喬治近搜萊姆");
                var leg21=sail.SailToSearchItem(21,mode,20,"R612首趟海搜萊姆");
                LogM($"[R612] #21={Held(ts,21)} seaTicks={leg21.Ticks}");
                if(!Held(ts,21))throw new Exception("R612 missing lime");
            }else ts.DepartManual(true,"本批錯目標，保留公會地圖未受理");
        }else ts.DepartManual(true,"銀盔無情報，改後續倫敦");
        var legCV=sail.SailToPort(32,mode,30,"綠角補給北上");
        LogM($"[R612] 赴綠角補給 seaTicks={legCV.Ticks}");
        ts.DepartManual(true,"綠角離港往馬德拉");
'''+s[b:]
    if f=="CampaignNorthLime.cs":
        a=s.index("        bool near = false;")
        b=s.index("        // 2. 塞爾維亞",a)
        c=s.index("        int[] fallbackNsTowns",b)
        s=s[:a]+'''
        bool earlyLime=Held(ts,21);
        ts.DepartManual(true,"塞爾維亞直航阿姆斯特丹，不繞南特買股");
        var legAmsDirect=sail.SailToPort(2,mode,35,"塞爾維亞→阿姆斯特丹");
        ts.BuyGuildItem(162, "北海地圖#162");
        ts.BuyGuildItem(128, "瑪麗禮物#128");
        ts.Reach(0,700);
        LogM($"[R612] 阿姆斯特丹航程 {legAmsDirect.Ticks} 刻，補勢力至700");
'''+s[c:]
        a=s.index('        if ((ts.World.Items[21].Flags & 1) == 0)')
        b=s.index('        // 在卡恩內酒館',a)
        tail=s[a:b]
        for t in ('        }\n        var legLime',):
            if tail.count(t)!=1:raise ValueError(t)
            tail=tail.replace(t,'        var legLime')
        s=s[:a]+'''
        if(earlyLime){
            if(Held(ts,21))ts.VisitFacilityForEvent(5,"倫敦再入公會借藥");
            if(Held(ts,21)||!ts.Session.EventRecordState(257).Completed)throw new Exception("R612 no London loan");
            LogM("[R612] 借藥後直航卡恩內");
            ts.DepartManual(true,"倫敦離港直跨洋");
            sail.SailToPort(71,mode,48,"倫敦→卡恩內");
        }else{
'''+tail+'''
        }
'''+s[b:]
        pos=s.index("    public static void ExecuteSeg2A")
        s=s[:pos]+'''
    public static int TryGuildLime(TapeSession ts,int maxBatch,bool clearCoffee){
        var req=ts.Rules.Requests;
        var map=ts.World.Items[191];
        uint t=ts.Tick;
        long gold=ts.Gold;
        if(!ts.Rules.Town.IsFacilityOpen(ts.CurrentTown,5)||req.HasActive||map.HomeTownId!=98||
            (map.Flags&20)!=0||(map.Flags&3)==1||ts.World.Forces[3].SeaAreaInfluence[2]<500)return -1;
        void Act(PlayerAction a){ts.Submit(a,"首趟非洲公會");ts.ClearDialogs();}
        int n=0;
        for(int visit=1;visit<=maxBatch&&ts.Gold>=gold-3600000;visit++){
            Act(new EnterFacility(5));
            if(ts.IsInTownIdle())continue;
            if(ts.Session.Pending.Screen!=ScreenId.GuildMenu)throw new Exception("R612 expected guild");
            var list=req.TownList(ts.CurrentTown).ToList();
            Console.WriteLine($"[R612] T{ts.CurrentTown} D{ts.Day}+{ts.RemTick} batch={visit} AF={ts.World.Forces[3].SeaAreaInfluence[2]} itemFlags9/21/51/57/map={ts.World.Items[9].Flags}/{ts.World.Items[21].Flags}/{ts.World.Items[51].Flags}/{ts.World.Items[57].Flags}/{map.Flags} list={string.Join(',',list.Select(i=>$"{req.Slots[i].Kind}:{req.Slots[i].ItemId}"))}");
            int acquired=-1;
            bool blocked=list.Count==0;
            while(list.Count>0&&ts.Gold>=gold-3600000){
                int i=list.FindIndex(k=>req.Slots[k].Kind==9&&req.Slots[k].ItemId==21);
                if(i<0&&clearCoffee)i=list.FindIndex(k=>req.Slots[k].Kind==9&&req.Slots[k].ItemId==9);
                bool wanted=i>=0;
                int expected=wanted?req.Slots[list[i]].ItemId:-1;
                if(!wanted&&list.Any(k=>req.Slots[k].Kind==9)){blocked=true;break;}
                Act(new SelectGuildMenu(3));Act(new ChooseMenuItem(wanted?i:0));Act(new ChooseMenuItem(0));
                if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"接受委託");ts.ClearDialogs();}
                if(!req.HasActive)throw new Exception("R612 absent active commission");
                Act(new SelectGuildMenu(4));
                if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"扣違約金後取消");ts.ClearDialogs();}
                if(req.HasActive||ts.Tick!=t)throw new Exception("R612 failed cancel or nonzero ticks");
                n++;
                if(wanted){acquired=(ts.World.Items[expected].Flags&1)!=0?expected:-1;blocked=true;break;}
                list=req.TownList(ts.CurrentTown).ToList();
            }
            Act(new SelectGuildMenu(5));
            if(blocked){
                Console.WriteLine($"[R613] got intel={acquired} batch={visit} cancels={n} paid={gold-ts.Gold} dt={ts.Tick-t}");
                return acquired;
            }
        }
        Console.WriteLine($"[R612] no lime after {n} cancellations, paid={gold-ts.Gold}");
        return -1;
    }

'''+s[pos:]
    if f=="CampaignNorthProof.cs":
        a=s.index('        // 2. 倫敦(T0) 公會 E258')
        b=s.index('        ts.VisitFacilityForEvent(5, "倫敦公會 E261',a)
        s=s[:a]+'''
        if(Held(ts,21)){
'''+s[a:b]+'''
        }
'''+s[b:]
        s=s.replace("倫敦公會未觸發 E261！(Day={ts.Day}, e258Day={e258Day})","倫敦公會未觸發 E261！(Day={ts.Day}, E257={ts.Session.EventRecordState(257).Completed})")
    return s
base.apply=apply
if __name__=="__main__":raise SystemExit(base.go())
