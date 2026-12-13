"""Compare Python replica (01_uw4sail.py) with Core CalcShipRawSpeed outputs dumped by 01_verify/Program.cs."""
import importlib.util, sys
spec = importlib.util.spec_from_file_location("s", "/home/claude/ws/uw4-algo/duet/research/scripts/01_uw4sail.py")
S = importlib.util.module_from_spec(spec); spec.loader.exec_module(S)
bad = n = 0
for line in open(sys.argv[1] if len(sys.argv) > 1 else "/home/claude/ws/uw4-algo/duet/research/scripts/01_verify/cases.tsv"):
    t, sc, eq, row, crew, h, sa, wa, ws, cd, cs, fat, v = line.split("\t")
    sc = [int(x) for x in sc.split(",")]
    rooms = [0] * 31
    if row == "1": rooms[5] = 11
    p = S.raw_speed(int(t), sc, int(eq), int(h), int(sa), int(wa), int(ws), int(cd), int(cs),
                    fatigue=int(fat), rooms=rooms, crew=int(crew))
    n += 1
    if p != int(v):
        bad += 1
        if bad < 10: print("MISMATCH", line.strip(), "py", p)
print(f"{n} cases, {bad} mismatches")
