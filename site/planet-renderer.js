/* raWWar continuous arrival renderer — WebGL2, procedural and dependency-free. */
(()=>{
 "use strict";
 const canvas=document.getElementById("planetRenderer");
 if(!canvas)return;
 const fallback=document.getElementById("flightScene");
 let gl,program,uniforms,active=false;
 const state={progress:0,yaw:0,pitch:0,roll:0,offset:0,time:0};
 const vertex=`#version 300 es
 in vec2 position;out vec2 uv;
 void main(){uv=position*.5+.5;gl_Position=vec4(position,0.,1.);}`;
 const fragment=`#version 300 es
 precision highp float;
 in vec2 uv;out vec4 color;
 uniform vec2 resolution;uniform float progress,yaw,pitch,roll,time,offset;
 float hash(vec3 p){p=fract(p*.3183099+.1);p*=17.;return fract(p.x*p.y*p.z*(p.x+p.y+p.z));}
 float noise(vec3 p){vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
 return mix(mix(mix(hash(i),hash(i+vec3(1,0,0)),f.x),mix(hash(i+vec3(0,1,0)),hash(i+vec3(1,1,0)),f.x),f.y),mix(mix(hash(i+vec3(0,0,1)),hash(i+vec3(1,0,1)),f.x),mix(hash(i+vec3(0,1,1)),hash(i+vec3(1,1,1)),f.x),f.y),f.z);}
 float fbm(vec3 p){float v=0.,a=.5;for(int i=0;i<5;i++){v+=a*noise(p);p*=2.03;a*=.5;}return v;}
 float box(vec3 p,vec3 b){vec3 q=abs(p)-b;return length(max(q,0.))+min(max(q.x,max(q.y,q.z)),0.);}
 mat3 camera(){float cy=cos(yaw),sy=sin(yaw),cp=cos(pitch),sp=sin(pitch),cr=cos(roll),sr=sin(roll);return mat3(cy,0.,-sy,sy*sp,cp,cy*sp,sy*cp,-sp,cy*cp)*mat3(cr,sr,0.,-sr,cr,0.,0.,0.,1.);}
 vec3 planet(vec3 ro,vec3 rd,float p){
  // Preserve the first orbital reveal, then physically advance the pilot camera toward the globe.
  vec3 center=vec3(0.,mix(-.82,-.05,smoothstep(.02,.42,p)),-1.5);
  float radius=mix(.78,2.35,smoothstep(.02,.48,p));
  vec3 oc=ro-center;float b=dot(oc,rd),c=dot(oc,oc)-radius*radius,disc=b*b-c;
  if(disc<0.)return vec3(-1.);
  float t=-b-sqrt(disc);if(t<0.)t=-b+sqrt(disc);if(t<0.)return vec3(-1.);
  vec3 pos=ro+rd*t,n=normalize(pos-center),light=normalize(vec3(-.55,.72,.6));
  float land=fbm(n*5.2),ridges=fbm(n*18.)*.55+fbm(n*39.)*.25;
  float ocean=smoothstep(.43,.58,land);
  vec3 sea=mix(vec3(.012,.055,.082),vec3(.025,.16,.19),land);
  vec3 ground=mix(vec3(.12,.19,.14),vec3(.43,.39,.27),ridges);
  vec3 surface=mix(sea,ground,ocean);
  float clouds=smoothstep(.57,.73,fbm(n*27.+vec3(time*.012,0.,time*.004)))*.72;
  surface=mix(surface,vec3(.78,.86,.85),clouds);
  surface*=.2+.95*max(dot(n,light),0.);
  surface+=pow(max(dot(reflect(-light,n),-rd),0.),34.)*.18;
  float atmosphere=pow(1.-max(dot(n,-rd),0.),3.8);
  return mix(surface,vec3(.18,.72,.82),smoothstep(.0,.18,atmosphere)*.72);
 }
 vec3 arrivalWorld(vec2 screen,vec3 rd,float p){
  float stage=smoothstep(.34,.53,p);
  vec3 sky=mix(vec3(.025,.09,.14),vec3(.52,.68,.72),smoothstep(-.28,.34,rd.y));
  float sun=pow(max(dot(rd,normalize(vec3(-.5,.35,-1.))),0.),90.);
  sky+=vec3(1.,.72,.42)*sun*1.7;
  float horizon=-.18+pitch*.35;
  float denom=max(.025,-rd.y);
  float t=1.15/denom;
  if(rd.y>=horizon||t<0.)return sky;
  vec3 hit=rd*t*vec3(1.,1.,1.);
  vec2 world=vec2(hit.x*3.5+offset*.018, t*1.9+progress*1.3);
  float elevation=fbm(vec3(world*.075,0.))*1.4+fbm(vec3(world*.24,2.))*.25;
  vec3 terrain=mix(vec3(.12,.19,.16),vec3(.37,.34,.25),smoothstep(.2,1.2,elevation));
  float ridges=fbm(vec3(world*.42,3.));
  terrain+=vec3(.08,.07,.045)*ridges;
  float road=1.-smoothstep(.012,.035,abs(fract(world.x*.035)-.5));
  terrain=mix(terrain,vec3(.18,.2,.19),road*.4);
  vec3 scene=terrain;
  float city=smoothstep(.62,.78,p);
  if(city>0.){
   vec2 cell=vec2(world.x,world.y);
   vec2 grid=mod(cell+vec2(180.),18.)-9.;
   float block=step(.35,hash(vec3(floor(cell/18.),7.)));
   float height=mix(2.,15.,hash(vec3(floor(cell/18.),11.)));
   float building=1.-smoothstep(.0,.8,abs(grid.x)-mix(2.2,4.2,hash(vec3(floor(cell/18.),4.))));
   float face=building*block*smoothstep(0.,height, t*.12);
   vec3 towers=mix(vec3(.12,.2,.22),vec3(.3,.38,.39),hash(vec3(floor(cell/18.),2.)));
   float windows=step(.82,hash(vec3(floor(world*vec2(1.4,2.)),9.)))*face;
   towers+=vec3(1.,.58,.25)*windows*.8;
   scene=mix(scene,towers,face*city);
  }
  float port=smoothstep(.86,.96,p);
  if(port>0.){
   vec2 q=screen;
   float gantry=1.-smoothstep(.012,.03,abs(q.y-(.38+.12*sin(q.x*3.))));
   float pylons=1.-smoothstep(.012,.03,abs(abs(q.x)-(.58+.06*sin(q.y*4.))));
   float deck=1.-smoothstep(.012,.04,abs(q.y+.42));
   float structure=max(max(gantry,pylons),deck);
   vec3 metal=mix(vec3(.12,.2,.23),vec3(.4,.52,.54),.5+.5*sin(q.x*24.+q.y*8.));
   scene=mix(scene,metal,structure*port);
   float beacon=step(.975,hash(vec3(floor(q*vec2(38.,24.)),3.)))*port;
   scene+=vec3(1.,.32,.08)*beacon*1.8;
   // Ships in distinct traffic lanes: glowing engines trail their compact hulls.
   for(int i=0;i<7;i++){
    float fi=float(i);
    float lane=(fi-3.)*.19;
    float z=time*(.08+fi*.012)+fi*1.7;
    vec2 ship=vec2(lane+.12*sin(z),.12+fract(z)*.65);
    float hull=1.-smoothstep(.008,.022,length((q-ship)*vec2(1.7,1.)));
    float engine=1.-smoothstep(.012,.04,length((q-ship+vec2(0.,.035))*vec2(1.2,1.)));
    scene=mix(scene,vec3(.58,.72,.76),hull*port);
    scene+=vec3(.2,.72,1.)*engine*port;
   }
  }
  float haze=exp(-t*.045);
  return mix(scene,sky,haze*.12);
 }
 void main(){
  vec2 screen=(gl_FragCoord.xy-.5*resolution)/resolution.y;
  vec3 rd=normalize(camera()*vec3(screen*1.22,-1.3));
  float approach=smoothstep(.22,.49,p);
  vec3 ro=vec3(0.,.12,mix(2.8,-.72,approach));
  float p=clamp(progress/100.,0.,1.);
  vec3 stars=vec3(.012,.026,.044)+vec3(.55,.78,.82)*step(.9975,hash(floor(rd*850.)));
  vec3 orbital=planet(ro,rd,p);
  if(orbital.x<0.)orbital=stars;
  vec3 arrival=arrivalWorld(screen,rd,p);
  // Atmospheric handoff overlaps camera travel: never park on a static full-disc planet.
  float transition=smoothstep(.39,.57,p);
  vec3 result=mix(orbital,arrival,transition);
  // Re-entry glow peaks during atmospheric crossing, then clears for the surface flyover.
  float heat=(1.-smoothstep(.38,.62,p))*smoothstep(.27,.43,p);
  result+=vec3(1.,.25,.07)*heat*.11*(.6+.4*sin(time*9.));
  float vignette=1.-smoothstep(.48,.95,length(screen));
  result*=.72+.28*vignette;
  color=vec4(result,1.);
 }`;
 function compile(type,source){const s=gl.createShader(type);gl.shaderSource(s,source);gl.compileShader(s);if(!gl.getShaderParameter(s,gl.COMPILE_STATUS))throw new Error(gl.getShaderInfoLog(s));return s;}
 function init(){
  gl=canvas.getContext("webgl2",{alpha:false,antialias:true,powerPreference:"high-performance"});if(!gl)return false;
  program=gl.createProgram();gl.attachShader(program,compile(gl.VERTEX_SHADER,vertex));gl.attachShader(program,compile(gl.FRAGMENT_SHADER,fragment));gl.linkProgram(program);
  if(!gl.getProgramParameter(program,gl.LINK_STATUS))throw new Error(gl.getProgramInfoLog(program));
  gl.useProgram(program);const buffer=gl.createBuffer();gl.bindBuffer(gl.ARRAY_BUFFER,buffer);
  gl.bufferData(gl.ARRAY_BUFFER,new Float32Array([-1,-1,1,-1,-1,1,-1,1,1,-1,1,1]),gl.STATIC_DRAW);
  const loc=gl.getAttribLocation(program,"position");gl.enableVertexAttribArray(loc);gl.vertexAttribPointer(loc,2,gl.FLOAT,false,0,0);
  uniforms={resolution:gl.getUniformLocation(program,"resolution"),progress:gl.getUniformLocation(program,"progress"),yaw:gl.getUniformLocation(program,"yaw"),pitch:gl.getUniformLocation(program,"pitch"),roll:gl.getUniformLocation(program,"roll"),time:gl.getUniformLocation(program,"time"),offset:gl.getUniformLocation(program,"offset")};
  canvas.addEventListener("webglcontextlost",e=>{e.preventDefault();active=false;canvas.classList.remove("renderer-ready");});
  canvas.addEventListener("webglcontextrestored",()=>{try{if(init())start();}catch(error){console.warn("Renderer restore failed",error);}});
  return true;
 }
 function resize(){const dpr=Math.min(window.devicePixelRatio||1,1.75),w=Math.max(1,Math.floor(canvas.clientWidth*dpr)),h=Math.max(1,Math.floor(canvas.clientHeight*dpr));if(canvas.width!==w||canvas.height!==h)canvas.width=w,canvas.height=h;gl.viewport(0,0,w,h);gl.uniform2f(uniforms.resolution,w,h);}
 function draw(now){if(!active)return;resize();state.time=now*.001;gl.useProgram(program);gl.uniform1f(uniforms.progress,state.progress);gl.uniform1f(uniforms.yaw,state.yaw);gl.uniform1f(uniforms.pitch,state.pitch);gl.uniform1f(uniforms.roll,state.roll);gl.uniform1f(uniforms.time,state.time);gl.uniform1f(uniforms.offset,state.offset);gl.drawArrays(gl.TRIANGLES,0,6);requestAnimationFrame(draw);}
 function start(){if(active)return;active=true;canvas.classList.add("renderer-ready");if(fallback)fallback.setAttribute("aria-hidden","true");requestAnimationFrame(draw);}
 window.raWWarPlanetRenderer={update(values){Object.assign(state,values);},get status(){return gl?"webgl2-ready":"fallback";}};
 try{if(init())start();}catch(error){console.warn("Arrival renderer unavailable; retaining accessible fallback.",error);canvas.classList.remove("renderer-ready");}
})();