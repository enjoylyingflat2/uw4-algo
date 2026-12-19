"use strict";

/*
 * No engine, simulated state, or input dispatch. All clocks are native ticks.
 * A candidate is a hypothesis, never an observed saving or a replay result.
 */
const STRICT_ENV = ["facility", "offer", "crew", "items", "stock", "entitlement"];
const MIN = 192;
function evaluate({ runs, observation: o }) {
    const fail = (code, first) => ({ id: o.id, decision: "reject", code, first });
    const pending = first => ({ id: o.id, decision: "insufficient", first });
    const comparable = Object.hasOwn(runs, o.run) && runs[o.run];
    if (!comparable || !comparable.pin) return pending("single title run with pinned native source");
    const range = p => !!p && Array.isArray(p.lines) && p.lines.length === 2 &&
        p.lines.every(i => Number.isSafeInteger(i) && i >= 1) && p.lines[1] >= p.lines[0];
    const point = p => range(p) && [p.t, p.n, p.town].every(i => Number.isSafeInteger(i) && i >= 0);
    const ordered = (a, b) => a.t <= b.t && a.n <= b.n;
    const w = o.work, m = o.mail, j = o.idle;
    const receipts = [m?.sent, m?.settled, w?.start, w?.end, w?.payment, j?.start, j?.end,
        w?.earlier, w?.actual, ...(o.downstream ?? [])].filter(Boolean);
    if (receipts.some(p => p.run !== o.run))
        return fail("cross-run", "all mail, work, local conditions and outcomes must be from the same title run");
    if (!point(m?.sent) || !point(m?.settled) || !ordered(m.sent, m.settled) || m.sent.t >= m.settled.t)
        return pending("observed normal mail-in-flight and actual settlement or a closed-by-completion bound");
    if (!w || !point(w.start) || !point(w.end) || !ordered(w.start, w.end))
        return pending("itemized normal work receipt with debit/event, pre/post t,n and exact duration");
    if ([m.sent, m.settled, w.start, w.end].some(p => p.town !== m.sent.town))
        return fail("different-town", "do not add sailing or revisit another facility town");
    const elapsed = w.end.t - w.start.t;
    if (ordered(m.sent, w.start) && ordered(w.end, m.settled) && elapsed > 0 &&
        m.bound === "closed-by-completion" && w.trace === "observed-paid-work-bundle" && w.mandatory === true) {
        // The endpoint can prove only a dated envelope; not the exact letter landing.
        return { id: o.id, decision: "observed-overlap", envelopeTicks: elapsed,
            newSavings: null, first: "already overlaps; exact mail resolve time and per-action costs not observed" };
    }
    if (w.atomic !== true) return fail("not-single-action", "one mandatory paid confirmation; no grouped letter or purchase batch");
    if (w.mandatory !== true) return fail("not-mandatory", "work must be required by the downstream contract");
    if (!Number.isSafeInteger(w.paid) || w.paid <= 0 || !point(w.payment) || !ordered(w.start,w.payment) || !ordered(w.payment,w.end) || w.payment.town !== w.start.town || w.paid !== w.payment.debit)
        return pending("original positive debit receipt, same work and native action");
    if (m.bound !== "observed-settlement" || !m.sent.mailId || m.sent.mailId !== m.settled.mailId) return pending("identified, actually settled same-run mail; end summary is not a settle receipt");
    if (!point(j?.start) || !point(j?.end) || j.kind !== "observed-pure-wait" ||
        !ordered(m.sent, j.start) || !ordered(j.start, j.end) || !ordered(j.end, m.settled) ||
        !ordered(j.end,w.start) || j.start.town !== m.sent.town || j.end.town !== m.sent.town)
        return pending("itemized pure idle interval in that mail window, not a mixed control-flow summary");
    if (!point(w.earlier) || !point(w.actual)) return pending("native facility/offer, crew, items, stocks and eligibility on both sides");
    if (w.earlier.t !== j.start.t || w.earlier.n !== j.start.n || w.earlier.town !== j.start.town ||
        w.actual.t !== w.start.t || w.actual.n !== w.start.n || w.actual.town !== w.start.town)
        return fail("local-anchor", "precondition receipts must be at the proposed and original action starts");
    for (const key of STRICT_ENV) {
        const a = w.earlier[key], b = w.actual[key];
        if (typeof a !== "string" || !a || typeof b !== "string" || !b)
            return pending("native snapshots missing " + key);
        if (a !== b) return fail("dependency-mismatch", key + " differs between proposed and original action window");
    }
    if (!Number.isSafeInteger(w.earlier.gold) || w.earlier.gold < w.paid)
        return pending("actual ability to pay at the earlier screen");
    if (w.requiresSettlement !== false) return fail("needs-settlement", "do not move work that is enabled only after the settlement");
    const deps = o.downstream ?? [];
    const required = o.required ?? [];
    if (!required.length || !deps.every(point) || !required.every(id => deps.some(d => d.id === id && d.ok === true)) ||
        !ordered(w.end, deps[0]) || deps.some((d, i) => i && !ordered(deps[i-1],d)))
        return pending("unchanged required downstream events and material hand-off on this run");
    const slack = j.end.t - j.start.t;
    if (elapsed > slack) return fail("does-not-fit", "the entire one action must fit without moving the settlement");
    if (elapsed < MIN) return fail("below-threshold", "measured paid action is fewer than 192 ticks");
    return { id: o.id, decision: "candidate-not-run", nominalOverlapTicks: elapsed,
        expectedMaximumOnly: true, notASaving: true,
        first: "verify the same native offer and downstream events in a separately approved full run" };
}

module.exports = { evaluate };
if (require.main === module) {
    const fs = require("node:fs");
    if (process.argv.length !== 3) { console.error("usage: node work-shift.cjs CASES.json"); process.exitCode = 2; }
    else {
        const data = JSON.parse(fs.readFileSync(process.argv[2], "utf8"));
        console.log(JSON.stringify(data.observations.map(observation => evaluate({ runs: data.runs, observation })),null,2));
    }
}
