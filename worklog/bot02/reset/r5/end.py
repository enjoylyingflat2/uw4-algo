#!/usr/bin/env python3
"""R5 true-control finish: hunt directly from Surabaya and buy fin on same landing. Same args as return.py."""
from pathlib import Path
def finishSea(r,repl):
    r=repl(r,'int huntPortId = 80)','Func<bool> buyFin5, int huntPortId = 84)')
    r=repl(r,'opt, huntPortId: 80);','opt, TryBuySharkFinAtSurabaya, huntPortId: 84);')
    a=r.index('        if (ts.Session.Pending.Screen == ScreenId.OceanSceneView)',r.index('throw new InvalidOperationException($"嘗試 {tries} 次出港仍未取得 #4 幼魚！");'))
    b=r.index('        if (seatedSailSlots.Count > 0)',a)
    r=r[:a]+r'''
            Console.WriteLine($"[R5END] hunt port={targetHuntPort} rounds={tries} fin ready t={ts.Tick}");
            if(ts.Session.Pending.Screen==ScreenId.OceanSceneView)
                sail.SailToPort(84,mode,20,"取幼魚後直接泗水補給換魚翅");
            if(ts.CurrentTown!=84){
                ts.DepartManual(true,"直接泗水換魚翅");
                sail.SailToPort(84,mode,20,"直接泗水換魚翅");
            }
            if(!buyFin5()) throw new Exception("E105 no fin @84");
            ts.DepartManual(true,"載魚翅直接回麻六甲");
            sail.SailToPort(47,mode,30,"載魚翅回麻六甲處理 E264");
            Console.WriteLine($"[R5END] direct roundtrip completed t={ts.Tick}");
    '''+r[b:]
    return r
if __name__=="__main__":
    p=Path(__file__).parent
    t=(p/"return.py").read_text()
    key='f.write_text(t)'
    assert t.count(key)==1
    t=t.replace(key,key+"""
g=stage/"CampaignSeaEastEnd.cs"
g.write_text(finishSea(g.read_text(),repl))
""")
    exec(compile(t,"return.py","exec"))
