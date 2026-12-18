# R86 independent reproduction (research, not a submitted tape)

A second worker downloaded the exact hosted source archive at 88088b12752ccaf40de3f56c00b52e7c707f0a5a, verified SHA-256 49a15997e8a1a89007383ab05c60aba714364becda88fa9bdfe7cba1ce42d9a1, extracted to a fresh directory, and built its own binary. Core f65a9713691fa784f2ab7332ec59044dd190a08a, data 8f495a4803c97ec0fa1136b9, seed 503003, Title start, flags from the same recipe. No Core changes or inherited binary.

| Metric | Independent actual result |
| --- | --- |
| Game time | D1093+3 / 52,467 ticks |
| Operations | 14,140,655 |
| Cash | 8,912,262 |
| End flags | Actual item ownership #148–154, E54, E56, first TitleView |
| End signature | 528d3c32972e6c19 |
| Exit and runtime | 0, 115.51 s runner / 115.96 s process |

All deterministic fields match the first run. Independent raw log SHA-256 58f8d5d0d988ac67e4dd4e2bc72e39c0322f75729d7827f0ca462ac1244db56e. The run used `--notape`: not an official tape replay, not under 1,000 days.
