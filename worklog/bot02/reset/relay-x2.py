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
def apply(name,s):
    r=f19(name,original(name,s))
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
ui.apply=apply
os.environ["BOT02_MODE"]="x2"
sys.exit(ui.go())
