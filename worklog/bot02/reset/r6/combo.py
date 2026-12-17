#!/usr/bin/env python3
"""R6.5: one-process UI-only opening wired into pinned Sprint; never submit --notape output."""
import argparse, pathlib, subprocess, time, os, sys, json, hashlib
P=pathlib.Path
from run import SOURCE, CORE, git
def replace(s,a,b):
    if s.count(a)!=1: raise ValueError(a)
    return s.replace(a,b)
def direct(name,s):
    if name=="CampaignCaribbean.cs":
        return f19(name,s)
    if name=="CampaignMed.cs":
        return lime(name,s,"r2a").replace('        sail.SailToSearchItem(51,mode','        if((ts.World.Items[51].Flags&3)==1) sail.SailToSearchItem(51,mode')
    if name=="CampaignNorthLime.cs":
        a=s.index('        // 2. 塞爾維亞(T13) → 南特(T4)')
        b=s.index('        var legLime =',a)
        return "using Uw4.Core.Prompts;\n"+s[:a]+"""
        bool near = false;
        if(Held(ts,51)){
            ts.DepartManual(true,"T13直返聖喬治");
            sail.SailToPort(29,mode,50,"T13→聖喬治");
            var req=ts.Rules.Requests;
            int af=ts.World.Forces[3].SeaAreaInfluence[2];
            var map=ts.World.Items[191];
            int visit=0,cancelled=0;
            uint begin=ts.Tick;
            long funds=ts.Gold;
            void Act(PlayerAction a){ts.Submit(a,"聖喬治公會委託");ts.ClearDialogs();}
            while(visit<16 && !req.HasActive && af>=500 && map.HomeTownId==98 && (map.Flags&20)==0 && (map.Flags&3)!=1 && ts.Gold>funds-1800000){
                if(visit==0)for(int i=0;i<int.Parse(Environment.GetEnvironmentVariable("R64_INN")??"0");i++){
                    Act(new EnterFacility(8));if(!ts.IsInTownIdle()) Act(new LeaveFacility());
                }
                Act(new EnterFacility(5));
                if(ts.IsInTownIdle()){visit++;continue;}
                if(ts.Session.Pending.Screen!=ScreenId.GuildMenu)throw new Exception("Expected T29 guild");
                var list=req.TownList(29).ToList();
                LogM($"[R64] visit={++visit} list={string.Join(',',list.Select(i=>$"{req.Slots[i].Kind}:{req.Slots[i].ItemId}"))}");
                if(list.Count==0){Act(new SelectGuildMenu(5));break;}
                bool stop=false;
                while(list.Count>0 && ts.Gold>funds-1800000){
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
            LogM($"[R64] shortcut={near} visits={visit} cancels={cancelled} delta_t={ts.Tick-begin} paid={funds-ts.Gold} flags21={ts.World.Items[21].Flags}");
            if(!near){
                ts.DepartManual(true,"公會無萊姆，復原航線");
                sail.SailToPort(32,mode,30,"經綠角補給");
            }
        }
        if(near){
            ts.DepartManual(true,"離聖喬治搜萊姆");
        }else{
"""+s[a:b]+"""
        }
"""+s[b:]
    if name=="CampaignNorthProof.cs":
        t=lime(name,s,"r2a")
        l='        sail.SailToPort(2,mode,34,"T1→阿姆斯特丹");'
        r='        var legLon1 = sail.SailToPort(0, mode, 25,'
        t=t[:t.index(l)]+"        bool near = !ts.Session.EventRecordState(257).Completed;\n        if(near){\n"+t[t.index(l):t.index(r)]+"        }\n"+t[t.index(r):]
        a='        int e258Day = ts.Day;'
        b='        // 3. 30 天等待期'
        c='        MainCampaign.GiftItemInTavern(ts,128,"禮物#128");'
        t=t[:t.index(c)]+"        int e258Day=ts.Day;\n        if(near){\n"+t[t.index(c):t.index(b)].replace("int e258Day=ts.Day;","e258Day=ts.Day;")+"        }else{\n"+s[s.index(a)+len(a):s.index(b)]+"        }\n"+t[t.index(b):]
        return t
    return s
