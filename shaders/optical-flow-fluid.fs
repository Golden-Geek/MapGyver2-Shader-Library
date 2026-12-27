/*{
  "ISFVSN":"2",
  "LABEL":"Optical Flow Fluid",
  "DESCRIPTION":"Optical flow drives ink, emitted particles and permanent additive tracers in the same fluid. Bind Texture 0. With no texture, a procedural source runs. Preview: 0 fluid and particles, 1 input, 2 optical flow, 3 particles.",
  "CATEGORIES":["Feedback Effects","Feedback","Simulation"],
  "INPUTS":[
    {"NAME":"sourceImage","TYPE":"image","LABEL":"Optical Flow/Motion Source"},
    {"NAME":"flowNoiseFloor","TYPE":"float","LABEL":"Optical Flow/Threshold","DEFAULT":0.021,"MIN":0.0,"MAX":0.12},
    {"NAME":"flowBlur","TYPE":"float","LABEL":"Optical Flow/Blur","DEFAULT":1.25,"MIN":0.0,"MAX":5.0},
    {"NAME":"flowGain","TYPE":"float","LABEL":"Optical Flow/Motion Force","DEFAULT":1.35,"MIN":0.0,"MAX":4.0},
    {"NAME":"inkGain","TYPE":"float","LABEL":"Fluid/Ink Amount","DEFAULT":1.25,"MIN":0.0,"MAX":4.0},
    {"NAME":"trail","TYPE":"float","LABEL":"Fluid/Life (s)","DEFAULT":2.7,"MIN":0.2,"MAX":25.0},
    {"NAME":"fluidDrag","TYPE":"float","LABEL":"Fluid/Drag","DEFAULT":2.2,"MIN":0.0,"MAX":18.0},
    {"NAME":"swirl","TYPE":"float","LABEL":"Fluid/Vorticity","DEFAULT":18.0,"MIN":0.0,"MAX":55.0},
    {"NAME":"particleDensity","TYPE":"float","LABEL":"Emitted Particles/Density","DEFAULT":0.84,"MIN":0.0,"MAX":1.0},
    {"NAME":"particleLife","TYPE":"float","LABEL":"Emitted Particles/Life (s)","DEFAULT":2.8,"MIN":0.4,"MAX":8.0},
    {"NAME":"particleSize","TYPE":"float","LABEL":"Emitted Particles/Size","DEFAULT":6.0,"MIN":2.0,"MAX":16.0},
    {"NAME":"particleOpacity","TYPE":"float","LABEL":"Emitted Particles/Opacity","DEFAULT":0.85,"MIN":0.0,"MAX":1.0},
    {"NAME":"particleStretch","TYPE":"float","LABEL":"Emitted Particles/Streak","DEFAULT":1.0,"MIN":0.0,"MAX":12.0},
    {"NAME":"particleColor","TYPE":"color","LABEL":"Emitted Particles/Color/Base Color","DEFAULT":[0.66,0.93,1.0,1.0]},
    {"NAME":"particleSpeedColor","TYPE":"color","LABEL":"Emitted Particles/Color/Fast Color","DEFAULT":[1.0,0.27,0.07,1.0]},
    {"NAME":"particleSpeedSensitivity","TYPE":"float","LABEL":"Emitted Particles/Color/Speed Sensitivity","DEFAULT":1.0,"MIN":0.0,"MAX":4.0},
    {"NAME":"particleGlow","TYPE":"float","LABEL":"Emitted Particles/Glow/Amount","DEFAULT":0.65,"MIN":0.0,"MAX":3.0},
    {"NAME":"particleBloomRadius","TYPE":"float","LABEL":"Emitted Particles/Glow/Bloom Radius","DEFAULT":27.0,"MIN":12.0,"MAX":54.0},
    {"NAME":"tracerDensity","TYPE":"float","LABEL":"Permanent Tracers/Density","DEFAULT":0.5,"MIN":0.0,"MAX":1.0},
    {"NAME":"tracerSize","TYPE":"float","LABEL":"Permanent Tracers/Size","DEFAULT":4.0,"MIN":2.0,"MAX":16.0},
    {"NAME":"tracerOpacity","TYPE":"float","LABEL":"Permanent Tracers/Opacity","DEFAULT":0.42,"MIN":0.0,"MAX":1.0},
    {"NAME":"tracerStretch","TYPE":"float","LABEL":"Permanent Tracers/Streak","DEFAULT":1.0,"MIN":0.0,"MAX":12.0},
    {"NAME":"tracerColor","TYPE":"color","LABEL":"Permanent Tracers/Color/Base Color","DEFAULT":[0.48,0.64,1.0,1.0]},
    {"NAME":"tracerSpeedColor","TYPE":"color","LABEL":"Permanent Tracers/Color/Fast Color","DEFAULT":[0.25,1.0,0.69,1.0]},
    {"NAME":"tracerSpeedSensitivity","TYPE":"float","LABEL":"Permanent Tracers/Color/Speed Sensitivity","DEFAULT":1.0,"MIN":0.0,"MAX":4.0},
    {"NAME":"tracerGlow","TYPE":"float","LABEL":"Permanent Tracers/Glow/Amount","DEFAULT":0.25,"MIN":0.0,"MAX":3.0},
    {"NAME":"tracerBloomRadius","TYPE":"float","LABEL":"Permanent Tracers/Glow/Bloom Radius","DEFAULT":21.0,"MIN":12.0,"MAX":54.0},
    {"NAME":"displayMode","TYPE":"long","LABEL":"Preview/Index","DEFAULT":0,"MIN":0,"MAX":3},
    {"NAME":"sourceOpacity","TYPE":"float","LABEL":"Preview/Source Opacity","DEFAULT":0.0,"MIN":0.0,"MAX":1.0}
  ],
  "PASSES":[
    {"TARGET":"velocityField","WIDTH":385,"HEIGHT":432,"FLOAT":true},
    {"TARGET":"motionField","WIDTH":384,"HEIGHT":325,"FLOAT":true,"PERSISTENT":true},
    {"TARGET":"velocityField","WIDTH":385,"HEIGHT":432,"FLOAT":true},
    {"TARGET":"pressureField","WIDTH":512,"HEIGHT":256,"FLOAT":true,"PERSISTENT":true},
    {"TARGET":"pressureField","WIDTH":512,"HEIGHT":256,"FLOAT":true},
    {"TARGET":"pressureField","WIDTH":512,"HEIGHT":256,"FLOAT":true},
    {"TARGET":"fluidState","WIDTH":768,"HEIGHT":648,"FLOAT":true,"PERSISTENT":true},
    {}
  ]
}*/

