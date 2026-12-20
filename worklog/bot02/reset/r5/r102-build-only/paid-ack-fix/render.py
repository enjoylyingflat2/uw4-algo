#!/usr/bin/env python3
"""Render the R102 build-only copy from the exact recovered adopted E113 source."""
import hashlib, json, pathlib, sys

RAW = """
CampaignAfricaIndia.cs 2f7f9d24bc27b582c3c01b290d200a3f9604b2ef9aefb15204862f7446943ae0
CampaignCaribbean.cs 09b6111b9300eeb13aa0c8aee2226dc03daf5a49d526278c3da7efe81c58ac20
CampaignCaribbeanPart2.cs fd24439681f05d0454ee32a49e34d3e0b2fb825603b91613700649cb40ff063f
CampaignMed.cs e6728feb28a614ab68718dc1e12e1f9c8b47096736e52ff044e4e20f121223b2
CampaignNorthLime.cs 039af00598c21f08470bd18038bde076917ea3eb88ccc2f9abc2374f92ac3652
CampaignNorthProof.cs df4a5ce174bf12e6462e620c039c7ccbd1ab8fbce2300da7fd95591d3b931e40
CampaignRound2.cs f0ca93b3d0b7672e29fa35cc6710b0f0b17ba1f870e85f2d85e0c8d32610118f
CampaignSeaEastEnd.cs 22f2bea5764cbd00278374b102a38596fa4388880ef3ee68cdc53e98ceef7e17
MainCampaign.cs d58525691b808ab0aa57464c1195dd42b9def2806294c49bffd9b8b70e1b4ebd
Program.cs 30cc6f1aa4f3c333d1763ad8a6c795c87cb5cfbe4e96f8c499c11385812f0221
R2Options.cs b247a75e62cbfa4a0b663d5e4e17a5eef55ceac2568b44aa1b09757937a4963b
R6Open.cs 6624f18d343970126df9927d0091b5e34e61fe5672f6683881fafa76cfcda8b7
SailingEngine.cs 47d4979c2a5ac2bd963279f585cd89678327d9fe37e89a546f112826b5d4d2a2
TapeSession.cs 2775c81f14d3c4dff8e60a5ad3acfd1c8fe06faad31a4f5063ffd7891b08b047
Sprint.csproj a8c93139ff7d4ae3cffd74fdac587dbb73e109567868f7cdb1e50ae78bace66e
"""
expected = dict(line.split() for line in RAW.strip().splitlines())
base, dest = map(lambda s:pathlib.Path(s).resolve(), sys.argv[1:])
assert not dest.exists(), "render must have a new destination"
files = {n:(base/n).read_bytes() for n in expected}
sha = lambda data: hashlib.sha256(data).hexdigest()
assert {n:sha(b) for n,b in files.items()} == expected, "adopted E113 source mismatch"
assert set(x.name for x in base.glob("*.cs")) == set(n for n in expected if n.endswith(".cs")), "unexpected base C# source"

def add(name, pattern, text, after=False):
    b = files[name]
    p = pattern.encode()
    q = text.encode()
    assert b.count(p) == 1, f"{name}: exact anchor must occur once"
    files[name] = b.replace(p, p+q if after else q+p, 1)

C="CampaignSeaEastEnd.cs"
add(C, "            bool TrySailAndClearPort(int pId)\n            {\n",
       "                if (R102T52.Enabled) R102T52.RouteGuard(ts, pId);\n", True)
add(C, '                LogM($"清港 T{pId}({ts.World.TownStatics[pId].Name}) 完 | F16=[{string.Join(\',\', AllF16Ports().Select(p => $"T{p}:{Pct(ts.World, p, 16)}%"))}]");\n',
       "                if (R102T52.Enabled && pId == 52) R102T52.AfterT52Clear(ts);\n", True)
add(C, "                    if (!TrySailAndClearPort(nextTarget))\n                    {\n",
       "                        if (R102T52.Enabled) R102T52.DenyRouteFallback(ts);\n", True)
add(C, '        ts.Phase = "東南亞第六證#152與東亞第七證#153";\n',
       "        if (R102T52.Enabled) R102T52.BeforeNativeE112(ts, CampaignAfricaIndia.IsAreaFirst(ts, 4));\n")
add(C, "        if (!ts.Session.EventRecordState(112).Completed)\n        {\n",
       "        if (R102T52.Enabled && R102T52.EndBeforeE263(ts)) return false;\n")
add("TapeSession.cs", "        op=VisibleSteering.Map(this,op);\n",
       "        if (R102T52.Enabled) R102T52.BeforeInput(this, op);\n")
add("TapeSession.cs", "        var r = Driver.Execute(op);\n",
       "        if (R102T52.Enabled) R102T52.Observe(this);\n", True)
add("Program.cs", "        string commit = GitHead(gameRoot);\n",
       "        if (R102T52.Enabled && commit != R102T52.Core) throw new InvalidOperationException(\"R102 requires the pinned f65 Core\");\n", True)
for candidate in ["R102T52.cs","R102PaidAck.cs"]:
    files[candidate] = pathlib.Path(__file__).with_name(candidate).read_bytes()
dest.mkdir()
for n,b in files.items():
    (dest/n).write_bytes(b)
print(json.dumps({n:sha(b) for n,b in sorted(files.items())},indent=2))
