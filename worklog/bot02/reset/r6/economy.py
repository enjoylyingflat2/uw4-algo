#!/usr/bin/env python3
"""R6.6 normal UI: place P14 before T47 #105 and recover the normal guild after a forced town exit."""
import combo, os
old=combo.apply
def apply(name,s):
    s=old(name,s)
    if name=="MainCampaign.cs":
        anchor='        R6Open.Cash(ts,105,'
        s=combo.replace(s,anchor,'''        SeatOfficer(ts,14,19,"麻六甲售貨前改派 P14 主計");
        Console.WriteLine($"[R66] purser={ts.World.FlagshipCabinPersonIds[19]} tick={ts.Tick} gold={ts.Gold}");
'''+anchor)
    if name=="TapeSession.cs":
        marker='        Submit(new SelectGuildMenu(0), $"取得 {itemName}：查買寶物清單");'
        s=combo.replace(s,marker,'''        if(IsInTownIdle()){
            Console.WriteLine($"[R66] T{CurrentTown} back to town, retry guild once");
            Submit(new EnterFacility(5),"事件後再入公會");
            ClearDialogs();
        }
        if(Session.Pending.Screen!=ScreenId.GuildMenu) throw new Exception("No guild after event");
'''+marker)
    return s
combo.apply=apply
if __name__=="__main__":raise SystemExit(combo.go())

