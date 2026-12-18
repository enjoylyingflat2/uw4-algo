# Seoul existing tape: verified replay, zero observed gain at current boundary

Pinned f65/Data 8f495a4803c97ec0fa1136b9, title hero 3 seed503004. Ran the passive ALGO observer from true title. Both start signatures confirmed. **16,426/16,426 records match** N/K/accepted/time/gold/rule/flow; actual terminal rule `735382fcc81c1809`, flow `e1|pAction/TownSceneView|tTownSceneView/TownSceneView|dq0|aw0|ev8|bp1`. Stops at Seoul, not an official full game tape. Observer source and input SHA are in this folder.

| Record | Native input / time | Expected fine movement |
|---|---|---|
| 16151–16153 | SailStep, pre-heading 24 / full sail angle42 | +185, −278 on every step, unique raw speed335 from pinned fixed-point direction table |
| 16152 | t5045→5046, cell42/8→42/7, current angle240→0 at strength4 | Same movement; a useful negative control, not a speed gain |
| 16156 | SteerWheel, zero elapsed ticks | No movement |
| 16217 | t5087→5088, heading25, gust0→1 at midnight | +205, −292, unique raw speed358 |

Movement uses the destination tick's weather **at the old position** with the pre-turn heading and real accepted sail angle; do not confuse the newly entered cell or newly applied rudder with conditions used for that movement. For the forward formula, derive hull powers/RowingSize/RequiredCrew from pure rule queries, record actual mobile sailors/fatigue, row rooms/figurehead, lock/anchor/turn state once per state change. Accept only exact native positions and turn/trim before scoring alternate actions. The midnight candidate must match where a stale forecast does not; same-result boundary rows count zero benefit. No alternative equal-endpoint run, so this is not evidence for a 12-tick policy gain.
