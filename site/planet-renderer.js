/* raWWar planetary approach renderer — WebGL2, no external runtime dependencies. */
(()=>{
 "use strict";
 const canvas=document.getElementById("planetRenderer");
 if(!canvas)return;
 const fallback=document.getElementById("flightScene");
 let gl,program,uniforms,raf=0,last=0,active=false;
 const state={progress:0,yaw:0,pitch:0,roll:0,offset:0,time:0};
 const vertex=`#version 300 es
 in vec2 position;
 out vec2 uv;
 void main(){uv=position*.5+.5;gl_Position=vec4(position,0.,1.);}`;
 const fragment=`#version 300 es
 precision highp float;
 in vec2 uv;out vec4 color;
 uniform vec2 resolution;uniform float progress,yaw,pitch,roll,time;
 float hash(vec3 p){p=fract(p*.3183099+.1);p*=17.;return fract(p.x*p.y*p.z*(p.x+p.y+p.z));}
 float noise(vec3 p){vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
 return mix(mix(mix(hash(i),hash(i+vec3(1,0,0)),f.x),mix(hash(i+vec3(0,1,0)),hash(i+vec3(1,1,0)),f.x),f.y),
 mix(mix(hash(i+vec3(0,0,1)),hash(i+vec3(1,0,1)),f.x),mix(hash(i+vec3(0,1,1)),hash(i+vec3(1,1,1)),f.x),f.y),f.z);}
 float fbm(vec3 p){float v=0.,a=.5;for(int i=0;i<5;i++){v+=a*noise(p);p*=2.03;a*=.5;}return v;}
 mat3 camera(){float cy=cos(yaw),sy=sin(yaw),cp=cos(pitch),sp=sin(pitch),cr=cos(roll),sr=sin(roll);
 return mat3(cy,0.,-sy,sy*sp,cp,cy*sp,sy*cp,-sp,cy*cp)*mat3(cr,sr,0.,-sr,cr,0.,0.,0.,1.);}
 void main(){
  vec2 p=(gl_FragCoord.xy-.5*resolution)/resolution.y;
  vec3 rd=normalize(camera()*vec3(p*1.28,-1.35));
  vec3 sky=mix(vec3(.012,.026,.044),vec3(.055,.105,.14),smoothstep(-.2,.65,rd.y));
  float stars=step(.9975,hash(floor(rd*850.)))*(.35+.65*hash(floor(rd*1700.)));
  sky+=vec3(.55,.78,.82)*stars*(1.-smoothstep(.12,.7,rd.y));
  vec3 ro=vec3(0.,.12,2.8);
  float approach=clamp(progress/100.,0.,1.);
  float radius=mix(.78,2.28, smoothstep(.05,.92,approach));
  vec3 center=vec3(0.,mix(-.82,-.05,approach),-1.5);
  vec3 oc=ro-center;float b=dot(oc,rd),c=dot(oc,oc)-radius*radius;
  float disc=b*b-c;
  if(disc>0.){
   float t=-b-sqrt(disc);if(t<0.)t=-b+sqrt(disc);
   if(t>0.){
    vec3 pos=ro+rd*t,n=normalize(pos-center);
    vec3 light=normalize(vec3(-.55,.72,.6));
    float land=fbm(n*5.2+vec3(.0,0.,time*.003));
    float ridges=fbm(n*18.)*.55+fbm(n*39.)*.25;
    float ocean=smoothstep(.43,.58,land);
    vec3 sea=mix(vec3(.012,.055,.082),vec3(.025,.16,.19),land);
    vec3 ground=mix(vec3(.12,.19,.14),vec3(.43,.39,.27),ridges);
    vec3 surface=mix(sea,ground,ocean);
    float diffuse=max(dot(n,light),0.);
    float spec=pow(max(dot(reflect(-light,n),-rd),0.),34.)*.18;
    float clouds=smoothstep(.57,.73,fbm(n*27.+vec3(time*.012,0.,time*.004)))*.72;
    surface=mix(surface,vec3(.72,.82,.8),clouds);
    surface*=.22+.92*diffuse;
    surface+=spec;
    float atmosphere=pow(1.-max(dot(n,-rd),0.),3.8);
    vec3 atmo=vec3(.18,.72,.82)*atmosphere*.85;
    float limb=smoothstep(.0,.18,atmosphere);
    vec3 col=mix(surface,atmo,limb*.72);
    float haze=exp(-t*.13)*.14;
    color=vec4(mix(col,vec3(.27,.49,.56),haze),1.);
   }else color=vec4(sky,1.);
  }else color=vec4(sky,1.);
 }
`;
 function compile(type,source){const s=gl.createShader(type);gl.shaderSource(s,source);gl.compileShader(s);if(!gl.getShaderParameter(s,gl.COMPILE_STATUS))throw new Error(gl.getShaderInfoLog(s));return s;}
 function init(){
  gl=canvas.getContext("webgl2",{alpha:false,antialias:true,powerPreference:"high-performance"});
  if(!gl)return false;
  program=gl.createProgram();gl.attachShader(program,compile(gl.VERTEX_SHADER,vertex));gl.attachShader(program,compile(gl.FRAGMENT_SHADER,fragment));gl.linkProgram(program);
  if(!gl.getProgramParameter(program,gl.LINK_STATUS))throw new Error(gl.getProgramInfoLog(program));
  gl.useProgram(program);
  const buffer=gl.createBuffer();gl.bindBuffer(gl.ARRAY_BUFFER,buffer);
  gl.bufferData(gl.ARRAY_BUFFER,new Float32Array([-1,-1,1,-1,-1,1,-1,1,1,-1,1,1]),gl.STATIC_DRAW);
  const loc=gl.getAttribLocation(program,"position");gl.enableVertexAttribArray(loc);gl.vertexAttribPointer(loc,2,gl.FLOAT,false,0,0);
  uniforms={resolution:gl.getUniformLocation(program,"resolution"),progress:gl.getUniformLocation(program,"progress"),yaw:gl.getUniformLocation(program,"yaw"),pitch:gl.getUniformLocation(program,"pitch"),roll:gl.getUniformLocation(program,"roll"),time:gl.getUniformLocation(program,"time")};
  canvas.addEventListener("webglcontextlost",e=>{e.preventDefault();active=false;canvas.classList.remove("renderer-ready");});
  canvas.addEventListener("webglcontextrestored",()=>{try{if(init())start();}catch(_){canvas.classList.remove("renderer-ready");}});
  return true;
 }
 function resize(){const dpr=Math.min(window.devicePixelRatio||1,2),w=Math.max(1,Math.floor(canvas.clientWidth*dpr)),h=Math.max(1,Math.floor(canvas.clientHeight*dpr));if(canvas.width!==w||canvas.height!==h){canvas.width=w;canvas.height=h;}gl.viewport(0,0,w,h);gl.uniform2f(uniforms.resolution,w,h);}
 function draw(now){if(!active)return;resize();state.time=now*.001;gl.useProgram(program);
  gl.uniform1f(uniforms.progress,state.progress);gl.uniform1f(uniforms.yaw,state.yaw);gl.uniform1f(uniforms.pitch,state.pitch);gl.uniform1f(uniforms.roll,state.roll);gl.uniform1f(uniforms.time,state.time);
  gl.drawArrays(gl.TRIANGLES,0,6);raf=requestAnimationFrame(draw);
 }
 function start(){if(active)return;active=true;canvas.classList.add("renderer-ready");if(fallback)fallback.setAttribute("aria-hidden","true");raf=requestAnimationFrame(draw);}
 window.raWWarPlanetRenderer={
  update(values){Object.assign(state,values);},
  get status(){return gl?"webgl2-ready":"fallback";}
 };
 try{if(init())start();}catch(error){console.warn("Planet renderer unavailable; retaining flight-scene fallback.",error);canvas.classList.remove("renderer-ready");}
})();