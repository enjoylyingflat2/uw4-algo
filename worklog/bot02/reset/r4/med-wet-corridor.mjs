#!/usr/bin/env node
// Pure offline decision aid: f65 Huamei (Bot02), E106/E92/E93 corridor only.
import { readFileSync } from 'node:fs';
import { createHash } from 'node:crypto';

const W=2500,H=1250,TILE=16, BOX=[1145,1510,275,470];
const D=[[0,-1],[1,-1],[1,0],[1,1],[0,1],[-1,1],[-1,0],[-1,-1]];
const sha=(what,buf)=>createHash(what).update(buf).digest('hex');
function gitBlob(buf) {
  return createHash('sha1').update('blob '+buf.length+'\0').update(buf).digest('hex');
}
function eq(buf,h,kind) {
  const have=kind==='blob'?gitBlob(buf):sha('sha256',buf);
  if(have!==h)throw Error('unexpected '+kind+' '+have);
  return have;
}
function check(ok,msg){if(!ok)throw Error(msg);}
const day=l=>{const m=l.match(/\bD\s*(\d+)\+(\d+)/);check(m,'no day: '+l);return 48*Number(m[1])+Number(m[2]);};
const pos=l=>{const m=l.match(/pos=\((\d+),(\d+)\)/);return m?[+m[1],+m[2]]:null;};
function logWindow(log) {
  const a=log.split(/\r?\n/), after=(i,r)=>a.findIndex((l,j)=>j>i&&r.test(l));
  const core=/commit=f65a9713691fa784f2ab7332ec59044dd190a08a data_fp=8f495a4803c97ec0fa1136b9/;
  check(core.test(log)&&/seed=503003/.test(log)&&/\[FINISH\].*seven=True E54=True E56=True title=True/.test(log),'not an accepted completed research source');
  const start=after(-1,/伊斯坦堡 E269=True P18=True/), cease=after(start,/抵休達 E92=True/), ret=after(cease,/返抵伊斯坦堡 E93=True/);
  const proof=after(ret,/第一證 #149 入手/), lime=after(-1,/\[R3WEST\] #21=True|取得萊姆 #21！/);
  check(start>=0&&cease>start&&ret>cease&&proof>ret,'missing or unsorted E269/E92/E93/#149');
  const scan=(i,j)=>{
    let battles=[],anchors=[],open=null;
    for(const l of a.slice(i+1,j)){
      const p=pos(l);
      if(l.includes('[海戰撤退]')){check(!open&&p,'battle start mismatch');open={start:day(l),pos:p};anchors.push({kind:'pre-battle',point:p,tick:open.start});}
      else if(l.includes('[海戰撤退完成]')){check(open,'battle end mismatch');battles.push({...open,end:day(l)});open=null;}
      else if(p&&l.includes('[航行 '))anchors.push({kind:'sparse underway sample',point:p,tick:day(l)});
    }
    check(!open,'battle without measured end');
    const from=day(a[i]),to=day(a[j]);const combat=battles.reduce((n,b)=>n+b.end-b.start,0);
    return {from,to,windowTicks:to-from,battleTicks:combat,otherTicks:to-from-combat,anchors,battles,sourceLines:[i+1,j+1]};
  };
  return {out:scan(start,cease),back:scan(cease,ret),proofTick:day(a[proof]),limeTick:lime>=0?day(a[lime]):null,limeBeforeProof:lime>=0&&lime<proof,limeToProofTicks:lime>=0&&lime<proof?day(a[proof])-day(a[lime]):null,proofLine:proof+1};
}

function heap(){
 const q=[];
 return {get size(){return q.length;},push(x){let i=q.length;q.push(x);while(i){let p=(i-1)>>1;if(q[p][0]<=x[0])break;q[i]=q[p];i=p;}q[i]=x;},pop(){
    const first=q[0],x=q.pop();if(q.length){let i=0;while(2*i+1<q.length){let a=2*i+1,b=a+1,j=b<q.length&&q[b][0]<q[a][0]?b:a;if(x[0]<=q[j][0])break;q[i]=q[j];i=j;}q[i]=x;}return first;
 }};
}
function makeGrid(raw){
 check(raw.length===W*H,'wrong tile count');
 const [l,r,t,b]=BOX,w=r-l+1,h=b-t+1;
 const valid=(x,y)=>x>=l&&x<=r&&y>=t&&y<=b;
 const wet=(x,y)=>x>=0&&x<W&&y>=0&&y<H&&raw[y*W+x]!==2;
 const coast=(x,y)=>D.some(([dx,dy])=>Math.abs(dx)+Math.abs(dy)===1&&!wet(x+dx,y+dy));
 const turn=(a,b)=>a===8?0:Math.min(Math.abs(a-b),8-Math.abs(a-b));
 const id=(x,y)=>((y-t)*w+x-l)*9;
 const tile=i=>{let a=(i/9)|0;return [a%w+l,((a/w)|0)+t];};
 const cell=p=>{const xy=p.map(v=>Math.floor(v/TILE));check(valid(...xy)&&wet(...xy),'land/outside anchor '+p);return xy;};
 const pixel=p=>p.map(v=>v*TILE+TILE/2);
 function route(a,b,weighted=false){
   const [sx,sy]=cell(a),[ex,ey]=cell(b),src=id(sx,sy)+8,dst=id(ex,ey);
   const q=heap(), g=new Float64Array(w*h*9).fill(Infinity),p=new Int32Array(w*h*9).fill(-1);
   const heu=(x,y)=>{const dx=Math.abs(x-ex),dy=Math.abs(y-ey);return TILE*(Math.max(dx,dy)+(Math.SQRT2-1)*Math.min(dx,dy));};
   g[src]=0;q.push([heu(sx,sy),src,0]);
   while(q.size){
     const [,i,c]=q.pop();if(c!==g[i])continue;
     if(i>=dst&&i<dst+9){let z=i,A=[];while(z>=0){A.push(tile(z));z=p[z];}return A.reverse();}
     const [x,y]=tile(i);
     for(let d=0;d<8;d++){let [dx,dy]=D[d],xx=x+dx,yy=y+dy;
       if(!valid(xx,yy)||!wet(xx,yy)||(dx&&dy&&(!wet(x+dx,y)||!wet(x,y+dy))))continue;
       const base=TILE*Math.hypot(dx,dy),extra=weighted?(coast(xx,yy)?base*0.75:0)+48*turn(i%9,d):0;
       const j=id(xx,yy)+d,n=c+base+extra;
       if(n<g[j]){g[j]=n;p[j]=i;q.push([n+heu(xx,yy),j,n]);}
     }
   }
   throw Error('no wet path '+a+'→'+b);
 }
 function via(anchors,weighted){
   let r=[];for(let j=1;j<anchors.length;j++){const next=route(anchors[j-1],anchors[j],weighted);r.push(...(j===1?next:next.slice(1)));}return r;
 }
 function describe(path){
    let len=0,shore=0,turns=0,rot=0,heading=8,points=[pixel(path[0])];
    for(let i=1;i<path.length;i++){
      const [x,y]=path[i-1],[xx,yy]=path[i],dx=xx-x,dy=yy-y,d=D.findIndex(v=>v[0]===dx&&v[1]===dy);
      check(d>=0&&wet(xx,yy)&&(!(dx&&dy)||(wet(x+dx,y)&&wet(x,y+dy))),'unsafe grid edge');
      const l=TILE*Math.hypot(dx,dy);len+=l;if(coast(xx,yy))shore+=l;
      if(heading!==8&&heading!==d){turns++;rot+=turn(heading,d);points.push(pixel(path[i-1]));}
      heading=d;
    }
    points.push(pixel(path.at(-1)));
    return {distancePx:+len.toFixed(2),coastPx:+shore.toFixed(2),turns,turnUnits45:rot,edgeCount:path.length-1,boxClipped:path.some(([x,y])=>x===l||x===r||y===t||y===b),waypoints:points};
 }
 return {route,via,describe,cell};
}
function analyze(wet,towns,adopted,control){
 const A=logWindow(adopted),B=logWindow(control),G=makeGrid(wet);
 const endpoints=[22,12].map(id=>{const q=towns.find(x=>x.id===id);check(q,'missing town');const p=[q.sea_entry_x,q.sea_entry_y];G.cell(p);return {id,point:p};});
 const [x,y]=endpoints.map(q=>q.point);
 const bouts=[x,...A.out.anchors.map(a=>a.point),y],backs=[y,...A.back.anchors.map(a=>a.point),x];
 const row=(name,out,back)=>{const a=G.describe(out),b=G.describe(back);return {name,out:a,back:b,sumPx:+(a.distancePx+b.distancePx).toFixed(2),sumCoastPx:+(a.coastPx+b.coastPx).toFixed(2),sumTurns:a.turns+b.turns,sumTurnUnits45:a.turnUnits45+b.turnUnits45};};
 const a=row('sparse anchor envelope (not travelled trace)',G.via(bouts,false),G.via(backs,false)),
       b=row('shortest wet 8-grid',G.route(x,y),G.route(y,x)),
       c=row('length + 0.75*coast + 48*turnUnits45',G.route(x,y,true),G.route(y,x,true));
 const metric=q=>[q.sumPx,q.sumCoastPx,q.sumTurnUnits45];
 const v=metric(b),z=metric(c); const dominated=v.every((x,i)=>x<=z[i]);
 return {pinnedDocks:endpoints,boundsTiles:BOX,
   adopted:A,independent:B,
   geometry:[a,b,{...c,discardedIfDominatedOrEqual:dominated}],
   followupAllowed:false,
   basis:'Static water-cell paths are not timed, and observed worlds have different dates and enemy contacts. No controlled, >=192-tick navigation win.'};
}
function cli(args) {
 check(args.length===4,'usage: node med-wet-corridor.mjs world_cellclass.bin town_statics.json adopted-stdout.log w19-stdout.log');
 const [w,t,a,b]=args.map(p=>readFileSync(p));
 const hashes={
    wetGitBlob:eq(w,'722015166e5651e71ae031f1a3e8a8d9cd722df6','blob'),
    staticTownsGitBlob:eq(t,'828f7877c94ff6411003147b4ada5477608998a4','blob'),
    adoptedStdoutSHA256:eq(a,'efb7247786e92f9bdd1c1150d0e7916f33f57329f45f8aadd8922e596c35758d','sha256'),
    controlStdoutGitBlob:eq(b,'5ab2f267e5cbf01e8ae06bab4c586e59d4494f8d','blob'),
 };
 console.log(JSON.stringify({hashes,...analyze(w,JSON.parse(t.toString('utf8')),a.toString('utf8'),b.toString('utf8'))},null,2));
}
cli(process.argv.slice(2));
