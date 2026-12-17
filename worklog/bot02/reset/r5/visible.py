#!/usr/bin/env python3
"""Run R5 cape.py with audit/VisibleSteering.cs. Ex: python3 visible.py .. ../r6 GAME SOURCE OUT joint99"""
from pathlib import Path
import os,sys
os.environ.setdefault("DOTNET_GCHeapHardLimit","0x65000000")
s=Path(__file__).with_name("cape.py").read_text()
needle='exec(compile(s,"cargo.py","exec"))'
assert s.count(needle)==1
s=s.replace(needle,r"""
ch('ui.build(game,stage,source)','''ui.build(game,stage,source)
code=(reset/"audit"/"VisibleSteering.cs").read_bytes()
if hashlib.sha256(code.rstrip(b'\\r\\n')).hexdigest()!="f10e69fa35aedc000f13771ca469a7e25f6d88a37bc40b0a52743e28a950006f":raise ValueError("pin VisibleSteering.cs to 6a1d93e")
(stage/"VisibleSteering.cs").write_bytes(code)
for fn,k,v in (("TapeSession.cs","var r = Driver.Execute(op);","op = VisibleSteering.Map(this, op);"),("CampaignRound2.cs",'Console.WriteLine("RESULT_JSON:',"VisibleSteering.Report();")):
    u=stage/fn
    u.write_text(repl(u.read_text(),k,v+" "+k))
''')
ch('("[R5X]","★E261"','("[R5X]","[VISIBLE-STEER-","★E261"')
ch('max_workers=2','max_workers=1')
ch('BASRA_REST="0"','BASRA_REST=os.getenv("BASRA_REST","0")')
exec(compile(s,"cargo.py","exec"))""")
exec(compile(s,"cape.py","exec"))
