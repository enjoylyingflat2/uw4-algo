#!/usr/bin/env python3
"""UI only / no tape: R6 relay + F19 x2. Keep this file next to f19.py.
In a clean process: python3 relay-x2.py PATH_TO_R6_DIR GAME out 56000000
R6 dir must contain relay.py, run.py, R6Relay.cs. CLI args passed through to relay.py.
"""
from pathlib import Path
from importlib.util import spec_from_file_location, module_from_spec
import os,sys
# f19.py references the reset runner module. Load it in isolation, then let relay.py import its own run.py.
from f19 import f19
p=Path(sys.argv.pop(1)).resolve()
sys.path.insert(0,str(p))
sys.modules.pop("run",None)
spec=spec_from_file_location("ui_relay",p/"relay.py")
ui=module_from_spec(spec)
spec.loader.exec_module(ui)
original=ui.apply
# R5 mix, ghost.py @ 25594911af455fd3bb74f39930bb2d58feffad60; R2a excluded
def repl(s,k,v):
    if s.count(k)!=1:raise ValueError(k)
    return s.replace(k,v)
def mix(f,s):
    if f=="CampaignCaribbeanPart2.cs":
        s=repl(s,'int wantBuy3 = 3;','int wantBuy3 = Environment.GetEnvironmentVariable("R5G") switch { "light"=>2, "heavy"=>4, _=>3 };')
        s=repl(s,'        var appointed = new List<int>();','''
        if (Environment.GetEnvironmentVariable("R5G") is "caps" or "both")
            capCandidates=capCandidates.OrderByDescending(p=>ts.Rules.Ability.GetPersonStat(p,6,0,0)).ToArray();
        Console.WriteLine($"[C5] cap={string.Join(",",capCandidates.Where(p=>ts.Rules.Deck.CompanionPool().Contains(p)).Select(p=>$"{p}:{ts.Rules.Ability.GetPersonStat(p,6,0,0)}"))}");
        var appointed = new List<int>();''')
        s=repl(s,'        double targetDist = hasCulverin ? 66.0 : 58.0;', '''
        bool steer5 = Environment.GetEnvironmentVariable("R5G") is "helm" or "both" or "light" or "heavy" or "keep" or "mix";
        double targetDist = steer5 ? 47 : hasCulverin ? 66.0 : 58.0;
        double previous5 = targetDist;''')
        s=repl(s,'                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）','''
                if(steer5) {
                    double ahead = dist + Math.Clamp((dist-previous5)*1.5,-9,9);
                    previous5=dist;
                    int turn = (int)Math.Clamp(64-1.15*(ahead-targetDist),36,93);
                    if(dist>85) turn=14;
                    if(dist<32) turn=107;
                    h=(bearing+around*turn)&255;
                }
                // 避免撞進哈瓦那南側古巴海岸（FineY > 7400）''')
    if f=="CampaignSeaEastEnd.cs":
        a=s.index('        int shipCnt = ts.Bot.PlayerShips.Count();',s.index('OpenDockCrewAlloc(), "旗艦40餘船0"'))
        b=s.index('        ts.Submit(new ConfirmCrewAlloc(), "確認40/0水手");',a)
        s=s[:a]+"""
        int shipCnt = ts.Bot.PlayerShips.Count();
        var cv5=ts.Session.Screen.CrewAlloc!;
        int retain5=Environment.GetEnvironmentVariable("R5G") is "mix" or "keep" or "join" or "pure" ? 150 : 40;
        retain5=Math.Min(cv5.Target,Math.Min(cv5.Rows[0].Capacity,retain5));
        Console.WriteLine($"[KEEP5] t={ts.Tick} total={cv5.Target} cap={cv5.Rows[0].Capacity} keep={retain5}");
        for (int k=shipCnt-1;k>=0;k--) ts.Submit(new AdjustCrewAlloc(k,k==0?retain5:0),"R5 keep sailors");
"""+s[b:]
        s=repl(s,'int optDist = longRange ? 60 : 52;', 'bool orbit5 = Environment.GetEnvironmentVariable("R5G") is "mix" or "join"; int optDist = orbit5?46:longRange ? 60 : 52;')
        s=repl(s,'int outerPull = longRange ? 70 : 62;', 'int outerPull = orbit5?65:longRange?70:62;')
        s=repl(s,'int outerDirect = longRange ? 82 : 72;', 'int outerDirect = orbit5?79:longRange?82:72;')
        s=repl(s,'int innerPush = longRange ? 50 : 44;', 'int innerPush = orbit5?37:longRange?50:44;')
        s=repl(s,'int panicDist = longRange ? 40 : 35;', 'int panicDist = orbit5?31:longRange?40:35;')
    if "RngState" in s:raise ValueError(f)
    return s

