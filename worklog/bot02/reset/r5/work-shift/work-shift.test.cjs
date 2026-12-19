"use strict";
function tests(evaluate, data, originals = {}) {
    let count = 0;
    const eq = (a,b,name) => { if (a!==b) throw Error(name + " : expected " + JSON.stringify(b) + ", got " + JSON.stringify(a)); ++count; };
    const test = o => evaluate({runs:data.runs,observation:o});
    const [north, carib, splice] = data.observations;
    eq(test(north).decision,"observed-overlap","North Sea same run");
    eq(test(north).envelopeTicks,576,"North Sea envelope");
    eq(test(north).newSavings,null,"no double-credit");
    eq(test(carib).decision,"insufficient","Caribbean aggregate rejected");
    eq(test(carib).first.split(" with")[0],"itemized normal work receipt","missing first receipt");
    eq(test(splice).code,"cross-run","seed splice rejected");
    const {ctrl,alt} = data.independentComparison;
    eq(ctrl.E127.t-ctrl.entry.t,4740,"503003 relative time");
    eq(alt.E127.t-alt.entry.t,4527,"503005 relative time");
    const line = p => data.rawExcerpts[p.run][p.lines[0]];
    eq(/T68:88\/10/.test(line(ctrl.T70_rebound_mail)),true,"003 actual rebound");
    eq(/T68:100\/0/.test(line(alt.T70_nosend)),true,"005 keeps observed share");
    eq(/T70→T68 \*4/.test(line(ctrl.T70_rebound_mail)),true,"003 actual mail group");
    eq(/sent=0/.test(line(alt.T70_nosend)),true,"005 observed no mail on that call");
    eq(/T83:10%/.test(line(ctrl.T51tail)),true,"003 downstream territory differs");
    eq(/T84:26%/.test(line(alt.T51tail)),true,"005 downstream territory differs");

    // Tiny constructed fixture to exercise candidate logic. Never a native receipt.
    const p = (t,n,town=65)=>({run:carib.run,t,n,town,lines:[1,1]});
    const locks = {facility:"2",offer:"q-fake-ships",crew:"same boat and purser",
        items:"same items and empty holds",stock:"same public inventory",entitlement:"same open state",gold:3000};
    const m = {sent:{...p(100,1),mailId:"unit-letter"},settled:{...p(400,9),mailId:"unit-letter"},bound:"observed-settlement"};
    const j = {start:p(100,1),end:p(400,9),kind:"observed-pure-wait"};
    const w = {start:p(420,10),end:p(660,21),atomic:true,mandatory:true,
        paid:100,payment:{...p(660,21),debit:100},earlier:{...p(100,1),...locks},actual:{...p(420,10),...locks},
        requiresSettlement:false};
    const ok = {run:carib.run,id:"SYNTHETIC",mail:m,idle:j,work:w,
        required:["named-end"],downstream:[{...p(700,22),id:"named-end",ok:true}]};
    eq(test(ok).decision,"candidate-not-run","single exact opportunity");
    eq(test(ok).nominalOverlapTicks,240,"one action only");
    eq(test(ok).notASaving,true,"not a result");
    eq(test({...ok,work:{...w,atomic:false}}).code,"not-single-action","don't combine four letters");
    eq(test({...ok,work:{...w,mandatory:false}}).code,"not-mandatory","optional 4% investment excluded");
    eq(test({...ok,work:{...w,requiresSettlement:true}}).code,"needs-settlement","don't move E127 ahead of F19 settlement");
    eq(test({...ok,work:{...w,payment:{...w.payment,run:"challenger503005"}}}).code,"cross-run","cross-run debit");
    eq(test({...ok,work:{...w,payment:{...w.payment,debit:99}}}).decision,"insufficient","need actual paid confirm");
    eq(test({...ok,work:{...w,earlier:{...w.earlier,crew:"different"}}}).code,"dependency-mismatch","crew mismatch");
    eq(test({...ok,work:{...w,earlier:{...w.earlier,stock:undefined}}}).first,"native snapshots missing stock","unknown stock is not zero");
    eq(test({...ok,work:{...w,earlier:{...w.earlier,facility:"7"}}}).code,"dependency-mismatch","wrong facility");
    eq(test({...ok,work:{...w,earlier:{...w.earlier,items:"missing"}}}).code,"dependency-mismatch","missing item");
    eq(test({...ok,work:{...w,earlier:{...w.earlier,t:101}}}).code,"local-anchor","don't use later screenshot");
    eq(test({...ok,work:{...w,end:p(468,21),payment:{...p(468,21),debit:100}}}).code,"below-threshold","48 ticks not 192");
    eq(test({...ok,work:{...w,end:p(768,21),payment:{...p(768,21),debit:100}},downstream:[{...p(800,22),id:"named-end",ok:true}]}).code,"does-not-fit","whole action must fit");
    eq(test({...ok,mail:{...m,settled:{...m.settled,mailId:"different"}}}).decision,"insufficient","specific mail identity");
    eq(test({...ok,idle:{...j,kind:"aggregate"}}).decision,"insufficient","mixed summary is not idle");
    eq(test({...ok,required:["named-end","E128"]}).decision,"insufficient","must preserve downstream gates");
    for(const [run,raw] of Object.entries(originals)) {
        const lines = raw.split(/\r?\n/);
        for (const [n, excerpt] of Object.entries(data.rawExcerpts[run])) {
            eq(lines[Number(n)-1],excerpt,run + " raw line " + n);
        }
    }
    return count;
}
module.exports = { tests };
if (require.main === module) {
    const { evaluate } = require("./work-shift.cjs");
    const data = require("./work-shift.receipts.json");
    const fs = require("node:fs");
    const [, , a, b] = process.argv;
    if (Boolean(a) !== Boolean(b)) throw Error("give both full decoded logs, or none");
    const originals = a ? {control503003:fs.readFileSync(a,"utf8"),challenger503005:fs.readFileSync(b,"utf8")} : {};
    console.log("PASS " + tests(evaluate,data,originals) + " offline assertions");
}
