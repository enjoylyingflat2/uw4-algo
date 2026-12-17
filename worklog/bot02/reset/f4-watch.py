#!/usr/bin/env python3
"""Apply to separate copy of W14 generated sources, before build. No Core changes."""
from pathlib import Path
import sys
p=Path(sys.argv[1])/'TapeSession.cs'
s=p.read_text()
k="    public TapeRecord Exec(TrialOp op, bool? signOverride = null)"
assert s.count(k)==1
s=s.replace(k,"    int watchDay=0;\n"+k)
k="        var r = Driver.Execute(op);"
assert s.count(k)==1
s=s.replace(k,k+'''
        if(r.Tick>=48 && (int)(r.Tick/48)>watchDay){
            watchDay=(int)(r.Tick/48);
            var f4=World.Forces[4];
            var spans=Enumerable.Range(0,World.Towns.Length).Select(n=>(n,p:World.Towns[n].ForceShares.Where(q=>q.ForceId==4).Sum(q=>(int)q.SharePercent))).Where(z=>z.p>0).ToArray();
            var orders=Enumerable.Range(0,World.Fleets.Length).Where(z=>World.Fleets[z].CommanderPersonId<World.Persons.Length && World.Persons[World.Fleets[z].CommanderPersonId].ForceId==4)
                .Select(z=>{var fl=World.Fleets[z];return $"#{z}/p{fl.CommanderPersonId}:T{fl.CurrentTownId}m{fl.ActionOrderMode}->T{fl.ActionTargetTownId}({fl.PosX},{fl.PosY})";});
            Console.WriteLine($"[F4TRACE] t={r.Tick} D{watchDay} n={r.N} cap={f4.CapitalTownId} gold={f4.TreasuryGold} T61={string.Join(',',World.Towns[61].ForceShares.Select(q=>$"{q.ForceId}:{q.SharePercent}"))} shares={string.Join(',',spans.Select(z=>$"{z.n}:{z.p}"))} {string.Join(' ',orders)}");
            if(spans.Any(z=>z.n==61)||watchDay>=369)throw new Exception("F4 probe stop, no completion claim");
        }''')
p.write_text(s)

