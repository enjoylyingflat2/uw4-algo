#!/usr/bin/env python3
"""Call exactly as r5.py; applies one bounded change per run. Uses the same full-end gate."""
from pathlib import Path
src=Path(__file__).with_name("r5.py").read_text()
def patch5(old,new):
    global src
    if src.count(old)!=1: raise ValueError(old)
    src=src.replace(old,new)
patch5('["base","auto","plain"]','["late","lateplain","last","northskip","northmerge","lateall"]')
patch5('["base","auto","plain","combat"','["late","lateplain","last","northskip","northmerge","lateall","base","auto","plain","combat"')
patch5('public bool AutoCut => V5 is', '''public bool AutoCut =>
        (CurrentTown==47 && ((V5 is "late" or "lateplain" or "lateall") && ((World.Items[4].Flags & DeckRules.PlayerHeldFlag)!=0 || (World.Items[178].Flags & DeckRules.PlayerHeldFlag)!=0)
            || (V5=="last" && (World.Items[178].Flags & DeckRules.PlayerHeldFlag)!=0))) || V5 is''')
patch5('V5!="plain"', 'V5 is not ("plain" or "lateplain" or "last")')
patch5('V5 is "combat" or "all" or "shark"','V5 is "combat" or "all" or "shark" or "lateall"')
patch5('    elif f=="CampaignNorthProof.cs":', '''    elif f=="CampaignNorthProof.cs":
        s=repl(s,"if (ts.Bot.PlayerShips.Sum(s => s.SailorCount) < minNeed)",'if (TapeSession.V5 is not ("northskip" or "northmerge") && ts.Bot.PlayerShips.Sum(s => s.SailorCount) < minNeed)')''')
patch5('public bool AutoCut =>','public bool AutoCut => (V5=="northmerge" && CurrentTown==0) ||')
exec(compile(src,"r5.py","exec"))