const vec2 grid = vec2(384.0,216.0);
const vec2 flowUnits = vec2(192.0,108.0); // Keep the existing speed and force controls in their original units.
const vec2 stepX = vec2(1.0/384.0,0.0), stepY = vec2(0.0,1.0/216.0);
const vec2 velocityAtlas = vec2(385.0,432.0);
const vec2 motionAtlas = vec2(384.0,325.0);
const vec2 vectorOrigin = vec2(0.0,216.0);
const vec2 historyMeta = vec2(0.5,324.5);
const vec2 cameraMeta = vec2(384.5,0.5);
const float nominalRate = 60.0;
const vec2 pressureAtlas = vec2(512.0,256.0);
const vec2 fluidAtlas = vec2(768.0,648.0);
const vec2 particleLayer = vec2(768.0,432.0);
const vec2 particleTiles = vec2(64.0,36.0);
const vec2 layerOrigin = vec2(0.0,216.0);
const vec2 bloomOrigin = vec2(384.0,0.0), bloomGrid = vec2(192.0,108.0);
const vec2 tracerOrigin = vec2(384.0,4.0), tracerMarker = vec2(511.0,0.0);
const float tracerTotal = 4608.0;
const float particleSlots = 8.0;
const float birthSlots = 6.0;
const float tilePixels = 12.0;
const float wakeWindow = 4.0;

vec3 stamp(vec2 p, vec2 c, vec2 phase, vec3 tint) {
    vec2 q=(p-c)*vec2(1.777778,1.0);
    float r=length(q);
    float body=1.0-smoothstep(0.052,0.086,r);
    float detail=0.66+0.19*sin(q.x*134.0+q.y*42.0+phase.x)+0.15*cos(q.y*106.0-q.x*58.0+phase.y);
    return tint*body*detail;
}
vec4 sourceSample(vec2 p) {
    if (IMG_SIZE(sourceImage).x > 1.0) return IMG_NORM_PIXEL(sourceImage,p);
    float t=float(FRAMEINDEX)/60.0;
    vec3 color=stamp(p,vec2(0.50+0.25*cos(t*0.88),0.50+0.23*sin(t*1.25)),vec2(0.2,0.8),vec3(0.10,0.90,1.0))
         + stamp(p,vec2(0.50+0.27*cos(t*0.77+2.6),0.50+0.25*sin(t*1.04+2.0)),vec2(1.0,2.1),vec3(1.0,0.28,0.16));
    return vec4(color,1.0);
}
vec3 sourceColor(vec2 p) { return sourceSample(p).rgb; }
float luminanceAt(vec2 p) {
    // Perceptual luminance retains detail in the shadows of a webcam image.
    return sqrt(clamp(dot(sourceColor(clamp(p,vec2(0.0),vec2(1.0))),vec3(0.2126,0.7152,0.0722)),0.0,1.0));
}
float liveFine(vec2 p) {
    vec2 d=0.55/grid;
    return 0.25*(luminanceAt(p-d)+luminanceAt(p+d)
                +luminanceAt(p+vec2(d.x,-d.y))+luminanceAt(p+vec2(-d.x,d.y)));
}
vec2 historyAt(vec2 p) {
    vec2 q=clamp(p*grid,vec2(0.5),grid-0.5);
    return IMG_NORM_PIXEL(motionField,q/motionAtlas).xy;
}
vec3 lastCameraFrame() { return IMG_NORM_PIXEL(motionField,historyMeta/motionAtlas).xyz; }
vec3 cameraFrame() { return IMG_NORM_PIXEL(velocityField,cameraMeta/velocityAtlas).xyz; }
vec3 motionVectorAt(vec2 p) {
    vec2 q=clamp(p*flowUnits,vec2(0.5),flowUnits-0.5);
    return IMG_NORM_PIXEL(motionField,(vectorOrigin+q)/motionAtlas).xyz;
}
float sourceMode() { return IMG_SIZE(sourceImage).x>1.0 ? 2.0 : 1.0; }
float webcamTick() { return clamp(TIMEDELTA,1.0/240.0,0.22); }