def f19(f,s):
    if f!="CampaignCaribbean.cs":return s
    a=s.index("            if(p==66||p==65) WithHuameiAsStaff")
    b=s.index("        // 2. 委拉克路斯(T65) 宣戰",a)
    s=s[:a]+"""
            var cfg = Environment.GetEnvironmentVariable("BOT02_MODE") ?? "x2";
            bool cap = p==ts.World.Forces[19].CapitalTownId;
            int maxLetters = int.Parse(cfg[1].ToString());
            bool edge99 = (cfg[0]=='x'||cfg[0]=='y') && (p is 67 or 70 or 66);
            bool scout = cfg[0]=='s' || (cfg[0]=='x'||cfg[0]=='y');
            int Flying(int t)=>ts.World.SchemeSlots.Count(i=>i.ForceA==3 && i.ForceB==19 && i.Kind==8 && i.TargetTownId==t);
            int volley=0;int capRounds=0;
            void TrySend(int r,int max){
                if(ts.CurrentTown!=p||ts.World.Forces[19].CapitalTownId==98||max<=0||Flying(r)>=max||
                    Pct(ts.World,r,19)==0||(ts.World.Towns[r].TownFlags&2)==0||
                    !ts.Rules.Town.IsFacilityOpen(p,4)||ts.Rules.Schemes.FreePlayerSlot()<0||!ts.Rules.Deck.CheckPlace(3,19).Ok)return;
                int sent=SendBadmouthAsHuamei(ts,19,r,max-Flying(r),"F19 清港預投 K8");
                if(sent>0){LogM($"[K8] {cfg} T{p}→T{r} *{sent}");volley+=sent;}
            }
            if(p is 70 or 66 or 65){
                foreach(int r in new[]{68,67,70,66,64}){
                    int left=Pct(ts.World,r,19);
                    if(r!=p&&left>0&&left<=17)TrySend(r,scout?Math.Min(4,(left+2)/3):1);
                }
            }
            if(cap){
                TrySend(p,maxLetters);
                capRounds=Flying(p);
            }
            if(edge99&&Pct(ts.World,p,3)==0&&EmptyPct(ts.World,p)>0){
                ts.SignContract(Math.Min(20,EmptyPct(ts.World,p)+Pct(ts.World,p,19)),"99邊緣搶佔");
                for(int inv=0;inv<5&&Pct(ts.World,p,19)>0&&Pct(ts.World,p,3)<99;inv++){
                    int want=Math.Min(20,99-Pct(ts.World,p,3));
                    if(ts.Rules.Town.IsFacilityOpen(p,6)||ts.Rules.Town.IsFacilityOpen(p,7))ts.InvestMilitary(want,"軍投留1");
                    else ts.InvestCommercial(want,"商投留1");
                }
                if(Pct(ts.World,p,19)>0)TrySend(p,1);
            }else{
                EnsureEmptyAndBuyOut(ts,p,19,20000);
            }
            if(cap&&capRounds<maxLetters&&Pct(ts.World,p,19)>0)TrySend(p,maxLetters);
            LogM($"逆向清港{p} [K8] {cfg} sent={volley}");
        }
"""+s[b:]
    key='            for(int i=0;i<10&&SchemeRules.State(ts.World,3,19)!=2;i++)ts.InvestCommercial(20,"同步開發哈瓦那");'
    s=replace(s,key,'            if(!Environment.GetEnvironmentVariable("BOT02_MODE")!.StartsWith("y"))\n'+key)
    key='            bool cap = p==ts.World.Forces[19].CapitalTownId;'
    s=replace(s,key,"""
            if(cfg[0]=='y' && p==64 && SchemeRules.State(ts.World,3,19)!=2){
                int empty=EmptyPct(ts.World,p);
                if(empty>0 && Pct(ts.World,p,3)==0)ts.SignContract(Math.Min(empty,20),"等待戰書同步簽約");
                for(int i=0;i<11&&SchemeRules.State(ts.World,3,19)!=2;i++)ts.RestAtInn("牙買加等戰書");
                LogM($"[K8] {cfg} 牙買加啟戰");
            }
            bool cap = p==ts.World.Forces[19].CapitalTownId;
""")
    return s
