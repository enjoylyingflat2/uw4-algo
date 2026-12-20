"use strict";

const TARGET = 47999; // strictly below 1000 days
const PROOFS = ["#148","#149","#150","#151","#152","#153","#154"];
const isTick = x => Number.isSafeInteger(x) && x >= 0;
const stamp = x => x && isTick(x.t) && isTick(x.n);
const sameStamp = (a,b) => stamp(a) && stamp(b) && a.t === b.t && a.n === b.n && a.anchor === b.anchor;
const note = x => typeof x === "string" && x.startsWith("https://github.com/");
const allProofs = a => Array.isArray(a) && a.length === 7 && PROOFS.every(p => a.includes(p));
const cleared = f => f && (f.capital === 98 || f.overlord === 3);
const finish = f => f && allProofs(f.proofs) && f.E54 === true && f.E56 === true &&
  f.firstTitle === true && typeof f.endSignature === "string" && f.endSignature.length > 0;

// Jobs use native gates, not a fixed order among unrelated proofs.
function hasGate(name, f) {
  if (!f) return false;
  if (name === "E127") return f.E127 === true && cleared(f.F19);
  if (name === "F4_exit") return cleared(f.F4);
  if (name === "T71_ready") return f.T71street === true && f.LimeLoaned === true &&
    f.proofs?.includes("#149") && f.matchTravelState === true && f.matchF19State === true;
  if (name === "T61_ready") return f.T61street === true && f.E298 === true &&
    f.E127 === true && cleared(f.F19) && f.item172 === true && f.P21 === true &&
    isTick(f.NW) && f.NW >= 2000 && f.matchTravelState === true;
  if (name === "T29_cargo") return f.T29street === true &&
    ["#148","#149","#154"].every(p => f.proofs?.includes(p)) &&
    f.cargo?.["90"] === 5 && f.cargo?.["91"] === 2 && f.cargo?.["93"] === 5;
  if (name === "Title_end") return finish(f);
  if (PROOFS.includes(name)) return f.proofs?.includes(name) === true;
  return f[name] === true;
}

