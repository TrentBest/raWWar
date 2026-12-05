/* raWWar hangar-bay first-person scene.
 * FSM_UserIO remains the input boundary; this module owns only this scene's
 * bounded presentation locomotion and never changes authoritative world state.
 */
(()=>{"use strict";
 const world=document.getElementById("hangarWorld"),scene=document.getElementById("hangarScene"),stage=document.getElementById("entryStage");
 if(!world||!scene||!stage||!window.raWWarUserIO)return;
 const state={x:0,z:0,yaw:0,pitch:0,keys:new Set(),last:0,raf:0};
 const clamp=(v,a,b)=>Math.max(a,Math.min(b,v));
 const direction={forward:[0,-1],backward:[0,1],left:[-1,0],right:[1,0]};
 const publish=event=>{const detail=event.detail||{},name=detail.semanticIntent?.name,p=detail.payload||{};
  if(name==="player.move"&&detail.source==="keyboard"){
   if(p.phase==="start"&&direction[p.direction])state.keys.add(p.direction);
   if(p.phase==="stop")state.keys.delete(p.direction);
  }
  if(name==="player.look"&&detail.source==="mouse"){
   state.yaw=clamp(state.yaw+p.deltaX*.12,-72,72);
   state.pitch=clamp(state.pitch+p.deltaY*.08,-22,22);
  }
 };
 window.addEventListener("rawwar:userio-intent",publish);
 window.raWWarUserIO.setMode("fps");
 const active=()=>!document.hidden&&!stage.hidden;
 const render=now=>{
  state.raf=0;
  if(!active()){state.keys.clear();return;}
  const dt=Math.min(.05,(now-state.last)/1000||0);state.last=now;
  let dx=0,dz=0;
  for(const key of state.keys){const v=direction[key];dx+=v[0];dz+=v[1];}
  const length=Math.hypot(dx,dz)||1;if(dx||dz){dx/=length;dz/=length;
   const angle=state.yaw*Math.PI/180,speed=5.2;
   state.x=clamp(state.x+(dx*Math.cos(angle)-dz*Math.sin(angle))*speed*dt,-13,13);
   state.z=clamp(state.z+(dx*Math.sin(angle)+dz*Math.cos(angle))*speed*dt,-30,9);
  }
  scene.style.setProperty("--walk-x",(state.x*45).toFixed(1)+"px");
  scene.style.setProperty("--walk-z",(state.z*45).toFixed(1)+"px");
  scene.style.setProperty("--look-yaw",state.yaw.toFixed(2)+"deg");
  scene.style.setProperty("--look-pitch",state.pitch.toFixed(2)+"deg");
  const board=document.querySelector(".craft-board");
  if(board)board.disabled=Math.hypot(state.x,state.z+18)>4.2;
  const pos=document.getElementById("hangarPosition");
  if(pos)pos.textContent="POSITION "+Math.round(state.x*10).toString().padStart(3,"0")+" / "+Math.round(state.z*10).toString().padStart(3,"0");
  if(active())state.raf=requestAnimationFrame(render);
 };
 const sync=()=>{
  if(active()&&!state.raf){state.last=0;state.raf=requestAnimationFrame(render);}
  else if(!active()){if(state.raf)cancelAnimationFrame(state.raf);state.raf=0;state.last=0;state.keys.clear();}
 };
 new MutationObserver(sync).observe(stage,{attributes:true,attributeFilter:["hidden"]});
 document.addEventListener("visibilitychange",sync);
 window.addEventListener("blur",()=>state.keys.clear());
 sync();
})();