#!/usr/bin/env python3
"""Post-run 503003 control comparison; does not start anything. Source/authorizations checked separately."""
import hashlib
import json
import re
import sys
from pathlib import Path

if len(sys.argv) != 3:
    raise SystemExit("verify-control.py NEW_CONTROL_STDOUT SEALED_NATIVE_CREW_RECEIPTS_LOG")
candidate, archive = [Path(arg) for arg in sys.argv[1:]]
original = archive.read_bytes()
assert hashlib.sha256(original).hexdigest() == "5cf01d4535d2a949dbe77af797a4de97b83d811823b585106205cbfd3d34417a"
lines = candidate.read_text(encoding="utf-8").splitlines()
receipt = [s for s in lines if s.startswith("[E113-RECEIPT]")]
assert receipt == original.decode("utf-8").splitlines(), "native q/crew/supply transcript changed"
portability = [s for s in lines if s.startswith("[E113-PORTABILITY]")]
assert len(portability) == 3 and all(word in line for word,line in zip((
    "same-session E113 baseline zero", "W26 live E112/E263 once each", "original T47 caller E113/E264 once each #178 true"),portability))
assert "(t=46461 n=13991548) ★★★麻六甲 E263 完成" in "\n".join(lines)
assert "(t=48637 n=13999167) [W26] E264=True #178=True" in "\n".join(lines)
assert "(t=48637 n=13999169) ★麻六甲 E113 完成" in "\n".join(lines)
last = 0
milestones = [(149,10716,13050645),(154,25574,13400677),(148,31627,13407438),(150,38558,13507165),
              (151,40617,13983038),(152,49914,14002064),(153,53261,14189896)]
for item,tick,ops in milestones:
    rx=re.compile(rf"\(t={tick} n={ops}\) ★★★[^#]*證 #{item} .*入手")
    matched=[i for i,line in enumerate(lines) if rx.search(line)]
    assert len(matched)==1 and matched[0]>last, f"control #{item} milestone changed"
    last=matched[0]
expected_finish = "[FINISH] tick=53612 rs=b9ab38fe22b3d513 seven=True E54=True E56=True title=True"
assert [s for s in lines if s.startswith("[FINISH]")] == [expected_finish], "true ending evidence changed"
summaries=[json.loads(s.split(':',1)[1]) for s in lines if s.startswith("RESULT_JSON:")]
assert len(summaries)==1
s=summaries[0]
assert (s["seed"],s["ok"],s["tick"],s["ops"],s["gold"],s["err"]) == (503003,True,53612,14190716,7391598,None)
print("503003 control stdout agrees; artifact pin/normal title/operator and separate 503005 authorization still required")