vec3 observeCamera() {
    vec3 last=lastCameraFrame();
    float mode=sourceMode();
    if (FRAMEINDEX==0 || last.z!=mode) return vec3(1.0,1.0/30.0,1.0);
    float elapsed=last.x+webcamTick();
    // An unchanged camera buffer is often rendered two or more times. Check
    // a sparse signature of the exact filtered samples, once for the frame.
    float difference=0.0, changed=0.0;
    int taps=min(24,int(RENDERSIZE.x));
    for (int i=0;i<taps;i++) {
        vec2 uv=(vec2(float(i%6),float(i/6))+vec2(0.5))/vec2(6.0,4.0);
        vec2 p=(floor(uv*grid)+0.5)/grid;
        float d=abs(liveFine(p)-historyAt(p).x);
        difference+=d;
        changed=max(changed,d);
    }
    bool fresh=mode==1.0 || changed>0.00008;
    bool reset=fresh && (elapsed>0.23 || difference>24.0*0.24);
    return vec3(fresh ? 1.0 : 0.0,clamp(elapsed,1.0/120.0,0.18),reset ? 1.0 : 0.0);
}
// Clamp reads to their subimage so bilinear filtering cannot cross an atlas boundary.
vec2 fluidPixel(vec2 p) { return clamp(p*grid,vec2(0.5),grid-0.5); }
vec4 velocityAt(vec2 p, bool upper) {
    return IMG_NORM_PIXEL(velocityField,(fluidPixel(p)+(upper ? layerOrigin : vec2(0.0)))/velocityAtlas);
}
vec2 flowAt(vec2 p) { return velocityAt(p,true).xy; }
float wakeAt(vec2 p) { return velocityAt(p,true).z; }
vec4 fluidAt(vec2 p) { return IMG_NORM_PIXEL(fluidState,fluidPixel(p)/fluidAtlas); }
// Store motion wake alongside the previous frame's pressure, separate from RGB bloom.
float historyWake(vec2 p) { return IMG_NORM_PIXEL(pressureField,fluidPixel(p)/pressureAtlas).z; }
float motionDrive(vec2 flow) { return smoothstep(0.075,0.24,length(flow)); }
vec4 cubicWeights(float t) {
    float u=1.0-t;
    return vec4(u*u*u,4.0-6.0*t*t+3.0*t*t*t,4.0-6.0*u*u+3.0*u*u*u,t*t*t)/6.0;
}
// Reconstruct the display ink with a cubic B-spline. Reuse its four bilinear
// reads for the shading gradient instead of outlining individual fluid cells.
vec3 displayInk(vec2 p) {
    vec2 cell=p*grid-0.5;
    vec2 pixel=floor(cell)+0.5;
    vec4 x=cubicWeights(fract(cell.x)), y=cubicWeights(fract(cell.y));
    vec2 lo=pixel-1.0+vec2(x.y/(x.x+x.y),y.y/(y.x+y.y));
    vec2 hi=pixel+1.0+vec2(x.w/(x.z+x.w),y.w/(y.z+y.w));
    vec2 w=vec2(x.z+x.w,y.z+y.w);
    float a=fluidAt(lo/grid).z, b=fluidAt(vec2(hi.x,lo.y)/grid).z;
    float c=fluidAt(vec2(lo.x,hi.y)/grid).z, d=fluidAt(hi/grid).z;
    float left=mix(a,c,w.y), right=mix(b,d,w.y);
    return vec3(mix(left,right,w.x),right-left,mix(c,d,w.x)-mix(a,b,w.x));
}
vec2 stateVelocity(vec2 p) { return fluidAt(p).xy; }
vec2 boundedVelocity(vec2 p) {
    vec2 v=velocityAt(p,false).xy;
    if (p.x<0.0 || p.x>1.0) v.x=-v.x;
    if (p.y<0.0 || p.y>1.0) v.y=-v.y;
    return v;
}
float curlAt(vec2 p) {
    return 0.5*(stateVelocity(p+stepX).y-stateVelocity(p-stepX).y
               -stateVelocity(p+stepY).x+stateVelocity(p-stepY).x);
}
vec2 pd(vec2 p) { return IMG_NORM_PIXEL(pressureField,fluidPixel(p)/pressureAtlas).xy; }
vec2 projectedVelocity(vec2 p) {
    vec2 v=boundedVelocity(p)-0.5*vec2(pd(p+stepX).x-pd(p-stepX).x,pd(p+stepY).x-pd(p-stepY).x);
    v*=min(1.0,350.0/max(length(v),0.001));
    if (p.x<stepX.x || p.x>1.0-stepX.x) v.x=0.0;
    if (p.y<stepY.y || p.y>1.0-stepY.y) v.y=0.0;
    return v;
}
float jacobi(vec2 p) {
    return 0.25*(pd(p-stepX).x+pd(p+stepX).x+pd(p-stepY).x+pd(p+stepY).x-pd(p).y);
}

float divergence(vec2 p) {
    return 0.5*(boundedVelocity(p+stepX).x-boundedVelocity(p-stepX).x
               +boundedVelocity(p+stepY).y-boundedVelocity(p-stepY).y);
}
float firstJacobi(vec2 p) {
    return 0.25*(0.83*(pd(p-stepX).x+pd(p+stepX).x+pd(p-stepY).x+pd(p+stepY).x)-divergence(p));
}

