#!/usr/bin/env python3
"""R3 WEST: first-pass Cape Verde #51, Sao Tome #21 and London E257 before NW.
Natural resources on relay-x2-mix.py. start fresh, never save loaded state.
python3 worklog/bot02/reset/r3/west5.py GAME OUT 56000000 --source CLEAN_SPRINT
R3WEST_INN modifies UI inn entries; R3WEST_CROSS=1 direct London to Caribbean instead.
R3WEST_CARGO=1 adds the R5 T8 armor shortcut. R3WEST_E29=1 Havana inn just before the ghost ship."""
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

        if(!near)LogM("R3: no lime, fallback to London");
'''+s[b:c]+'''
        ts.DepartManual(true,"R3初訪聖喬治離港先拿萊姆");
        if(near){
        var w21=sail.SailToSearchItem(21,mode,25,"R3首趟海搜萊姆");
        LogM($"[R3WEST] #21={Held(ts,21)}");
        if(!Held(ts,21))throw new Exception("missing #21");
        }
'''+s[s.index('        var legCV = sail.SailToPort(32,',c):]
    if name=='CampaignNorthLime.cs':
        a=s.index('        if ((ts.World.Items[21].Flags & 1) == 0)')
        b=s.index('        // 在卡恩內酒館',a)
        s=s[:a]+'''
        if((ts.World.Items[21].Flags & 1)!=0 && !Held(ts,21)){
'''+s[a:b]+'''
        }else{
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
        }
'''+s[b:]
    if name=='CampaignNorthProof.cs':
        a=s.index('        // 2. 倫敦(T0) 公會 E258')
        b=s.index('        ts.VisitFacilityForEvent(5, "倫敦公會 E261',a)
        s=s[:a]+'''
        if(Held(ts,21)){
'''+s[a:b]+'''
        }
        LogM("R3 跨洋完成，直接赴公會 E261");
        ts.Phase="解散F4克利福德";
'''+s[b:]
        s=s.replace("倫敦公會未觸發 E261！(Day={ts.Day}, e258Day={e258Day})","倫敦公會未觸發 E261！(Day={ts.Day}, E257={ts.Session.EventRecordState(257).Completed})")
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
    # R6's q884 does not advance days. Never reject T84's shark handover.
    if name=="TapeSession.cs":
        guard="            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 815)"
        assert s.count(guard)==1
        s=s.replace(guard,'''            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 884 && !(CurrentTown==84 && (World.Items[4].Flags&4)!=0))
            {
                Console.WriteLine($"[R3WEST] q884 T{CurrentTown} tick={Tick} n={Ops} decline");
                Answer(false, "保留原產物，先回答交易所主管");
                continue;
            }
'''+guard)
    # R5 9f032f5932980796929fd3499c875927d7447ad5 joint without the London wait
    if os.getenv("R3WEST_CARGO","0")=="1":
        if name=="CampaignNorthProof.cs":
            a=s.index("        // 哥本哈根(T9)：補買")
            b=s.index("        var leg148 =",a)
            s=s[:a]+'''
        if(CountCargo(ts,93)<5){
            ts.DepartManual(true,"北海地圖後先至奧斯陸");
            sail.SailToPort(8,mode,22,"取得甲冑");
            if(Pct(ts.World,8,3)==0 && EmptyPct(ts.World,8)>0)
                ts.SignContract(Math.Min(20,EmptyPct(ts.World,8)),"採購甲冑取得合約");
            if(Pct(ts.World,8,3)>0) BuyCommodityQty(ts,93,5-CountCargo(ts,93),"購足甲冑");
        }
        bool complete5=CountCargo(ts,93)>=5 && CountCargo(ts,90)>=5 && CountCargo(ts,91)>=2;
        LogM($"[R3WEST] armor={(complete5?"full":"missing")} #93={CountCargo(ts,93)}");
        if(complete5)ts.DepartManual(true,"軍貨已滿直搜#148");
        else{
'''+s[a:b]+"        }\n"+s[b:]
            key="        // 返程順靠奧斯陸(T8) 買 5 甲冑(#93)！"
            assert s.count(key)==1
            s=s.replace(key,'        if(complete5)return;\n'+key)
        if name=="CampaignAfricaIndia.cs":
            key='        ts.DepartManual(true, "滿載12箱軍貨離奧斯陸南下西非");'
            assert s.count(key)==1
            s=s.replace(key,'''        if(ts.Session.Pending.Screen!=ScreenId.OceanSceneView)ts.DepartManual(true, "滿載12箱軍貨離奧斯陸南下西非");
        else if(ts.Rules.Pier.SailableDays()<34){
            sail.SailToPort(8,mode,25,"奧斯陸補給");
            ts.DepartManual(true,"南下西非");
        }''')
    if name=="TapeSession.cs":
        key="        var r = Driver.Execute(op);"
        assert s.count(key)==1
        s=s.replace(key,"        op=VisibleSteering.Map(this,op);\n"+key)
        wheel=(lab/"audit"/"VisibleSteering.cs").read_text()
        s='using Uw4.Core.Sailing;\nusing System.Text.Json;\n'+s+'\n'+wheel[wheel.index("internal static class VisibleSteering"):]
    if name=="CampaignSeaEastEnd.cs":
        s=s.replace('        Console.WriteLine($"[FINISH]','        VisibleSteering.Report();\n        Console.WriteLine($"[FINISH]')
    if name=="CampaignAfricaIndia.cs":
        mark="        // ★R2 零折返由西向東"
        assert s.count(mark)==1
        s=s.replace(mark,'''
        if(ts.CurrentTown==38 && ts.IsInTownIdle()){
            var ps=ts.World.TownStatics[38];
            for(int delay=0;delay<=3;delay++){
                bool nearEnemy=false;
                for(int id=0;id<ts.World.Fleets.Length;id++){
                    var fl=ts.World.Fleets[id];
                    if(id==ts.World.PlayerFleetId||(fl.NavigationFlags&1)!=0||fl.ShipInstanceIds[0]>=ts.World.Ships.Length)continue;
                    int east=fl.PosX-ps.SeaEntryX,south=fl.PosY-ps.SeaEntryY;
                    if(Math.Abs(east)>400||Math.Abs(south)>400)continue;
                    var kind=ts.Rules.NavalBattle.ClassifyEncounter(fl);
                    if(kind==NavalBattleRules.EncounterKind.None)continue;
                    bool risk=east>=-135&&east<=290&&south>=-120&&south<=300;
                    LogM($"[R3GULF] delay={delay} fleet={id} pos={fl.PosX},{fl.PosY} off={east},{south} mode={fl.ActionOrderMode} force={fl.ForceId} kind={kind} risk={risk}");
                    if(risk)nearEnemy=true;
                }
                if(!nearEnemy)break;
                if(delay>=3){LogM("[R3GULF] persistent traffic, use standard departure");break;}
                ts.RestAtInn("出口有敵艦，檢查明日位置");
            }
        }
'''+mark)
        k="        if (!SafeIndiaFirst())"
        j=s.index(k,s.index("// ★Wave 8e"))
        s=s[:j]+'''        if(ts.CurrentTown==42&&!SafeIndiaFirst()&&ts.IsInTownIdle()){
            LogM($"[R3GULF] T42 target={MaxRivalInfluence(ts,3)+50}");
            ts.Reach(3,MaxRivalInfluence(ts,3)+50);
        }
'''+s[j:]
    return s
f19.f19=attach
sys.argv.insert(1,str(lab/'r6'))
runpy.run_path(str(lab/'relay-x2-mix.py'),run_name='__main__')