def lime(name,s,v):
    north=v in ("r2n","r2q")
    if name=="CampaignMed.cs":
        boost="""
        ts.Reach(2,500);
        LogM($"[B2] AF={ts.World.Forces[3].SeaAreaInfluence[2]} #51flags={ts.World.Items[51].Flags} @({ts.World.Items[51].PosX},{ts.World.Items[51].PosY}) #21={ts.World.Items[21].Flags} #191={ts.World.Items[191].Flags} ready={ts.Rules.Requests.TownList(29).Count}");
"""
        key='        ts.DepartManual(true, "離綠角→馬德拉");'
        s=replace(s,key,(boost if north else '')+key+'\n        sail.SailToSearchItem(51,mode,32,"綠角北撈銀盔");\n        LogM($"[B2] 銀盔#51flags={ts.World.Items[51].Flags}");')
        if not north:
            key='        ts.DepartManual(true, "離聖喬治→綠角");'
            s=replace(s,key,boost+key)
    if name=="CampaignNorthProof.cs":
        key='        var legLon1 = sail.SailToPort(0, mode, 25,'
        s=replace(s,key,"""
        sail.SailToPort(2,mode,34,"T1→阿姆斯特丹");
        ts.BuyGuildItem(162,"北海地圖#162");ts.BuyGuildItem(128,"瑪麗禮物#128");
        ts.Reach(0,700);ts.DepartManual(true,"赴倫敦送禮");
"""+key)
        a=s.index("        int e258Day = ts.Day;")
        b=s.index("        // 3. 30 天等待期",a)
        s=s[:a]+"""
        MainCampaign.GiftItemInTavern(ts,128,"禮物#128");
        for(int tr=0;tr<4&&Held(ts,128);tr++){
            ts.DrinkInTavern("倫敦認識瑪麗");MainCampaign.GiftItemInTavern(ts,128,"禮物#128");
        }
        ts.VisitFacilityForEvent(3,"倫敦碼頭 E256");
        ts.VisitFacilityForEvent(5,"倫敦公會 E257");
        if(Held(ts,21))ts.VisitFacilityForEvent(5,"倫敦公會 E258");
        int e258Day=ts.Day;
        LogM($"[B2] E256={ts.Session.EventRecordState(256).Completed} E257={ts.Session.EventRecordState(257).Completed} E258={ts.Session.EventRecordState(258).Completed} held21={Held(ts,21)}");
        if(Held(ts,21))throw new Exception("Lime not loaned");
"""+s[b:]
    return s