// Refine coarse to fine on the same filtered lattice. Refit exposure at each
// step and compare the final residual against the unwarped reference patch.
vec3 measuredFlow(vec2 uv, float dt, vec3 previous) {
    vec2 shift=vec2(0.0);
    float before=0.0, strength=0.0;
    float noise=max(0.0025,0.52*flowNoiseFloor);
    vec2 predict=previous.xy*(grid/flowUnits)*(nominalRate*dt);
    predict*=min(1.0,18.0/max(length(predict),0.001));
    int stages=min(4,int(RENDERSIZE.y));
    for (int level=0;level<stages;level++) {
        vec2 spacing=(level==2 ? 3.0 : 6.0)/grid;
        vec2 query=shift;
        if (level==1 && previous.z>0.18) {
            query=mix(shift,predict,0.68*smoothstep(0.18,0.64,previous.z));
        }
        float sp=0.0,sc=0.0,pp=0.0,cc=0.0,pc=0.0;
        vec2 sg=vec2(0.0),gp=vec2(0.0),gc=vec2(0.0);
        vec3 gg=vec3(0.0);
        int points=min(9,int(RENDERSIZE.x));
        for (int i=0;i<points;i++) {
            vec2 p=uv+vec2(float(i%3-1),float(i/3-1))*spacing;
            float c=velocityAt(p,false).x;
            vec3 old=velocityAt(p-query/grid,true).xyz;
            float l=old.x;
            vec2 g=old.yz;
            sp+=l; sc+=c; pp+=l*l; cc+=c*c; pc+=l*c;
            sg+=g; gp+=g*l; gc+=g*c;
            gg+=vec3(g.x*g.x,g.x*g.y,g.y*g.y);
        }
        pp=max(pp-sp*sp/9.0,0.000001);
        cc=max(0.0,cc-sc*sc/9.0);
        pc-=sp*sc/9.0;
        float gain=clamp(pc/pp,0.38,2.7);
        float error=max(0.0,cc-2.0*gain*pc+gain*gain*pp)/9.0;
        float detail=smoothstep(0.000012,0.00030,min(pp,cc));
        if (level==0) {
            before=error;
            if (before<=noise*noise || detail<0.015) return vec3(0.0);
        }
        if (level==stages-1) {
            vec2 past=uv-shift/grid;
            if (any(lessThan(past,vec2(0.0))) || any(greaterThan(past,vec2(1.0)))) return vec3(0.0);
            float improvement=1.0-error/max(before,0.000001);
            vec2 rate=shift*(flowUnits/grid)/max(nominalRate*dt,0.001);
            float speed=nominalRate*length(rate);
            float minSpeed=2.7+105.0*flowNoiseFloor;
            float confidence=smoothstep(0.13,0.60,improvement)
                *smoothstep(noise,noise*2.15,sqrt(before))
                *smoothstep(minSpeed,1.9*minSpeed,speed)*strength*detail;
            rate*=min(1.0,2.0/max(length(rate),0.0001));
            return vec3(rate*smoothstep(0.05,0.65,confidence),confidence);
        }
        if (level==1 && error>before) continue;
        gp-=sg*sp/9.0; gc-=sg*sc/9.0;
        gg-=vec3(sg.x*sg.x,sg.x*sg.y,sg.y*sg.y)/9.0;
        gg-=vec3(gp.x*gp.x,gp.x*gp.y,gp.y*gp.y)/pp;
        gg.x=max(gg.x,0.0); gg.z=max(gg.z,0.0);
        float eig=0.5*(gg.x+gg.z-length(vec2(gg.x-gg.z,2.0*gg.y)));
        float quality=smoothstep(0.000016,0.00026,eig);
        strength=max(strength,quality);
        gg.x+=0.00009; gg.z+=0.00009;
        vec2 rhs=(gc-gain*gp)/gain;
        vec2 d=vec2(gg.y*rhs.y-gg.z*rhs.x,gg.y*rhs.x-gg.x*rhs.y)/max(gg.x*gg.z-gg.y*gg.y,0.00000002);
        shift=query+d*min(1.0,(level==0 ? 8.0 : (level==1 ? 5.0 : 2.8))/max(length(d),0.0001))*quality;
    }
    return vec3(0.0);
}

vec3 stabilizeFlow(vec2 uv, vec3 info) {
    if (info.z>0.5) return vec3(0.0);
    vec3 last=motionVectorAt(uv);
    if (info.x<0.5) {
        float hold=clamp(1.3*lastCameraFrame().y+0.012,0.033,0.145);
        return info.y<=hold ? last : last*exp(-webcamTick()/0.061);
    }
    vec3 detected=measuredFlow(uv,info.y,last);
    float fast=smoothstep(0.12,0.67,detected.z);
    float tau=mix(0.057,0.018,fast);
    if (detected.z<0.035) tau=0.070;
    float blend=1.0-exp(-info.y/tau);
    // Weak sign reversals are usually tracking noise. Strong new motion
    // remains free to turn immediately.
    if (dot(detected.xy,last.xy)<0.0 && detected.z<0.44) {
        detected.xy*=smoothstep(0.1,0.44,detected.z);
        blend=min(blend,0.48);
    }
    return mix(last,detected,blend);
}

vec2 coherentFlow(vec2 p) {
    vec2 v=motionVectorAt(p).xy;
    float speed=length(v);
    float blur=clamp(flowBlur,0.0,5.0);
    bool hasCenter=speed>=0.008;
    if (!hasCenter && blur<=0.0) return vec2(0.0);
    vec2 blended=2.0*v;
    float support=0.0;
    float magnitudeSum=0.0;
    for (int y=-1;y<=1;y++) for (int x=-1;x<=1;x++) {
        if (x==0 && y==0) continue;
        vec2 at=p+vec2(float(x),float(y))/flowUnits;
        if (any(lessThan(at,vec2(0.0))) || any(greaterThan(at,vec2(1.0)))) continue;
        vec2 n=motionVectorAt(at).xy;
        float s=length(n);
        if (!hasCenter) {
            float w=smoothstep(0.06,0.24,s);
            blended+=n*w;
            magnitudeSum+=s*w;
            support+=w;
            continue;
        }
        float direction=dot(n,v)/max(s*speed,0.00001);
        float matchSpeed=smoothstep(0.12,0.60,min(speed,s)/max(speed,s));
        float w=matchSpeed*smoothstep(0.35,0.90,direction);
        support+=w;
        blended+=n*w;
    }
    if (!hasCenter) {
        // Fill small holes only when multiple neighboring tracks agree. Isolated noise stays dark.
        float consistency=length(blended)/max(magnitudeSum,0.0001);
        float fill=smoothstep(2.1,4.6,support)*smoothstep(0.72,0.94,consistency)*blur/(1.0+blur);
        return fill*blended/max(support,1.0);
    }
    float accepted=smoothstep(1.15,3.55,support);
    if (accepted<=0.0) return vec2(0.0);
    vec2 nearFlow=blended/(2.0+support);
    if (blur<=0.0) return nearFlow*accepted;
    float sigma=(0.8+0.65*blur);
    vec2 wide=2.0*nearFlow;
    float wideWeight=2.0;
    for (int i=0;i<4;i++) {
        vec2 axis=vec2(i<2 ? -1.0 : 1.0,i%2==0 ? -1.0 : 1.0);
        vec2 n=motionVectorAt(p+axis*sigma/flowUnits).xy;
        float s=length(n);
        float w=smoothstep(0.40,0.90,dot(n,v)/max(s*speed,0.00001));
        w*=smoothstep(0.10,0.48,min(s,speed)/max(s,speed));
        wide+=w*n;
        wideWeight+=w;
    }
    // The blurred vector, not just its visualization, feeds the fluid solver.
    return accepted*mix(nearFlow,wide/wideWeight,blur/(1.0+blur));
}

