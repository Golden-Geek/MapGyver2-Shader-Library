/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Ripple Glass",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"Drag a radiant disturbance across liquid glass. Its ripples cross a second wave source to make shifting caustics.",
  "INPUTS":[
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.39,0.52],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"anchor","LABEL":"Interaction/Second Source","TYPE":"point2D","DEFAULT":[0.72,0.39],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"interference","LABEL":"Water/Interference","TYPE":"float","DEFAULT":0.54,"MIN":0,"MAX":1},
    {"NAME":"spacing","LABEL":"Water/Wavelength","TYPE":"float","DEFAULT":0.12,"MIN":0.038,"MAX":0.35},
    {"NAME":"warp","LABEL":"Water/Refraction","TYPE":"float","DEFAULT":0.39,"MIN":0,"MAX":1},
    {"NAME":"decay","LABEL":"Water/Falloff","TYPE":"float","DEFAULT":1.24,"MIN":0.3,"MAX":5},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.64,"MIN":-2.5,"MAX":2.5},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.62,"MIN":0,"MAX":6.283185},
    {"NAME":"depthTint","LABEL":"Colors/Glass","TYPE":"color","DEFAULT":[0.018,0.085,0.17,1]},
    {"NAME":"rippleTint","LABEL":"Colors/Ripples","TYPE":"color","DEFAULT":[0.20,0.91,0.76,1]},
    {"NAME":"glintTint","LABEL":"Colors/Glints","TYPE":"color","DEFAULT":[1,0.64,0.26,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;

vec3 wave(vec2 delta, float pitch, float travel) {
    float r = sqrt(dot(delta, delta) + 0.0004);
    float phaseLine = r * pitch - travel;
    float loss = exp(-decay * r) / sqrt(1.0 + 4.5 * r);
    float h = loss * cos(phaseLine);
    return vec3(h, -loss * sin(phaseLine) * delta / r);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 p = uv * aspect;
    float t = TIME * speed + phase;
    float pitch = TAU / spacing;
    vec2 v = p - pointerPosition * aspect;
    vec2 w = p - anchor * aspect;
    vec3 first = wave(v, pitch, 3.7 * t);
    vec3 second = wave(w, pitch * 1.24, 4.35 * t + 0.7);
    vec3 field = first + interference * second;
    vec2 refracted = p + warp * 0.085 * field.yz;
    vec3 curved = wave(refracted - pointerPosition * aspect, pitch, 3.7 * t)
                  + interference * wave(refracted - anchor * aspect, pitch * 1.24, 4.35 * t + 0.7);
    float line = pow(0.5 + 0.5 * cos(7.0 * curved.x + 2.4 * curved.y), 7.0);
    float strength = clamp(0.26 * abs(curved.x) + 0.83 * length(curved.yz), 0.0, 1.0);
    float shine = pow(clamp(0.45 + 0.95 * dot(curved.yz, vec2(-0.72, 0.68)), 0.0, 1.0), 5.0);
    float rim = pow(0.5 + 0.5 * cos(0.44 * pitch * length(v) - 1.7 * t), 8.0) * exp(-2.2 * length(v));
    vec3 rgb = depthTint.rgb * (0.76 + 0.28 * uv.y)
               + rippleTint.rgb * (0.67 * line * strength + 0.22 * rim)
               + glintTint.rgb * (0.48 * shine * strength + 0.60 * exp(-170.0 * dot(v, v)));
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), 1.0);
}
