/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Caustic Weave",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Interwoven moving highlights with separate glow and filament controls.",
  "INPUTS": [
    {"NAME":"scale","LABEL":"Pattern/Scale","TYPE":"float","DEFAULT":6,"MIN":0.5,"MAX":20},
    {"NAME":"refraction","LABEL":"Pattern/Bend","TYPE":"float","DEFAULT":0.7,"MIN":0,"MAX":1.8},
    {"NAME":"sharpness","LABEL":"Pattern/Filament Sharpness","TYPE":"float","DEFAULT":4,"MIN":1,"MAX":12},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.65,"MIN":-3,"MAX":3},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.66,0.97,1,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.007,0.06,0.12,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * scale;
    float t = TIME * speed;
    vec2 q = p + refraction * vec2(sin(p.y * 1.7 + t), cos(p.x * 1.43 - 0.82 * t));
    float left = sin(q.x * 2.23 + q.y * 1.2 - t);
    float right = sin(q.y * 2.92 - q.x * 0.94 + t * 1.25);
    float ridge = 1.0 - abs(left * right);
    float light = 0.36 * pow(max(ridge, 0.0), sharpness) + 0.64 * pow(max(ridge, 0.0), 2.7 * sharpness);
    gl_FragColor = mix(background, foreground, light);
}
