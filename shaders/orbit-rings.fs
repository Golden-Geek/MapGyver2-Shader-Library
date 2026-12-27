/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Orbit Rings",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Expanding or contracting concentric bands with a positionable center and soft edges.",
  "INPUTS": [
    {"NAME":"density","LABEL":"Pattern/Density","TYPE":"float","DEFAULT":18,"MIN":1,"MAX":64},
    {"NAME":"width","LABEL":"Pattern/Ring Width","TYPE":"float","DEFAULT":0.22,"MIN":0.02,"MAX":0.9},
    {"NAME":"center","LABEL":"Pattern/Center","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"fade","LABEL":"Pattern/Edge Fade","TYPE":"float","DEFAULT":0.38,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.65,"MIN":-3,"MAX":3},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.08,0.35,0.92,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.013,0.022,0.05,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 p = (isf_FragNormCoord - center - (pointerPosition - 0.5)) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float r = length(p);
    float phase = abs(fract(density * r - speed * TIME) - 0.5);
    float antialias = density / RENDERSIZE.y;
    float band = 1.0 - smoothstep(width * 0.5 - antialias, width * 0.5 + antialias, phase);
    float falloff = mix(1.0, 1.0 - smoothstep(0.12, 0.8, r), fade);
    gl_FragColor = mix(background, foreground, band * falloff);
}
