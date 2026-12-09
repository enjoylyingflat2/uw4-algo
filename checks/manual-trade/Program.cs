using Uw4.Algo.Calculators;
using static Uw4.Algo.Calculators.ManualTradeSettlement;

int count = 0;
void Verify(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    count++;
    Console.WriteLine($"PASS {name}");
}
var empty = Array.Empty<Hold>();
var sold = new Hold[] { new(0, 0, 99, 1, 825) };
var london = new Specialty[] { new(0, 42, 0, 42, 0, 0, 1, false) };
var input = new Input(3725105, 825, 0, true, empty, sold, london);
var result = Evaluate(input);
Verify(result.Status == Status.Settled && result.Treasury == 3724280 && result.Cargo.SequenceEqual(sold) && result.Specialties[0].Stock == 41 && result.Specialties[0].MonthlyBought == 1 && result.AdvanceDaysRequested == 1 && result.RequiresCoreRequote, "existing flow_trade_0014 fixed quote snapshot");
Verify(london[0].Stock == 42 && london[0].MonthlyBought == 0, "input snapshot unchanged");
var net = input with { Treasury = 969, QuotedBuyTotal = 1100, QuotedSellTotal = 130 };
var reject = Evaluate(net);
Verify(reject.Status == Status.InsufficientFunds && reject.Treasury == 969 && reject.AdvanceDaysRequested == 0 && reject.Specialties.SequenceEqual(london) && reject.Cargo.Count == 0, "one short: unchanged");
var equal = Evaluate(net with { Treasury = 970 });
Verify(equal.Status == Status.Settled && equal.Treasury == 0 && equal.AdvanceDaysRequested == 1, "exact funds: settles");
Verify(Evaluate(input with { Confirmed = false }).Status == Status.Declined, "decline");
Verify(Evaluate(input with { QuotedBuyTotal = 0 }).Status == Status.Empty, "empty");
Verify(Evaluate(input with { Unsupported = UnsupportedMode.Bargaining }).Status == Status.Unsupported, "no guessing bargains");
Verify(NormalBuyQuota(new(0, 44, 6, 50, 20, null, 0, false)) == 4, "normal quota consumption");
Console.WriteLine($"Summary: {count} passed.");
