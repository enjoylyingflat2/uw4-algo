using S = Uw4.Algo.Calculators.ManualTradeSettlement;

// Fixed recorded inputs only, not Core runtime state. No RNG, time advance or game actions.
// Core dd96b814, exams/m1/raphael_loop{,_market}.json: steps 28–33;
// data/commodities.json: almond=82. Replay outcomes are assertions, never inputs to selection.
const int fullSupply = 17 * (6000 / 50 + 100) / 100;
const int quote = 800, cash = 30000, stock = 37, normalQuota = 7;
var initial = new S.Specialty(3, stock, 0, fullSupply, 20, normalQuota, 0, false);
if (S.NormalBuyQuota(initial) != normalQuota) throw new Exception("Opening quota differs");
Console.WriteLine("Raphael, Lisbon, 1/1: already-open market cart (step 28).");
Console.WriteLine("Almonds | settled cash projection | stock | month bought | evidence");
for (int amount = 0; amount <= 2; amount++)
{
    // Staged slot identities are visible in steps 29 and 30.
    // This is evidence for these two berths, not a bound on total flagship capacity.
    var cargo = Enumerable.Range(0, amount)
        .Select(i => new S.Hold(0, (byte)i, 82, 5, quote)).ToArray();
    int stagedCost = quote * amount;
    var row = initial with { RowRemaining = normalQuota - amount, BoughtCount = amount };
    var result = S.Evaluate(new(cash, stagedCost, 0, true, [], cargo, [row]));
    var evidence = amount switch {
        0 => "recorded open cart, no purchase",
        1 => "step 29: 800 quoted; settlement counterfactual",
        _ => "step 30: 1600 quoted; step 32: actual settlement",
    };
    var expected = amount switch { 0 => (0,30000,37,0), 1 => (800,29200,36,1), _ => (1600,28400,35,2) };
    var slot = result.Specialties.Single();
    if ((stagedCost,result.Treasury,(int)slot.Stock,(int)slot.MonthlyBought) != expected ||
        result.Status != (amount == 0 ? S.Status.Empty : S.Status.Settled) ||
        !result.Cargo.SequenceEqual(cargo))
        throw new Exception($"Unexpected fixed-quote settlement for {amount} almonds");
    Console.WriteLine($"{amount,7} | {result.Treasury,23} | {slot.Stock,5} | {slot.MonthlyBought,12} | {evidence}");
}
Console.WriteLine("Step 33 records 1/2 after the two-almond cart. No time or resale claim for other choices.");
Console.WriteLine("No winner: more remaining cash vs more cargo. Refit, plot, supply and voyage costs are unscored; no common arrival goal has been verified.");
