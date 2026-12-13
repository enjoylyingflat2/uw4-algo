// Read-only: compare Core SailingRules.CalcShipRawSpeed with the Python replica on random inputs.
using System.Reflection;
using Uw4.Bot.Harness;
using Uw4.Bot.Video;
using Uw4.Core.Sailing;
using Uw4.Data;

var data = BotSession.GameData.Load("/home/claude/ws/uw4-game");
var s = HeadlessVideo.StartAtTitle(data, 20261124);
var bs = BotSession.Attach(s, data, "verify01");
var rb = bs.Queries.For(s.World);
var sail = rb.Sailing;
MethodInfo calc = typeof(SailingRules).GetMethod("CalcShipRawSpeed", BindingFlags.Instance | BindingFlags.NonPublic)!;
var rng = new Random(1);
int[] types = { 0, 1, 3, 4, 5, 7, 14, 15, 19, 22, 25, 26, 28, 29, 33 };
using var w = new StreamWriter(args.Length > 0 ? args[0] : "cases.tsv");
for (int n = 0; n < 4000; n++)
{
    int t = types[rng.Next(types.Length)];
    var sc = new byte[3];
    byte[] baseSail = t switch { 0 => new byte[]{0,3,0}, 1 => new byte[]{1,1,0}, 3 => new byte[]{7,5,0}, 28 => new byte[]{3,1,0}, 22 => new byte[]{1,1,0}, 33 => new byte[]{0,3,0}, _ => new byte[]{1,1,1} };
    for (int p = 0; p < 3; p++) sc[p] = (byte)((baseSail[p] & 1) == 0 ? 0 : (1 | (rng.Next(8) << 1)));
    int eq = rng.Next(4);
    var rooms = new byte[31];
    if (rng.Next(4) == 0) rooms[5] = 11;
    var sh = new Ship { ShipTypeId = (byte)t, SailConfig = sc, EquipmentFlags = (ushort)eq, RoomTypes = rooms, SpecialFlags = 13 };
    int crew = rng.Next(0, 80);
    sh.SailorCount = (ushort)crew;
    int heading = rng.Next(256), sa = rng.Next(256), wa = rng.Next(256), ws = rng.Next(6, 23), cd = rng.Next(16) << 4, cs = rng.Next(8);
    int fat = rng.Next(2) == 0 ? 10 : 100;
    var sea = new SeaConditions(wa, ws, cd, cs);
    int v = (int)calc.Invoke(sail, new object?[] { sh, heading, sa, false, fat, sea, new List<Ship> { sh }, null, false })!;
    w.WriteLine($"{t}\t{sc[0]},{sc[1]},{sc[2]}\t{eq}\t{(rooms[5]==11?1:0)}\t{crew}\t{heading}\t{sa}\t{wa}\t{ws}\t{cd}\t{cs}\t{fat}\t{v}");
}
Console.WriteLine("ok");
