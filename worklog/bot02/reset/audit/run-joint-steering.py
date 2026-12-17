#!/usr/bin/env python3
"""Run a title-derived joint steering probe in a new directory.

Pass the generated .cs sources from r5/cargo.py (source ref 0fec29561d0782476c8ffb6daf28e183fce45989, variant joint; documented in that file).
The source tree and pinned Core are never modified. This script does not record a tape.
"""
import argparse
import os
import shutil
import subprocess
from pathlib import Path

a = argparse.ArgumentParser()
a.add_argument("mode", choices=("probe", "visible"))
a.add_argument("src", type=Path, help="generated joint source folder containing Sprint.csproj")
a.add_argument("game", type=Path)
a.add_argument("out", type=Path, help="new directory for this run")
opts = a.parse_args()
src, game, out = (p.resolve() for p in (opts.src, opts.game, opts.out))
pin = "f65a9713691fa784f2ab7332ec59044dd190a08a"
def git(*args):
    return subprocess.check_output(["git", "-C", str(game), *args], text=True).strip()
if git("rev-parse", "HEAD") != pin or git("status", "--porcelain", "--untracked-files=no"):
    raise SystemExit("Need the clean f65a9713 Core checkout")
out.mkdir(parents=True)
for f in sorted(src.glob("*.cs")) + [src / "Sprint.csproj"]:
    shutil.copy2(f, out / f.name)

here = Path(__file__).resolve().parent
if opts.mode == "visible":
    code = "VisibleSteering.cs"
    pre = "        op = VisibleSteering.Map(this, op);\n"
    post = "        VisibleSteering.Report();\n"
else:
    code = "SteeringAudit.cs"
    pre = "        SteeringAudit.Observe(this, op);\n"
    post = "        SteeringAudit.Report();\n"
shutil.copy2(here / code, out / code)
for name, needle, insert in (
    ("TapeSession.cs", "        var r = Driver.Execute(op);", pre),
    ("CampaignRound2.cs", '        Console.WriteLine("RESULT_JSON:"', post),
):
    p = out / name
    s = p.read_text(encoding="utf-8")
    if s.count(needle) != 1:
        raise ValueError(f"{name}: expected unmodified joint source")
    p.write_text(s.replace(needle, insert + needle), encoding="utf-8")

env = dict(os.environ, R5X="joint", BOT02_MODE="x2", R5G="mix", R6CASH="56000000", BASRA_REST="0", DOTNET_CLI_HOME=str(out), DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1")
# The otherwise-identical two runs at 0x4A000000 both exhausted this artificial 1.15 GiB cap near 14M operations.
env.pop("DOTNET_GCHeapHardLimit", None)
for name, command in (
    ("build", ["dotnet", "build", "Sprint.csproj", "-c", "Release",
        "-p:GameRoot=" + str(game), "-p:NuGetAudit=false", "-p:UseSharedCompilation=false", "--disable-build-servers"]),
    ("run", ["dotnet", "bin/Release/net10.0/Sprint.dll", "r2", str(game), str(out), "--notape"]),
):
    with (out / (name + ".log")).open("wb") as log:
        subprocess.run(command, cwd=out, env=env, stdout=log, stderr=subprocess.STDOUT, check=True)
