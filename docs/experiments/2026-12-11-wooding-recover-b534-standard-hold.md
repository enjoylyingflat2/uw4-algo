# Wooding: retain the established replay after B534 shipyard fixes

Verified official/executed `42d3b840f3c9de567bf6098d437596cac9909a08`. Compared to `3e35938a90e039e7853bb7aa627a7f305da8b646`, four changed runtime files fetched as exact Git blobs then rebuilt. Single fresh rich game; log SHA256 `b97fb323755649f3b15db78f15a10f04ebfdf451d32b5ca7c182f6207a694acf`.

The former expansion slot24 now correctly adds a hull modification, increasing each escort quote 26,300/3d → 27,500/4d. That genuine route still earned #188 t10756 but left the ships at (32299,9340) with empty stores; real attempt to reach Brunei stopped after 188 ticks below crew reserve, no berth. No claim of a Core bug: the route assumption changed.

Instead use ordinary cargo room17, converting to supply while leaving slot24 blank21. All four escorts kept three gun rooms/four supply rooms, the same true t7501 readiness and 26,300/3d quotes. Actual #188 at t10432, five/#187 t108153, #41 actual two-hull victory t117956, and clean return to Havana t118183 on the current Core. t118231 Havana foe4→1, #19 still neutral. Neither #22 nor #18 has been extinguished in this execution.

```csharp
// Inside the existing type-7 escort remodel branch, before requesting the existing weapon quote:
int original = s.Screen.Remodel!.Rooms[17];
for(int k=0;k<12;k++){
    Do(new RemodelAction(17));
    if(s.Screen.Remodel!.Rooms[17] is var room && (room==9 || room==original)) break;
}
Need(s.Screen.Remodel!.Rooms[17]==9 && s.Screen.Remodel!.Rooms[24]==21,
     "normal cargo conversion to supply, extension untouched");
```

Apply to the prior early-ready replay; keep the active b534 official Core. No edit to Core was made.