float particleHash(vec2 p) {
    vec3 q=fract(p.xyx*vec3(0.1031,0.1030,0.0973));
    q+=dot(q,q.yzx+33.33);
    return fract((q.x+q.y)*q.z);
}
vec2 particleId(vec2 tile, float slot) { return vec2(particleSlots*tile.x+slot,tile.y); }
vec2 particleAddress(vec2 id) { return (layerOrigin+id+0.5)/pressureAtlas; }
float particleSeed(float payload) { return floor(payload)-1.0; }
float particleAge(float payload) { return max(0.0,16.0*fract(payload)-1.0); }
float packParticle(float seed, float age) { return 1.0+seed+(1.0+age)/16.0; }
float particleLifetime(float seed) { return particleLife*mix(0.65,1.0,particleHash(vec2(seed,43.1))); }
float particleCount(vec2 tile) {
    return floor(birthSlots*clamp(particleDensity,0.0,1.0)+particleHash(tile+5.0));
}
vec3 readParticle(vec2 id) { return IMG_NORM_PIXEL(pressureField,particleAddress(id)).xyz; }
vec2 particleVelocity(vec2 p) {
    // Temporal midpoint of the completed fluid field and this frame's projected update.
    return mix(stateVelocity(p),projectedVelocity(p),0.60);
}

// First advect all live tracers with the current frame's partially projected velocity.
// Advancing at most one bin per axis bounds the next pass's search, not track lifetime.
vec4 advanceParticle(vec2 id, float dt, float ageDt) {
    vec3 old=readParticle(id);
    if (old.z<1.0) return vec4(0.0,0.0,0.0,1.0);
    float seed=particleSeed(old.z), life=particleLifetime(seed);
    float age=particleAge(old.z)+ageDt;
    if (age>=life) return vec4(0.0,0.0,0.0,1.0);
    vec2 halfStep=old.xy+0.5*dt*particleVelocity(old.xy)/grid;
    vec2 step=dt*particleVelocity(halfStep)/grid;
    vec2 crossing=abs(step)*particleTiles;
    step*=min(1.0,0.94/max(max(crossing.x,crossing.y),0.0001));
    vec2 wall=0.25/particleLayer;
    vec2 p=clamp(old.xy+step,wall,1.0-wall);
    return vec4(p,packParticle(seed,age),1.0);
}

// Regroup the advected points into their new spatial bins without altering age or seed.
// Two extra slots above each bin's birth capacity let arrivals pass already occupied bins.
vec4 regroupParticle(vec2 id) {
    vec2 tile=vec2(floor(id.x/particleSlots),id.y);
    int rank=int(mod(id.x,particleSlots));
    int seen=0;
    for (int j=0;j<9;j++) {
        int k=j==0 ? 4 : (j<=4 ? j-1 : j);
        vec2 from=tile+vec2(float(k%3-1),float(k/3-1));
        if (any(lessThan(from,vec2(0.0))) || any(greaterThanEqual(from,particleTiles))) continue;
        for (int i=0;i<8;i++) {
            vec3 state=readParticle(particleId(from,float(i)));
            if (state.z<1.0 || any(notEqual(floor(state.xy*particleTiles),tile))) continue;
            if (seen==rank) return vec4(state,1.0);
            seen++;
        }
    }
    if (float(rank)>=particleCount(tile)) return vec4(0.0,0.0,0.0,1.0);
    float frame=mod(float(FRAMEINDEX),8192.0);
    vec2 key=id+vec2(frame*0.193,frame*0.713);
    vec2 jitter=vec2(particleHash(key+13.8),particleHash(key+67.4))-0.5;
    vec2 p=(tile+0.5+jitter*0.96)/particleTiles;
    // Fluid velocity can carry existing particles, but it can never create new ones.
    if (flowGain<=0.0 || motionDrive(flowAt(p))<0.20 || length(projectedVelocity(p))<3.0) {
        return vec4(0.0,0.0,0.0,1.0);
    }
    float seed=floor(256.0*particleHash(key+93.1));
    return vec4(p,packParticle(seed,0.001),1.0);
}

vec2 tracerAddress(vec2 id) {
    vec2 pixel=tracerOrigin+vec2(mod(id.x,128.0),4.0*id.y+floor(id.x/128.0));
    return (pixel+0.5)/pressureAtlas;
}
vec3 readTracer(vec2 id) { return IMG_NORM_PIXEL(pressureField,tracerAddress(id)).xyz; }
vec4 advanceTracer(vec2 id, float dt) {
    vec3 tracer=readTracer(id);
    if (IMG_NORM_PIXEL(pressureField,(tracerMarker+0.5)/pressureAtlas).r<0.5) {
        float slot=mod(id.x,particleSlots);
        if (slot>=2.0) return vec4(0.0,0.0,0.0,1.0);
        vec2 tile=vec2(floor(id.x/particleSlots),id.y);
        vec2 jitter=vec2(particleHash(id+129.2),particleHash(id+357.3))-0.5;
        float identity=1.0+2.0*(tile.x+particleTiles.x*tile.y)+slot;
        tracer=vec3((tile+0.5+0.96*jitter)/particleTiles,identity);
    }
    if (tracer.z<0.5) return vec4(0.0,0.0,0.0,1.0);
    vec2 halfStep=tracer.xy+0.5*dt*stateVelocity(tracer.xy)/grid;
    vec2 step=dt*stateVelocity(halfStep)/grid;
    vec2 crossing=abs(step)*particleTiles;
    step*=min(1.0,0.94/max(max(crossing.x,crossing.y),0.0001));
    vec2 wall=0.25/particleLayer;
    return vec4(clamp(tracer.xy+step,wall,1.0-wall),tracer.z,1.0);
}

