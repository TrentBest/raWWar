/* Walkable shuttle cabin. Semantic inputs remain device-agnostic at the UserIO seam. */
(()=>{"use strict";
 const root=document.getElementById("shipInterior"),world=document.getElementById("shipWorld"),scene=document.getElementById("shipScene");
 if(!root||!world||!scene||!window.raWWarUserIO)return;
 const state={x:0,z:0,yaw:0,pitch:0,keys:new Set(),last:0,raf:0};
 const clamp=(v,a,b)=>Math.max(a,Math.min(b,v));
 const dirs={forward:[0,-1],backward:[0,1],left:[-1,0],right:[1,0]};
 window.addEventListener("rawwar:userio-intent",event=>{
  if(root.hidden)return;
  const d=event.detail||{},p=d.payload||{},name=d.semanticIntent?.name;
  if(name==="player.move"&&d.source==="keyboard"){
   if(p.phase==="start"&&dirs[p.direction])state.keys.add(p.direction);
   if(p.phase==="stop")state.keys.delete(p.direction);
  }
  if(name==="player.look"&&d.source==="mouse"){
   state.yaw=clamp(state.yaw+p.deltaX*.11,-48,48);
   state.pitch=clamp(state.pitch+p.deltaY*.07,-16,16);
  }
 });
 const active=()=>!document.hidden&&!root.hidden;
 const render=now=>{
  state.raf=0;
  if(!active()){state.keys.clear();return;}
  const dt=Math.min(.05,(now-state.last)/1000||0);state.last=now;
  let x=0,z=0;for(const k of state.keys){x+=dirs[k][0];z+=dirs[k][1];}
  const len=Math.hypot(x,z)||1;if(x||z){x/=len;z/=len;const a=state.yaw*Math.PI/180;
   state.x=clamp(state.x+(x*Math.cos(a)-z*Math.sin(a))*3.2*dt,-2.4,2.4);
   state.z=clamp(state.z+(x*Math.sin(a)+z*Math.cos(a))*3.2*dt,-10,2.2);
  }
  scene.style.setProperty("--ship-x",(state.x*48).toFixed(1)+"px");
  scene.style.setProperty("--ship-z",(state.z*48).toFixed(1)+"px");
  scene.style.setProperty("--ship-yaw",state.yaw+"deg");
  scene.style.setProperty("--ship-pitch",state.pitch+"deg");
  const pos=document.getElementById("shipPosition");
  if(pos&&!root.classList.contains("closing"))pos.textContent=state.z<-6?"FLIGHT DECK AHEAD":"CABIN PRESSURE NOMINAL";
  const seat=document.querySelector(".pilot-seat-action");
  if(seat)seat.disabled=state.z>-7.2;
  if(active())state.raf=requestAnimationFrame(render);
 };
 const sync=()=>{
  if(active()&&!state.raf){state.last=0;state.raf=requestAnimationFrame(render);}
  else if(!active()){if(state.raf)cancelAnimationFrame(state.raf);state.raf=0;state.last=0;state.keys.clear();}
 };
 new MutationObserver(sync).observe(root,{attributes:true,attributeFilter:["hidden"]});
 document.addEventListener("visibilitychange",sync);
 window.addEventListener("blur",()=>state.keys.clear());
 sync();
 window.raWWarShipInterior=Object.freeze({activate(){state.x=0;state.z=0;state.yaw=0;state.pitch=0;state.keys.clear();window.raWWarUserIO.setMode("fps");sync();}});
})();