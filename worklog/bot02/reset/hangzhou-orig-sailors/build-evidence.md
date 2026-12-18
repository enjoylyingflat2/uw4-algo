# Isolated build-only, 2026-12-18 UTC
No UW4 native engine execution. The only managed executable run was the standalone synthetic test with no UW4 assembly references. Build stage reports exact local raw transcript SHA. Only workspace absolute path strings redacted to <CLOUD-WORKSPACE> in compiler.log, unit-compiler.log and build-report.json. This evidence covers build and predicates, never runtime API/context, berth, original pool or savings.

| artifact | local pre-redaction SHA256 | committed text SHA256 |
|---|---|---|
| hangzhou-orig-sailors.cs.diff | `b6ce7710026cbe5f3a3fc1ad7f7ce2c9634db0436f1cb2a6dee8d54183fe27ac` | `b6ce7710026cbe5f3a3fc1ad7f7ce2c9634db0436f1cb2a6dee8d54183fe27ac` |
| build-only.py | `189998d1cb956d912d5f01a19c5787912045d889af24d165f7be7a49980e9765` | `189998d1cb956d912d5f01a19c5787912045d889af24d165f7be7a49980e9765` |
| public-hz-tests.cs.txt | `dc656ee3c04ae98b9d1640a1ec250a1f65a788d8e265f00b142683cfe8b728df` | `dc656ee3c04ae98b9d1640a1ec250a1f65a788d8e265f00b142683cfe8b728df` |
| sources.sha256 | `868a8ed4907cb8ad4889979643f41562449f1ead443e87f05e6198887c8293e5` | `868a8ed4907cb8ad4889979643f41562449f1ead443e87f05e6198887c8293e5` |
| build-report.json | `bdac66a1b30acb2e2d9c003aacdb2b4f3d8fae5875708161c30dd7228e0dc99c` | `b3ef05f214aa1da2c88c3618f7351e72fa918df1cb62b31a95f1ba3e09eb1fd3` |
| compiler.log | `432de8db1cd5487dc8941c416aa5cb96ff12103469769900546500344c8d5ad5` | `04fca3424211f23729b22e75b02edc42852c5e934333f4ad5104186180f9f538` |
| unit-compiler.log | `3a20e25094c659c47eed9e12881fcdb5d4a05acf1224927cfcd2a67b24d85ad8` | `6cdda7df28c77547ff283fda551ccaa12d3468c9a11b2584330bcfb29ca6467d` |
| public-unit.log | `d156168e277a06193687b1d94b94e3033b3dd0cbe6389f237e32b20c0a11951a` | `d156168e277a06193687b1d94b94e3033b3dd0cbe6389f237e32b20c0a11951a` |