bool wantsBin(vec3 tracer, vec2 tile, vec2 axis) {
    return tracer.z>=0.5 && floor(dot(tracer.xy*particleTiles,axis))==dot(tile,axis);
}
vec4 placeTracer(vec3 tracer, vec2 tile, vec2 axis) {
    if (tracer.z<0.5) return vec4(0.0,0.0,0.0,1.0);
    float edge=dot(tile,axis), position=dot(tracer.xy*particleTiles,axis);
    tracer.xy+=(clamp(position,edge+0.001,edge+0.999)-position)*axis/particleTiles;
    return vec4(tracer,1.0);
}

// Disjoint bin pairs exchange positions along one axis. A full destination defers
// excess arrivals at the shared boundary, so no particle can be lost to overflow.
vec4 exchangeTracers(vec2 id, bool horizontal) {
    vec2 tile=vec2(floor(id.x/particleSlots),id.y);
    vec2 axis=horizontal ? vec2(1.0,0.0) : vec2(0.0,1.0);
    float phase=mod(float(FRAMEINDEX),2.0);
    if (!horizontal) phase=1.0-phase;
    vec2 peer=tile+(mod(dot(tile,axis),2.0)==phase ? axis : -axis);
    if (any(lessThan(peer,vec2(0.0))) || any(greaterThanEqual(peer,particleTiles))) return placeTracer(readTracer(id),tile,axis);
    int own=0, other=0, leaving=0, arriving=0;
    for (int i=0;i<8;i++) {
        vec3 a=readTracer(particleId(tile,float(i))), b=readTracer(particleId(peer,float(i)));
        if (a.z<0.5 && b.z<0.5) break;
        if (a.z>=0.5) own++;
        if (b.z>=0.5) other++;
        if (wantsBin(a,peer,axis)) leaving++;
        if (wantsBin(b,tile,axis)) arriving++;
    }
    if (leaving+arriving==0) return placeTracer(readTracer(id),tile,axis);
    int swaps=min(leaving,arriving);
    int send=swaps+min(leaving-swaps,8-other);
    int receive=swaps+min(arriving-swaps,8-own);
    int rank=int(mod(id.x,particleSlots));
    if (rank>=own-send+receive) return vec4(0.0,0.0,0.0,1.0);
    if (rank<own-send) {
        for (int i=0;i<own;i++) {
            vec3 a=readTracer(particleId(tile,float(i)));
            if (send>0 && wantsBin(a,peer,axis)) { send--; continue; }
            if (rank==0) return placeTracer(a,tile,axis);
            rank--;
        }
    } else {
        rank-=own-send;
        for (int i=0;i<other;i++) {
            vec3 b=readTracer(particleId(peer,float(i)));
            if (!wantsBin(b,tile,axis)) continue;
            if (rank==0) return placeTracer(b,tile,axis);
            rank--;
        }
    }
    return vec4(0.0,0.0,0.0,1.0);
}

vec3 rasterParticles(vec2 p, bool bloom, bool persistent) {
    float radius=clamp(persistent ? tracerSize : particleSize,2.0,16.0)*(0.5*432.0/1080.0);
    float bloomRadius=(persistent ? tracerBloomRadius : particleBloomRadius)*(432.0/1080.0);
    float streaks=clamp(persistent ? tracerStretch : particleStretch,0.0,12.0);
    float glow=persistent ? tracerGlow : particleGlow;
    float visibleTracers=clamp(tracerDensity,0.0,1.0)*tracerTotal;
    float largest=1.15*radius;
    float reach=bloom ? bloomRadius : max(largest+0.55,largest*1.55+0.40)*(1.0+0.45*streaks);
    float reachInTiles=reach/tilePixels;
    int span=min(4,int(floor(reachInTiles+1.0)));
    vec2 tilePosition=p*particleTiles;
    vec2 tile=floor(tilePosition);
    float sensitivity=max(0.0,persistent ? tracerSpeedSensitivity : particleSpeedSensitivity);
    vec2 emission=vec2(0.0);
    for (int y=-span;y<=span;y++) for (int x=-span;x<=span;x++) {
        vec2 home=tile+vec2(float(x),float(y));
        if (any(lessThan(home,vec2(0.0))) || any(greaterThanEqual(home,particleTiles))) continue;
        vec2 nearest=max(abs(tilePosition-(home+0.5))-0.5,0.0);
        if (dot(nearest,nearest)>reachInTiles*reachInTiles) continue;
        for (int i=0;i<8;i++) {
            vec2 id=particleId(home,float(i));
            vec3 state=persistent ? readTracer(id) : readParticle(id);
            if (state.z<1.0) {
                if (persistent) break;
                continue;
            }
            // Density masks stable IDs in the render only. Hidden tracers keep moving.
            if (persistent && mod((state.z-1.0)*1801.0,tracerTotal)>=visibleTracers) continue;
            vec2 delta=(p-state.xy)*particleLayer;
            float r2=dot(delta,delta);
            if (r2>reach*reach) continue;
            float seed=persistent ? state.z : particleSeed(state.z);
            float r0=radius*mix(0.65,1.15,particleHash(vec2(seed,11.7)));
            float fade=1.0;
            if (!persistent) {
                float age=particleAge(state.z)/particleLifetime(seed);
                fade=smoothstep(0.0,0.055,age)*(1.0-smoothstep(0.64,1.0,age));
            }
            vec2 v=vec2(0.0);
            if (sensitivity>0.0 || (!bloom && streaks>0.0)) v=stateVelocity(state.xy)*(particleLayer/grid);
            float speed=length(v);
            vec2 weight=vec2(1.0,smoothstep(0.0,100.0,speed*sensitivity));
            if (bloom) {
                // Convolve each live spark with a broad Gaussian-like kernel, in the same frame.
                float d=r2/(bloomRadius*bloomRadius);
                float energy=min(0.55,3.8*r0*r0/(bloomRadius*bloomRadius));
                emission+=weight*(fade*energy*exp2(-4.3*d)*(1.0-smoothstep(0.52,1.0,d)));
                continue;
            }
            if (streaks>0.0) {
                vec2 axis=v/max(speed,0.001);
                float stretch=1.0+0.45*streaks*smoothstep(8.0,115.0,speed);
                delta-=axis*dot(delta,axis)*(1.0-1.0/stretch);
            }
            float r=length(delta);
            float dotMask=1.0-smoothstep(r0-0.55,r0+0.55,r);
            float halo=(1.0-smoothstep(r0*0.70,r0*1.55+0.40,r))*0.56*min(1.0,glow);
            emission+=weight*(max(dotMask,halo)*fade);
        }
    }
    vec4 slowColor=persistent ? tracerColor : particleColor;
    vec4 fastColor=persistent ? tracerSpeedColor : particleSpeedColor;
    float opacity=persistent ? tracerOpacity : particleOpacity;
    float slow=max(0.0,emission.x-emission.y);
    vec3 light=slow*slowColor.rgb*slowColor.a+emission.y*fastColor.rgb*fastColor.a;
    return light*opacity*(bloom ? 1.5*glow : 1.0);
}

