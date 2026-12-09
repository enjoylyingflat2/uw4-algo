// Static optimistic bound; no world actions, NPC simulation, or game RNG.
import {readFileSync} from 'node:fs';

function projection(world, region, budgets, target, selectedPorts) {
  const floor = Math.floor;
  const player = world.player_force_id;
  const ports = world.towns.flatMap((t,i) => {
    if (selectedPorts && !selectedPorts.has(i)) return [];
    if (!(t.town_flags & 1) || world.sea_area_prices[world.town_statics[i].sea_area_id]?.region_index !== region) return [];
    if (t.force_shares.some(s => s.force_id === player && s.share_percent > 0)) throw new Error('Expected zero initial holdings');
    const gov = !!(t.facility_bitmask & 192);
    if (!gov || !t.force_shares.some(s => s.force_id === 26)) return [];
    const vacant = Math.max(0, 100 - t.force_shares.reduce((n,s) => n + s.share_percent,0));
    const e=t.economy_dev, m=t.military_dev;
    return [{vacant, factor:e+m+1000, contract:Math.max(1,floor((e+m)/4)),
      invest:Math.max(1, floor(Math.min(m, t.facility_bitmask & 2 ? e : Infinity)/2))}];
  });
  const cap=ports.reduce((n,p)=>n+floor(p.factor*p.vacant/2000),0);
  let cost=Array(cap+1).fill(Infinity);
  cost[0]=0;
  for(const p of ports) {
    const options=Array.from({length:p.vacant+1},(_,n)=>{
      const first=Math.min(n,p.contract<=p.invest?20:1);
      return [floor(p.factor*n/2000),first*p.contract+(n-first)*p.invest];
    });
    const next=Array(cap+1).fill(Infinity);
    for(let i=0;i<cost.length;i++) if(Number.isFinite(cost[i]))
      for(const [gain,price] of options) next[i+gain]=Math.min(next[i+gain],cost[i]+price);
    cost=next;
  }
  const reaching = cost.slice(target).filter(Number.isFinite);
  return {ports:ports.length,cap,costAtCap:cost[cap],[`minCostTo${target}`]:reaching.length?Math.min(...reaching):null,
    budgets:budgets.map(b=>[b,cost.findLastIndex(n=>n<=b)])};
}

const [path, regionArg, ...args] = process.argv.slice(2);
if (!path) throw new Error('Usage: node checks/wooding-sea-peace-cap.mjs <newgame_0 or newgame_5.json> <region> [budget...] [--target=700] [--ports=0,1,2,3,4]');
const fixed = JSON.parse(readFileSync(path,'utf8'));
if (![0,5].includes(fixed.protagonist_id)) throw new Error('Require fixed Raphael or Woodin opening');
const region = Number(regionArg ?? 4);
if (![0,4].includes(region)) throw new Error('Supported regions: 0 (North Sea), 4 (Southeast Asia)');
const target = Number(args.find(a=>a.startsWith('--target='))?.slice(9) ?? 2000);
if (!Number.isSafeInteger(target) || target < 1) throw new Error('Require a positive integer target');
const portArg = args.find(a=>a.startsWith('--ports='))?.slice(8);
const portList = portArg ? portArg.split(',').map(Number) : null;
if (portList?.some(n=>!Number.isSafeInteger(n)||n<0||n>=fixed.towns.length)) throw new Error('Invalid port id');
const supplied = args.filter(a=>!a.startsWith('--target=')&&!a.startsWith('--ports=')).map(Number);
if (supplied.some(n=>!Number.isSafeInteger(n)||n<0)) throw new Error('Budgets must be nonnegative integers');
console.log(JSON.stringify(projection(fixed,region,supplied.length?supplied:[70000,120000,170000],target,portList&&new Set(portList)),null,2));
