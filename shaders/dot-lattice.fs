/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Dot Lattice",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "A grid of round dots with a size wave traveling diagonally across the lattice.",
  "INPUTS": [
    {"NAME":"density","LABEL":"Pattern/Density","TYPE":"float","DEFAULT":17,"MIN":1,"MAX":64},
    {"NAME":"radius","LABEL":"Pattern/Radius","TYPE":"float","DEFAULT":0.29,"MIN":0.04,"MAX":0.48},
    {"NAME":"pulse","LABEL":"Motion/Pulse Depth","TYPE":"float","DEFAULT":0.65,"MIN":0,"MAX":1},
    {"NAME":"origin","LABEL":"Pattern/Origin","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.45,"MIN":-3,"MAX":3},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[1,0.5,0.14,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.013,0.022,0.05,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
void main() {
    vec2 p = (isf_FragNormCoord - origin - (pointerPosition - 0.5)) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * density;
    vec2 cell = floor(p);
    float wave = 0.5 + 0.5 * cos(TAU * (0.08 * (cell.x + cell.y) - speed * TIME + 0.48 * (pointerPosition.y - 0.5)));
    float r = radius * mix(1.0, mix(0.22, 1.0, wave), pulse);
    float antialias = density / RENDERSIZE.y;
    float mask = 1.0 - smoothstep(r - antialias, r + antialias, length(fract(p) - 0.5));
    gl_FragColor = mix(background, foreground, mask);
}