def apply(name,s):
    if name=="TapeSession.cs":
        s=s.replace("        ResearchInit();\n","")
        a=s.index("    private readonly HashSet<int> trained")
        b=s.index("    public void Reach(",a)
        s=s[:a]+s[b:]
        s=s.replace('        int start=Ops;uint tick=Tick;', '''        int start=Ops;uint tick=Tick;
        long beforeReach = Gold;
        Console.WriteLine($"[R62-REACH] T{CurrentTown} area={area} current={w.Forces[3].SeaAreaInfluence[area]} target={target} gold={Gold}");''')
        s=s.replace('            TreatTavern("區域勢力");','''            if(Gold<100000)throw new Exception($"R62 resource stop T{CurrentTown} area={area} got={w.Forces[3].SeaAreaInfluence[area]}/{target} spend={beforeReach-Gold}");
            TreatTavern("區域勢力");''')
        marker="            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 815)"
        s=replace(s,marker,"""            if (Session.Pending.Kind == PendingKind.YesNo && Session.Pending.MsgId == 884 && !(CurrentTown==84 && (World.Items[4].Flags&4)!=0))
            {
                Console.WriteLine($"[R64] q884 T{CurrentTown} tick={Tick} n={Ops} decline");
                Answer(false, "保留原產物，先回答交易所主管");
                continue;
            }
"""+marker)
    if name=="Program.cs":
        s=s.replace('if (cmd=="verify") return ResearchReplay.Verify(data,commit,outDir,fp);','if (cmd!="r2" || !args.Contains("--notape")) throw new Exception("expected no-tape run");')
    if name=="MainCampaign.cs":
        s=s.replace("        ts.StartHuameiFromTitle();","        ts.StartHuameiFromTitle();\n        R6Open.Cash(ts,94,160000);")
        line='        ts.VisitFacilityForEvent(1, "麻六甲交易所 E132");'
        s=s.replace(line,line+'\n        R6Open.Cash(ts,105,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));')
    if name=="SailingEngine.cs":
        s=s.replace('            _ts.SeaStep(1, $"{label} ({fxNow},{fyNow})");','            R6Open.TryTrain(_ts);\n            _ts.SeaStep(1, $"{label} ({fxNow},{fyNow})");')
    if name=="CampaignSeaEastEnd.cs":
        line="        bool atTitle = ts.Session.Pending.Screen == ScreenId.TitleView;"
        s=s.replace(line,line+'\n        Console.WriteLine($"[FINISH] tick={ts.Tick} rs={ts.Driver.SignNow()} seven={all7} E54={ts.Session.EventRecordState(54).Completed} E56={e56} title={atTitle}");')
    assert "ResearchInit" not in s
    s=direct(name,s)
    if name=="CampaignAfricaIndia.cs":
        anchor='                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, "R2單程赴卡利亥特(T42)");'
        s=replace(s,anchor,"""                if(ts.CurrentTown==38 && ts.IsInTownIdle()){
                    int nap=int.Parse(Environment.GetEnvironmentVariable("R65_STAY")??"2");
                    int distance=ts.World.Fleets.Where(f=>f.ForceId!=3 && (f.NavigationFlags&1)==0 && f.ShipInstanceIds[0]<ts.World.Ships.Length && (f.ForceId>=24||SchemeRules.State(ts.World,3,f.ForceId)==2||ts.Rules.NavalBattle.ClassifyEncounter(f)!=NavalBattleRules.EncounterKind.None)).Select(f=>Math.Max(Math.Abs(f.PosX-25352),Math.Abs(f.PosY-6714))).DefaultIfEmpty(9999).Min();
                    LogM($"[R65] T38 hostile={distance} stay={nap}");
                    for(int w=0;w<nap;w++)ts.RestAtInn("巴斯拉讓開出港水道");
                }
"""+anchor)
    if name=="CampaignMed.cs":
        anchor='        ts.DepartManual(true, "離開普敦→卡里比布V9");'
        s=replace(s,anchor,'        if(Environment.GetEnvironmentVariable("R65_LOW")=="1"&&ts.Rules.Town.IsFacilityOpen(35,4)) ts.Reach(2,500);\n'+anchor)
        anchor='        ts.BuyGuildItem(164,"神殿地圖");'
        s=replace(s,anchor,anchor+'\n        if(Environment.GetEnvironmentVariable("R65_LOW")=="1"&&ts.Rules.Town.IsFacilityOpen(19,4)) ts.Reach(1,1360);')
    if name=="CampaignCaribbean.cs":
        anchor='            LogM($"逆向清港{p} [K8] {cfg} sent={volley}");'
        s=replace(s,anchor,'            if(Environment.GetEnvironmentVariable("R65_LOW")=="1" && p==67 && ts.Rules.Town.IsFacilityOpen(67,4)) ts.Reach(6,1100);\n'+anchor)
    if name=="CampaignNorthLime.cs":
        s=replace(s,'if (ts.Rules.Pier.SailableDays() >= 28)','if (ts.Rules.Pier.SailableDays() >= int.Parse(Environment.GetEnvironmentVariable("R65_PIER")??"28"))')
    return s
def build(game,stage,src):
    for name in sorted(BLOBS):
        if name=="ResearchReplay.cs":continue
        b=(src/name).read_bytes() if src else git(P.cwd(),"show",SOURCE+":tools/huamei-b-sprint/"+name)
        if hashlib.sha1(b"blob "+str(len(b)).encode()+b"\0"+b).hexdigest()!=BLOBS[name]:raise ValueError(name)
        (stage/name).write_text(apply(name,b.decode("utf-8")),encoding="utf-8")
    (stage/"R6Open.cs").write_bytes(P(__file__).with_name("R6Relay.cs").read_bytes())