vec3 rasterParticleLayers(vec2 p, bool bloom) {
    vec3 light=vec3(0.0);
    bool spawned=particleDensity>0.0 && particleOpacity*max(particleColor.a,particleSpeedColor.a)>0.0 && (!bloom || particleGlow>0.0);
    bool permanent=tracerDensity>0.0 && tracerOpacity*max(tracerColor.a,tracerSpeedColor.a)>0.0 && (!bloom || tracerGlow>0.0);
    int start=spawned ? 0 : 1, end=permanent ? 2 : 1;
    for (int layer=start;layer<end;layer++) light+=rasterParticles(p,bloom,layer==1);
    return light;
}

void main() {
    vec2 uv=isf_FragNormCoord;
    float dt=clamp(TIMEDELTA,0.006,0.05);
    float ageDt=clamp(TIMEDELTA,0.006,0.25);
    if (PASSINDEX==0) {
        vec2 pixel=floor(uv*velocityAtlas);
        if (pixel.x>=grid.x) {
            gl_FragColor=vec4(pixel.y==0.0 ? observeCamera() : vec3(0.0),1.0);
            return;
        }
        vec2 p=(vec2(pixel.x,mod(pixel.y,grid.y))+0.5)/grid;
        if (pixel.y<grid.y) {
            float fine=liveFine(p);
            gl_FragColor=vec4(fine,0.0,0.0,1.0);
        } else {
            vec2 dx=1.5*stepX, dy=1.5*stepY;
            float l=historyAt(p).x;
            vec2 grad=vec2(historyAt(p+dx).x-historyAt(p-dx).x,historyAt(p+dy).x-historyAt(p-dy).x)/3.0;
            gl_FragColor=vec4(l,grad,1.0);
        }
    } else if (PASSINDEX==1) {
        vec2 pixel=floor(uv*motionAtlas);
        if (pixel.y<grid.y) {
            vec2 l=velocityAt((pixel+0.5)/grid,false).xy;
            gl_FragColor=vec4(l,0.0,1.0);
        } else if (pixel.y>=motionAtlas.y-1.0) {
            vec3 info=cameraFrame(), last=lastCameraFrame();
            float interval=info.x>0.5 ? (info.z>0.5 ? 1.0/30.0 : mix(last.y,info.y,0.54)) : last.y;
            float age=info.x>0.5 ? 0.0 : min(0.5,last.x+webcamTick());
            gl_FragColor=vec4(age,interval,sourceMode(),1.0);
        } else if (pixel.x<flowUnits.x) {
            vec2 p=(pixel-vectorOrigin+0.5)/flowUnits;
            gl_FragColor=vec4(stabilizeFlow(p,cameraFrame()),1.0);
        } else {
            gl_FragColor=vec4(0.0,0.0,0.0,1.0);
        }
    } else if (PASSINDEX==2) {
        vec2 pixel=floor(uv*velocityAtlas);
        if (pixel.x>=grid.x) {
            gl_FragColor=vec4(0.0,0.0,0.0,1.0);
            return;
        }
        uv=(vec2(pixel.x,mod(pixel.y,grid.y))+0.5)/grid;
        vec2 flow=coherentFlow(uv);
        vec2 oldVelocity=stateVelocity(uv);
        vec2 back=uv-oldVelocity*dt/grid;
        float freshWake=motionDrive(flow);
        float freshStamp=freshWake>0.15 ? wakeWindow-0.09*(1.0-freshWake) : 0.0;
        float wake=max(freshStamp,max(historyWake(uv),historyWake(back))-ageDt);
        wake=max(0.0,wake);
        if (pixel.y>=grid.y) {
            // Advection can transfer a wake, but its peak always decays without measured motion.
            gl_FragColor=vec4(flow,wake,1.0);
            return;
        }
        float energy=1.0-smoothstep(0.10,0.42,wakeWindow-wake);
        // Drag sets momentum independently. Longer fluid life also eases the idle damping.
        float drag=0.10+fluidDrag+0.45*(1.0-energy)/max(trail,0.2);
        vec2 v=stateVelocity(back)*exp(-drag*dt);
        float curl=curlAt(uv);
        vec2 g=vec2(abs(curlAt(uv+stepX))-abs(curlAt(uv-stepX)),abs(curlAt(uv+stepY))-abs(curlAt(uv-stepY)));
        v+=energy*swirl*dt*curl*vec2(g.y,-g.x)/(length(g)+0.001);
        float w=smoothstep(0.045,0.75,length(flow));
        vec2 drive=flow*(grid/flowUnits)*nominalRate*flowGain;
        v=mix(v,drive,w*(1.0-exp(-13.0*dt))*min(flowGain,1.0));
        v*=min(1.0,350.0/max(length(v),0.001));
        if (uv.x<stepX.x || uv.x>1.0-stepX.x) v.x=0.0;
        if (uv.y<stepY.y || uv.y>1.0-stepY.y) v.y=0.0;
        gl_FragColor=vec4(v,0.0,1.0);
    } else if (PASSINDEX<=5) {
        vec2 pixel=floor(uv*pressureAtlas);
        if (pixel.y>=grid.y) {
            vec2 id=pixel-layerOrigin;
            if (particleDensity<=0.0 || id.y>=particleTiles.y) gl_FragColor=vec4(0.0,0.0,0.0,1.0);
            else if (PASSINDEX==4) gl_FragColor=advanceParticle(id,dt,ageDt);
            else if (PASSINDEX==5) gl_FragColor=regroupParticle(id);
            else gl_FragColor=IMG_NORM_PIXEL(pressureField,particleAddress(id));
            return;
        }
        if (pixel.x>=grid.x) {
            vec2 address=pixel-tracerOrigin;
            if (address.y>=0.0 && address.y<4.0*particleTiles.y) {
                vec2 id=vec2(address.x+128.0*mod(address.y,4.0),floor(address.y/4.0));
                if (PASSINDEX==3) gl_FragColor=advanceTracer(id,dt);
                else gl_FragColor=exchangeTracers(id,PASSINDEX==4);
            } else {
                gl_FragColor=vec4(all(equal(pixel,tracerMarker)) ? 1.0 : 0.0,0.0,0.0,1.0);
            }
            return;
        }
        uv=(pixel+0.5)/grid;
        // Preserve six Jacobi iterations by folding initialization into the first pair.
        vec2 lo=0.5/grid, hi=1.0-lo;
        if (PASSINDEX==3) {
            float div=divergence(uv);
            float p=0.25*(firstJacobi(clamp(uv-stepX,lo,hi))+firstJacobi(clamp(uv+stepX,lo,hi))
                         +firstJacobi(clamp(uv-stepY,lo,hi))+firstJacobi(clamp(uv+stepY,lo,hi))-div);
            gl_FragColor=vec4(p,div,0.0,1.0);
        } else {
            float div=pd(uv).y;
            float p=0.25*(jacobi(clamp(uv-stepX,lo,hi))+jacobi(clamp(uv+stepX,lo,hi))
                         +jacobi(clamp(uv-stepY,lo,hi))+jacobi(clamp(uv+stepY,lo,hi))-div);
            gl_FragColor=vec4(p,div,PASSINDEX==5 ? wakeAt(uv) : 0.0,1.0);
        }
    } else if (PASSINDEX==6) {
        vec2 pixel=floor(uv*fluidAtlas);
        if (pixel.y>=grid.y || pixel.x>=grid.x) {
            bool bloom=pixel.y<grid.y;
            vec2 local=pixel-(bloom ? bloomOrigin : layerOrigin);
            vec2 extent=bloom ? bloomGrid : particleLayer;
            vec3 light=vec3(0.0);
            if ((displayMode==0 || displayMode==3) && all(lessThan(local,extent))) {
                light=rasterParticleLayers((local+0.5)/extent,bloom);
            }
            gl_FragColor=vec4(light,1.0);
            return;
        }
        uv=(pixel+0.5)/grid;
        vec2 v=projectedVelocity(uv);
        vec4 field=velocityAt(uv,true);
        float quiet=max(0.0,wakeWindow-field.z);
        float decay=mix(0.85,2.9,smoothstep(0.10,0.28,quiet))/max(trail,0.2);
        float ink=fluidAt(uv-v*dt/grid).b*exp(-ageDt*decay);
        float motion=smoothstep(0.055,0.85,length(field.xy))*(1.0-smoothstep(0.12,0.31,quiet));
        ink+=dt*8.0*inkGain*motion*(0.32+0.68*historyAt(uv).x);
        gl_FragColor=vec4(v,min(ink,10.0),1.0);
    } else {
        if (displayMode==1) { gl_FragColor=vec4(sourceColor(uv),1.0); return; }
        if (displayMode==2) {
            vec2 v=flowAt(uv);
            float angle=atan(v.y,v.x+0.00001);
            vec3 hue=0.5+0.5*cos(angle+vec3(0.0,2.0944,4.1888));
            float speed=length(v);
            gl_FragColor=vec4(hue*smoothstep(0.035,0.32,speed)*(1.0-exp(-0.9*speed)),1.0);
            return;
        }
        vec3 base=vec3(0.0);
        if (displayMode!=3) {
            vec3 sampleInk=displayInk(uv);
            float d=sampleInk.x, dx=sampleInk.y, dy=sampleInk.z;
            vec3 hue=mix(vec3(0.025,0.50,0.84),vec3(0.91,0.075,0.31),smoothstep(0.18,0.84,uv.x+0.10*sin(7.0*uv.y-2.0*d)));
            float dye=0.80*d+1.25*max(0.0,-dx+dy);
            float highlights=0.20*d*d;
            vec3 ink=hue*dye+vec3(0.80,0.93,1.0)*highlights;
            base=1.0-exp(-ink);
            if (sourceOpacity>0.0) {
                vec4 backdrop=sourceSample(uv);
                base+=backdrop.rgb*(backdrop.a*sourceOpacity)*exp(-dye-highlights);
            }
        }
        if (particleDensity>0.0 || tracerDensity>0.0) {
            vec2 p=layerOrigin+clamp(uv*particleLayer,vec2(0.5),particleLayer-0.5);
            base+=IMG_NORM_PIXEL(fluidState,p/fluidAtlas).rgb;
            if (particleGlow>0.0 || tracerGlow>0.0) {
                vec2 at=bloomOrigin+clamp(uv*bloomGrid,vec2(0.5),bloomGrid-0.5);
                base+=IMG_NORM_PIXEL(fluidState,at/fluidAtlas).rgb;
            }
        }
        gl_FragColor=vec4(base,1.0);
    }
}
