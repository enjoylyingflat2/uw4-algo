#!/usr/bin/env python3
"""Cross R5 cargo × R4 early × F12 Cape options.
Usage: python3 cape.py RESET_DIR R6_DIR GAME SOURCE OUT joint joint99 r499 r4k8
Place r4/real.py at RESET_DIR/r4/real.py. Requires cargo.py in the same directory.
"""
from pathlib import Path
import sys
s=Path(__file__).with_name("cargo.py").read_text()
def ch(x,y):
    global s
    assert s.count(x)==1,x
    s=s.replace(x,y)
ch('("early","hull","joint","base")','("joint","joint99","r499","r4k8","jointk8","jpre","r4pre","r4")')
ch('runner=(reset/"relay-x2-mix.py").read_text()','runner=(reset/"r4"/"real.py").read_text()')
ch('env=dict(env,R5X=v)','env=dict(env,R5X=("joint" if v.startswith("j") else "base"),R4="early",R5CAP=v)')
ch('max_workers=3','max_workers=2')
ch('    return s\nui.apply=cargo',r"""
        s=repl(s,'            CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 35, 12, reserveGold: 55000);', '''
            var variant35=Environment.GetEnvironmentVariable("R5CAP")!;
            LogM($"[R5X] T35 {variant35} F3={Pct(ts.World,35,3)} F12={Pct(ts.World,35,12)} tavern={ts.Rules.Town.IsFacilityOpen(35,4)}");
            if (variant35.EndsWith("99") && (Pct(ts.World,35,3)>0||EmptyPct(ts.World,35)>0) && Pct(ts.World,35,12)>0) {
                if(Pct(ts.World,35,3)==0) ts.SignContract(Math.Min(20,EmptyPct(ts.World,35)+Pct(ts.World,35,12)),"開普敦簽約");
                for(int k=0;k<5 && Pct(ts.World,35,3)<99 && Pct(ts.World,35,12)>0;k++){
                    int amount=Math.Min(20,99-Pct(ts.World,35,3));
                    if(ts.Rules.Town.IsFacilityOpen(35,6)||ts.Rules.Town.IsFacilityOpen(35,7)) ts.InvestMilitary(amount,"開普敦壓99");
                    else ts.InvestCommercial(amount,"開普敦壓99");
                }
            } else CampaignCaribbean.EnsureEmptyAndBuyOut(ts, 35, 12, reserveGold: 55000);
            LogM($"[R5X] T35 after F3={Pct(ts.World,35,3)} F12={Pct(ts.World,35,12)}");
''')
        s=repl(s,'        // 首輪先南下開普敦(T35', '''
        var opt35=Environment.GetEnvironmentVariable("R5CAP")!;
        bool use35=opt35.EndsWith("99")||opt35.EndsWith("k8")||opt35.EndsWith("pre");
        void Cover(int t,int limit){
            int here=ts.CurrentTown,left=Pct(ts.World,t,12);
            if(!use35||left<=0||left>18||!ts.IsInTownIdle()||!ts.Rules.Town.IsFacilityOpen(here,4)||
                ts.Rules.Schemes.FreePlayerSlot()<0||!ts.Rules.Deck.CheckPlace(3,19).Ok)return;
            int amt=Math.Min(limit,(left+2)/3)-ts.World.SchemeSlots.Count(i=>i.ForceA==3 && i.ForceB==12 && i.Kind==8 && i.TargetTownId==t);
            if(amt<=0)return;
            int sent=CampaignCaribbean.SendBadmouthAsHuamei(ts,12,t,amt,"東非順向減持");
            LogM($"[R5X] T{here}→T{t} {left}% K8 *{sent}");
        }
        // 首輪先南下開普敦(T35''')
        s=repl(s,'            if (Pct(ts.World, pId, 12) <= 0 && EmptyPct(ts.World, pId) <= 0) continue;', '''
            if(use35){
                Cover(35,4);
                if(pId==35 && Pct(ts.World,35,12)<=18)continue;
                if(opt35.EndsWith("pre") && pId==37) Cover(34,3);
            }
            if (Pct(ts.World, pId, 12) <= 0 && EmptyPct(ts.World, pId) <= 0) continue;''')
    return s
ui.apply=cargo""")
exec(compile(s,"cargo.py","exec"))
