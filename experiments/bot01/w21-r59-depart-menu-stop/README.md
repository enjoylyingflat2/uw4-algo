# R59 first attempt: stopped at native departure menu, training untested

Pinned game f65a9713691fa784f2ab7332ec59044dd190a08a, data 8f495a4803c97ec0fa1136b9, 503003. Normal resources, no Core/save edits, no official tape. Based on R56 ffedb528dcfd4cffc0f01140e36c56ed7a9bab0b (fully reconstruct that before applying `r59-as-run.patch`; git apply --check passed). This directory is the actual original code and complete raw output, not a fixed or rerun result.

The candidate moves the old single 30,000 normal search loop to after E142 in T57. Because the initial loop was omitted, the ordinary same opening got T57 E142 at t644 (D13+20)/n125659, versus R56 t653, all original people and P28 healthy, real P28 L94/S6 99. #9 hull 80/80, 84 crew vs required 74, water/food225. Native supply cost **50 gold total**, water and food both became 250. The adapter entered the game's legitimate DepartMenu after SelectPierMenu(0), then failed closed at t644/n125663/rs c106f405ce4a9b8d because it had not supplied the original separate manual choice SelectDepartMenu(0). No actual dock departure, new exploration, second Beijing approach, T47 or E134. The route/training hypothesis was not tested; no promotion. Native menu sequence already exists unchanged in TapeSession.cs:675–678 and pinned f65 PierFlow.cs:84 onward.

Only one original process: 22:14:04.764 to 22:14:08.856 Asia/Taipei; build 5.298s (0 errors, two inherited R54 warnings), run 4.090s/exit2. Full raw SHA256 70d62f8bc687a1140fd8498493a8139600c69783709da9894f1ec0f543ef1eac; patch SHA256 957fa462515ea34164f4e5dcf61aaca24076fb8bbccec25fd07162640eaf9173.

Use R56 reproduction env/normal commands with `--notape`; this snapshot is intentionally archival and should not be rerun as an optimization.