def apply(name,s):
    r=f19(name,original(name,s))
    r=mix(name,r)
    if name=="CampaignAfricaIndia.cs":
        key='                if (ts.Session.Pending.Screen != ScreenId.OceanSceneView) ts.DepartManual(true, "R2單程赴卡利亥特(T42)");'
        if r.count(key)!=1:raise ValueError("R2 key")
        r=r.replace(key,'''                if(ts.CurrentTown==38&&ts.IsInTownIdle()){
                    for(int j=0;j<int.Parse(Environment.GetEnvironmentVariable("BASRA_REST")??"0");j++)
                        ts.RestAtInn("避開灣口海戰");
                }
''' + key)
    for forbidden in ("ResearchInit","RngState","SelectAutoSailTarget(","FramePhase("):
        if forbidden in r:raise ValueError(f"{name}: {forbidden}")
    return r
# Move the bulk of the zero-tick cash to Athens after getting the pot.
first=apply
def apply(name,s):
    s=first(name,s)
    if name=="TapeSession.cs":
        k='            if(Session.Pending.Screen==ScreenId.BootyCargoView)'
        s=repl(s,k,'            if(Session.Pending.Kind==PendingKind.YesNo&&Session.Pending.MsgId==884&&CurrentTown!=84){Answer(false,"保留原產物");continue;}\n'+k)
        s=repl(s,'        long beforeReach = Gold;', '        long beforeReach = Gold; var savedPhase=Phase;Phase="推骰";')
        s=repl(s,'        Console.WriteLine($"BOOST area=', '        Phase=savedPhase;Console.WriteLine($"BOOST area=')
    if name=="MainCampaign.cs":
        s=repl(s,'R6Open.Cash(ts,105,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));', 'R6Open.Cash(ts,105,int.Parse(Environment.GetEnvironmentVariable("R2_EARLY")??"1000000"));')
    if name=="CampaignMed.cs":
        s=repl(s,'        ts.DepartManual(true,"熱那亞直抵雅典");','''
        int p=int.Parse(Environment.GetEnvironmentVariable("R2_PORT")??"23");
        ts.DepartManual(true,"觸發 E80");
        sail.SailToPort(p,mode,30,"E80");
        LogM($"[POT] T{p} E80={ts.Session.EventRecordState(80).Completed} #102 flags={ts.World.Items[102].Flags}");
        if(!ts.Session.EventRecordState(80).Completed)ts.VisitFacilityForEvent(0,"E80 廣場");
        if(!ts.Session.EventRecordState(80).Completed)throw new InvalidOperationException($"E80 absent at T{p}");
        ts.DepartManual(true,"撈鍋");
        sail.SailToSearchItem(102,mode,28,"#102");
        if(!Held(ts,102))throw new InvalidOperationException("#102 absent");
        LogM($"[POT] #102 held, heading for T19");
''')
        s=repl(s,'        ts.BuyGuildItem(164,"神殿地圖");','''        ts.BuyGuildItem(164,"神殿地圖");
        R6Open.Cash(ts,102,int.Parse(Environment.GetEnvironmentVariable("R6CASH")!));
''')
    return s
origBuild=ui.build
def build(game,stage,src):
    origBuild(game,stage,src)
    target=stage/"R6Open.cs"
    s=target.read_text()
    s=repl(s,"if(prize==105){","if(prize is 105 or 102){")
    s=repl(s,"if(!Held(prize)||port!=47)", "if(!Held(prize)||port!=(prize==105?47:19))")
    s=repl(s,"prize==94?40000:76000", "prize==94?40000:prize==105?76000:240000")
    target.write_text(s.replace("麻六甲#105","轉資出售").replace("missing prize #105","missing local prize"))
ui.build=build
ui.apply=apply
os.environ["BOT02_MODE"]="x2"
os.environ['R5G']='mix'
sys.exit(ui.go())
