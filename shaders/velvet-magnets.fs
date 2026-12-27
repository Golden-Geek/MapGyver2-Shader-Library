/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Velvet Magnets",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Drag one magnetic pole and watch fine luminous field lines bend and weave around the pair.",
  "INPUTS":[
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.32,0.59],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"anchor","LABEL":"Interaction/Second Pole","TYPE":"point2D","DEFAULT":[0.67,0.45],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"lines","LABEL":"Field/Line Count","TYPE":"long","DEFAULT":28,"MIN":6,"MAX":75},
    {"NAME":"width","LABEL":"Field/Thread Width","TYPE":"float","DEFAULT":0.16,"MIN":0.035,"MAX":0.39},
    {"NAME":"shimmer","LABEL":"Field/Shimmer","TYPE":"float","DEFAULT":0.63,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.52,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.56,"MIN":0,"MAX":6.283185},
    {"NAME":"poleA","LABEL":"Colors/Moving Pole","TYPE":"color","DEFAULT":[1,0.27,0.16,1]},
    {"NAME":"poleB","LABEL":"Colors/Second Pole","TYPE":"color","DEFAULT":[0.22,0.54,1,1]},
    {"NAME":"ground","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.026,0.014,0.077,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    const float TAU = 6.28318530718;
    vec2 uv = isf_FragNormCoord;
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 a = (uv - pointerPosition) * aspect;
    vec2 b = (uv - anchor) * aspect;
    float rA = max(length(a), 0.001);
    float rB = max(length(b), 0.001);
    float t = TIME * speed + phase;
    float stream = atan(a.y, a.x + 0.000001) - atan(b.y, b.x + 0.000001);
    float grid = float(lines) * stream / TAU;
    float aa = clamp(float(lines) * length(vec2(-a.y,a.x)/(rA*rA) - vec2(-b.y,b.x)/(rB*rB))
                     / (TAU * RENDERSIZE.y), 0.001, 0.45);
    float position = abs(fract(grid + 0.5) - 0.5);
    float thread = 1.0 - smoothstep(width * 0.5 - aa, width * 0.5 + aa, position);
    float fine = 1.0 - smoothstep(0.025 - aa, 0.025 + aa, abs(fract(grid + 0.23) - 0.5));
    float intensity = (0.72 * thread + 0.19 * fine) * (1.0 - smoothstep(0.13,0.45,aa));
    float potential = log(rA / rB);
    float pulse = 0.42 + 0.58 * pow(0.5 + 0.5 * sin(6.6 * potential - 2.9 * t + 2.0 * sin(stream * 3.0)), 4.0);
    vec3 palette = mix(poleA.rgb, poleB.rgb, smoothstep(-1.3,1.3,potential));
    float atmosphere = exp(-1.65 * (rA + rB));
    vec3 rgb = ground.rgb * (0.64 + 0.4 * uv.y) + palette * (0.21 * atmosphere + intensity * mix(1.0,pulse,shimmer));
    rgb += poleA.rgb * 0.72 * exp(-410.0 * dot(a,a)) + poleB.rgb * 0.72 * exp(-410.0 * dot(b,b));
    gl_FragColor = vec4(clamp(rgb,0.0,1.0),1.0);
}
