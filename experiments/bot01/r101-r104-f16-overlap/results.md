# F16 clearance overlap (seed 503003, f65, canonical R94 options)
Apply each patch independently against R94 (R91_T29_RECEIPT=1 R94_R91_T47_RECEIPT=1). All finishes used --notape. Complete in-game clears are not official full-tape replay.

| Run/config | F16 dissolution tick | Finish tick | Day + tick |
|---|---:|---:|---:|
| R94 control | 43768 | 51632 | 1075+32 |
| R101_REMOTE=52, T83 target | 43508 | 51484 | 1072+28 |
| R101_REMOTE=53, T83 target | 43887 | 52102 | 1085+22 |
| R102_REMOTE=51, T50 target (no letters accepted) | 43768 | 51748 | 1078+4 |
| R102_REMOTE=52, T50 target | 43467 | 51450 | 1071+42 |
| R103_DIRECT_JAKARTA=1, only T50 initial scout | 44181 | 52100 | 1085+20 |
| R104_REMOTE=pair, T50/T83 | 43083 | 51694 | 1076+46 |
| R104_REMOTE=four, T50/T83 alternating | 43406 | 51540 | 1073+36 |

Best R102: two native letters from Delnat T52 t41651/t41699 cost 96 ticks gross, then overlap with movement and settlement. F16 dissolved at T51, E112 on T51 pier at 43467, E263 at Malacca t43591. Finished at t51450 (-182 vs R94), all seven proofs/#148–154, E54/E56/Title true, 14,138,807 ops, gold9,023,725, end signature 883e7c07e30b88e3. Fresh R94 source copy + archived patch reproduced exact result; filtered substantive logs match. Strict sub-1000 gap 3,451 ticks, 71d43.

R104 pair dissolved earlier by 685t against R94 but lost the advantage by Title; don't use its earlier milestone as a better record. R103 arrived at T51 614t sooner vs R94 but skipped discovery of Manado T93, where enemy 5% lingered. Candidate for another pass: keep direct Jakarta opening, insert native T93 discovery/clear as geographically sensible, then test capital letters before leaving T52. No proven additional savings yet.