function score(plan, pins) {
  const {id, order, source} = plan;
  if (!id || !Array.isArray(order) || order[0] !== "Title_start" ||
      order.at(-1) !== "Title_end" || new Set(order).size !== order.length ||
      !PROOFS.every(p => order.includes(p)) || !note(source))
    throw new Error("Plan needs a named order containing each proof and both Title endpoints");
  const result = (status, details) => ({id, status, ...details});
  const E = i => i >= 0 && i < order.length - 1 ? order[i] + " -> " + order[i+1] : null;
  if (plan.closure) return result("closed-variant", plan.closure);
  if (plan.entryMismatch) return result("non-comparable-entry", plan.entryMismatch);
  if (plan.core !== pins.core || plan.data !== pins.data || plan.hero !== pins.hero ||
      plan.nativeTitle !== true || !plan.runId)
    return result("unverified-run", {firstMissing:E(0)});
  const receipts = new Map(), floors = new Map(), floorCharges = new Set();
  for (const r of plan.receipts ?? []) {
    const i = order.indexOf(r.from?.anchor);
    if (r.runId !== plan.runId) return result("different-run", {firstMissing:r.to?.anchor ?? null});
    if (i < 0 || order[i+1] !== r.to?.anchor || !stamp(r.from) || !stamp(r.to) ||
        (i === 0 && r.from.t !== 0) || r.to.t < r.from.t || r.to.n <= r.from.n ||
        !note(r.source) || receipts.has(i) || r.native !== true)
      return result("invalid-receipt", {firstMissing:r.to?.anchor ?? null});
    if (!hasGate(r.to.anchor, r.facts)) return result("missing-native-gate", {firstMissing:E(i)});
    receipts.set(i,r);
  }
  for (const f of plan.serialFloors ?? []) {
    const i = order.indexOf(f.from);
    // Fixed mandatory lower bounds only; calendar windows and other runs are never charges.
    if (i < 0 || i >= order.length-1 || order[i+1] !== f.to || f.kind !== "native-serial-fixed" ||
        f.mandatoryByRule !== true || f.nonoverlapByRule !== true || f.slot !== E(i) ||
        !isTick(f.ticks) || !note(f.source) || receipts.has(i) || floors.has(i) ||
        typeof f.charge !== "string" || !f.charge || floorCharges.has(f.charge))
      return result("unsupported-floor", {firstMissing:E(i)});
    floorCharges.add(f.charge);
    floors.set(i,f);
  }
  let i = 0, end = null;
  for (; receipts.has(i); i++) {
    const r = receipts.get(i);
    if (end && !sameStamp(end,r.from)) return result("noncontiguous-receipts", {firstMissing:E(i)});
    end = r.to;
  }
  const spent = end?.t ?? 0;
  if (i === order.length - 1)
    return result(spent <= TARGET ? "observed-under-budget" : "observed-over-budget",
      {observedTicks:spent, deficit:Math.max(0,spent - TARGET)});
  if ([...receipts.keys()].some(k => k > i) || [...floors.keys()].some(k => k <= i))
    return result("unjoined-tail", {firstMissing:E(i), lastAnchor:end?.anchor ?? null});
  // Qualify one and only one unpriced required edge. Floor-charged tail gates still need actual execution.
  const unpriced = order.slice(i,-1).map((_,n) => i+n).filter(k => !floors.has(k));
  const knownFloor = [...floors.values()].reduce((a,b)=>a+b.ticks,0);
  const ceiling = TARGET - spent - knownFloor;
  if (unpriced.length !== 1 || ceiling < 0 || !end)
    return result("no-evaluated-candidate", {firstMissing:E(i), unpricedEdges:unpriced.length,
      lastAnchor:end?.anchor ?? null, ...(ceiling < 0 ? {conditionalDeficit:-ceiling} : {})});
  return result("one-edge-conditional", {order, firstMissing:E(i), maxUnmeasuredTicks:ceiling,
    lastAnchor:end.anchor, preservedNativePrefixTicks:spent, remainingNativeSerialFloorTicks:knownFloor,
    caveat:"Budget only; meet the named native gate in the same run and verify all finish gates. Not a time prediction."});
}

function evaluate(input) {
  if (input.threshold !== TARGET || !input.pins || !input.adopted || !isTick(input.adopted.t) ||
      !finish(input.adopted.facts) || !note(input.adopted.source))
    throw new Error("Requires strict 47999 and a pinned native baseline through first Title");
  const decisions = input.plans.map(p=>score(p,input.pins));
  const eligible = decisions.filter(x=>x.status === "one-edge-conditional" || x.status === "observed-under-budget");
  const controls = (input.singleChangeControls ?? []).map(({id,elapsed,source}) => {
    if (!isTick(elapsed) || elapsed > input.adopted.t || !note(source)) throw new Error("Bad comparison control");
    const hypotheticallyUnchanged = input.adopted.t - elapsed;
    return {id, observedWindowTicks:elapsed, otherWorkIfUnchanged:hypotheticallyUnchanged,
      residualIfZeroAndRestUnchanged:Math.max(0,hypotheticallyUnchanged-TARGET),
      caveat:"Reference arithmetic only, not an admissible scheduler floor."};
  });
  return {threshold:TARGET, adoptedTicks:input.adopted.t, currentGap:Math.max(0,input.adopted.t-TARGET),
    status:eligible.length ? "eligible-for-evaluation" : "no-evaluated-candidate", decisions, controls};
}

function main(args, readFileSync = require("node:fs").readFileSync, out = console.log) {
  if (args.length !== 1) throw new Error("Usage: node proof-order.cjs RECEIPTS.json|-");
  const input = JSON.parse(readFileSync(args[0] === "-" ? 0 : args[0],"utf8"));
  out(JSON.stringify(evaluate(input),null,2));
}
module.exports = {evaluate,score,hasGate,main};
if (require.main === module) main(process.argv.slice(2));