def go():
    ap=argparse.ArgumentParser()
    ap.add_argument("game",type=P)
    ap.add_argument("out",type=P)
    ap.add_argument("cash",type=int,choices=range(2000000,80000001,40000),metavar="GOLD")
    ap.add_argument("--source",type=P)
    arg=ap.parse_args()
    game=arg.game.resolve();stage=arg.out.resolve()
    if git(game,"rev-parse","HEAD").decode().strip()!=CORE or git(game,"status","--porcelain","--untracked-files=no"):sys.exit("Expected clean Core")
    stage.mkdir(parents=True,exist_ok=False)
    build(game,stage,arg.source)
    env=dict(os.environ,DOTNET_NOLOGO="1",DOTNET_CLI_TELEMETRY_OPTOUT="1",R6CASH=str(arg.cash),BOT02_MODE='x2')
    rec=dict(core=CORE,source=SOURCE,cash=arg.cash)
    for key,cmd in [("build",["dotnet","build","Sprint.csproj","-c","Release","-p:GameRoot="+str(game),"-p:NuGetAudit=false","-p:UseSharedCompilation=false","--disable-build-servers"]),("run",["dotnet","bin/Release/net10.0/Sprint.dll","r2",str(game),str(stage),"--notape"])]:
        t=time.monotonic();log=stage/(key+".log")
        with log.open("wb") as f:
            try:ret=subprocess.run(cmd,cwd=stage,stdout=f,stderr=subprocess.STDOUT,env=env,timeout=578).returncode
            except subprocess.TimeoutExpired:ret=124
        rec[key+"_s"]=round(time.monotonic()-t,3)
        rec[key+"_exit"]=ret
        rec[key+"_sha256"]=hashlib.sha256(log.read_bytes()).hexdigest()
        (stage/"report.json").write_text(json.dumps(rec,indent=2)+"\n",encoding="utf-8")
        print(json.dumps(rec)); print(log.read_text(encoding="utf-8")[-1800:],flush=True)
        if ret:return ret
    return 0 if "seven=True E54=True E56=True title=True" in log.read_text(encoding="utf-8") else 3
BLOBS={
  "CampaignAfricaIndia.cs": "e075af31be8fc99271b0038e3d29f656262fcb59",
  "CampaignCaribbean.cs": "431eb26831945be86917a3583e94310a2cf3a3e4",
  "CampaignCaribbeanPart2.cs": "f76a7827291c1dde9ef8069cfc747407cb0c935a",
  "CampaignMed.cs": "88911ce02d0e44b6bb473dced06d1d099c4e6d99",
  "CampaignNorthLime.cs": "4e2d82906507044431602ab8ff8da2a081e45ffa",
  "CampaignNorthProof.cs": "e72f37900c577b3d78a5fff82bb876c24e27f6ae",
  "CampaignRound2.cs": "303beb070d7160e356299a7e2540f222f0c68ea1",
  "CampaignSeaEastEnd.cs": "208e303e5120c39f38c8372811e1b89bb2a634f1",
  "MainCampaign.cs": "e02c459e1ffb8877a572bcbd66bd1ef7c0000bcf",
  "Program.cs": "1bc269691a7577fb2289813e3899517b69bf8ef9",
  "R2Options.cs": "b92b9c49992883dabeeab5d124cd3e8da326186e",
  "ResearchReplay.cs": "e56f0d9083c5f5f956609b60e86caa943bbb44ff",
  "SailingEngine.cs": "294fd9652980f2d5d849fe4d594e98bc0ae445df",
  "Sprint.csproj": "36d1e53fb6396ecaf328db2a141951a195a5df06",
  "TapeSession.cs": "ee77fd3807beeca98168e175bd85a72474c2ccc7"
}

if __name__=="__main__":sys.exit(go())

