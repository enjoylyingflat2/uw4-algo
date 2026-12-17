#!/usr/bin/env python3
"""R3 WEST: first-pass Cape Verde #51, Sao Tome #21 and London E257 before NW.
Natural resources on relay-x2-mix.py. start fresh, never save loaded state.
python3 worklog/bot02/reset/r3/west2.py GAME OUT 56000000 --source CLEAN_SPRINT
R3WEST_INN modifies UI inn entries; R3WEST_CROSS=1 direct London to Caribbean instead."""
import os,sys,runpy
from pathlib import Path
lab=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(lab))
import f19
orig=f19.f19
def attach(name,s):
    s=orig(name,s)
    if name=='CampaignMed.cs':
        s='using Uw4.Core.Prompts;\n'+s
        a=s.index('        var legSG = sail.SailToPort(29,')
        b=s.index('        ts.BuyGuildItem(165,',a)
        c=s.index('        ts.DepartManual(true, "離聖喬治→綠角"')
        s=s[:a]+'''
        var w32=sail.SailToPort(32,mode,45,"R3卡里比布直航綠角");
        LogM($"R3先抵綠角{w32.Ticks}");
        if(!ts.Rules.Town.IsFacilityOpen(32,4))throw new Exception("no tavern in Cape Verde");
        ts.Reach(2,500);
        ts.DepartManual(true,"R3離綠角先清阻塞傳聞");
        if((ts.World.Items[51].Flags&3)==1) sail.SailToSearchItem(51,mode,20,"R3北撈銀盔");
        LogM($"[R3WEST] AF={ts.World.Forces[3].SeaAreaInfluence[2]} #51={ts.World.Items[51].Flags}");
'''+s[a:b]+'''
        bool near=false;
            var req=ts.Rules.Requests;
            int af=ts.World.Forces[3].SeaAreaInfluence[2];
            var map=ts.World.Items[191];
            int visit=0,cancelled=0;
            uint begin=ts.Tick;
            long funds=ts.Gold;
            void Act(PlayerAction a){ts.Submit(a,"聖喬治公會委託");ts.ClearDialogs();}
            while(visit<32 && !req.HasActive && af>=500 && map.HomeTownId==98 && (map.Flags&20)==0 && (map.Flags&3)!=1 && ts.Gold>funds-3600000){
                if(visit==0)for(int i=0;i<int.Parse(Environment.GetEnvironmentVariable("R3WEST_INN")??"0");i++){
                    Act(new EnterFacility(8));if(!ts.IsInTownIdle()) Act(new LeaveFacility());
                }
                Act(new EnterFacility(5));
                if(ts.IsInTownIdle()){visit++;continue;}
                if(ts.Session.Pending.Screen!=ScreenId.GuildMenu)throw new Exception("Expected T29 guild");
                var list=req.TownList(29).ToList();
                LogM($"[R3WEST] visit={++visit} list={string.Join(',',list.Select(i=>$"{req.Slots[i].Kind}:{req.Slots[i].ItemId}"))}");
                if(list.Count==0){Act(new SelectGuildMenu(5));break;}
                bool stop=false;
                while(list.Count>0 && ts.Gold>funds-3600000){
                    int idx=list.FindIndex(i=>req.Slots[i].Kind==9&&req.Slots[i].ItemId==21);
                    if(idx<0 && list.Any(i=>req.Slots[i].Kind==9)){stop=true;break;}
                    if(idx<0)idx=0;
                    Act(new SelectGuildMenu(3));Act(new ChooseMenuItem(idx));Act(new ChooseMenuItem(0));
                    if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"接受公會委託");ts.ClearDialogs();}
                    if(!req.HasActive)throw new Exception("Expected accepted request");
                    bool isLime=req.Active.Kind==9 && req.Active.ItemId==21;
                    Act(new SelectGuildMenu(4));
                    if(ts.Session.Pending.Kind==PendingKind.YesNo){ts.Answer(true,"付違約金並取消");ts.ClearDialogs();}
                    if(req.HasActive||ts.Tick!=begin)throw new Exception("Cancel failed or time advanced");
                    cancelled++;
                    if(isLime){near=(ts.World.Items[21].Flags&1)!=0;stop=true;break;}
                    list=req.TownList(29).ToList();
                }
                Act(new SelectGuildMenu(5));
                if(stop)break;
            }
            LogM($"[R3WEST] shortcut={near} visits={visit} cancels={cancelled} delta_t={ts.Tick-begin} paid={funds-ts.Gold} flags21={ts.World.Items[21].Flags}");

        if(!near)throw new Exception("R3 Quest did not supply #21");
'''+s[b:c]+'''
        ts.DepartManual(true,"R3初訪聖喬治離港先拿萊姆");
        var w21=sail.SailToSearchItem(21,mode,25,"R3首趟海搜萊姆");
        LogM($"[R3WEST] #21={Held(ts,21)}");
        if(!Held(ts,21))throw new Exception("missing #21");
'''+s[s.index('        var legCV = sail.SailToPort(32,',c):]
    if name=='CampaignNorthLime.cs':
        a=s.index('        if ((ts.World.Items[21].Flags & 1) == 0)')
        b=s.index('        // 在卡恩內酒館',a)
        s=s[:a]+'''
        if(Held(ts,21))ts.VisitFacilityForEvent(5,"R3倫敦公會再入");
        if(Held(ts,21)||!ts.Session.EventRecordState(257).Completed)throw new Exception("E257 loan failed");
        LogM($"[R3WEST] first loan D{ts.Day}");
        ts.DepartManual(true,"R3借出後直航新大陸");
        if(Environment.GetEnvironmentVariable("R3WEST_CROSS")!="1"){
            sail.SailToPort(32,mode,35,"R3綠角補給");
            ts.DepartManual(true,"R3綠角離港");
        }
        sail.SailToPort(71,mode,48,"R3赴卡恩內");
        LogM("[R3WEST] arrived T71");
'''+s[b:]
    if name=='CampaignNorthProof.cs':
        a=s.index('        // 2. 倫敦(T0) 公會 E258')
        b=s.index('        ts.VisitFacilityForEvent(5, "倫敦公會 E261',a)
        s=s[:a]+'''
        LogM("R3 跨洋完成，直接赴公會 E261");
        ts.Phase="解散F4克利福德";
'''+s[b:]
        s=s.replace('e258Day={e258Day}','E257={ts.Session.EventRecordState(257).Completed}')
    if name=='CampaignCaribbeanPart2.cs':
        mark="        int dockTries = 0;"
        assert s.count(mark)==1
        s=s.replace(mark,'''
        var priorWest=ts.Phase; var wTick=ts.Tick;
        ts.Phase="推骰";
        int nwInns=int.Parse(Environment.GetEnvironmentVariable("R3WEST_E29")??"0");
        for(int runWest=0;runWest<nwInns;runWest++){
            ts.Submit(new EnterFacility(8),"哈瓦那旅館入");ts.ClearDialogs();
            if(!ts.IsInTownIdle()){ts.Submit(new LeaveFacility(),"哈瓦那旅館出");ts.ClearDialogs();}
        }
        ts.Phase=priorWest; if(ts.Tick!=wTick)throw new Exception("inn changed time");
        LogM($"[R3WEST] Havana visits={nwInns} delta={ts.Tick-wTick}");
'''+mark)
    return s
f19.f19=attach
sys.argv.insert(1,str(lab/'r6'))
runpy.run_path(str(lab/'relay-x2-mix.py'),run_name='__main__')
