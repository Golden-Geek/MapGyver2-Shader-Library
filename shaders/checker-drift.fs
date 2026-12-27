/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Checker Drift",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Rotating checker tiles with independent gaps and scroll. Useful for geometric fills and alpha masks.",
  "INPUTS": [
    {"NAME":"density","LABEL":"Pattern/Density","TYPE":"float","DEFAULT":8,"MIN":1,"MAX":64},
    {"NAME":"angle","LABEL":"Pattern/Angle","TYPE":"float","DEFAULT":12,"MIN":-180,"MAX":180},
    {"NAME":"gap","LABEL":"Pattern/Gap","TYPE":"float","DEFAULT":0.1,"MIN":0,"MAX":0.7},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.25,"MIN":-3,"MAX":3},
    {"NAME":"tileA","LABEL":"Colors/Tile A","TYPE":"color","DEFAULT":[0.08,0.35,0.92,1]},
    {"NAME":"tileB","LABEL":"Colors/Tile B","TYPE":"color","DEFAULT":[0.84,0.96,1,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.013,0.022,0.05,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float a = radians(angle + 25.0 * (pointerPosition.y - 0.5));
    p = mat2(cos(a), sin(a), -sin(a), cos(a)) * p * density + TIME * speed * vec2(1.0, 0.53);
    vec2 f = abs(fract(p) - 0.5);
    float distanceToEdge = 0.5 - max(f.x, f.y);
    float antialias = density / RENDERSIZE.y;
    vec2 cell = floor(p);
    vec4 tile = mix(tileA, tileB, mod(cell.x + cell.y, 2.0));
    gl_FragColor = mix(background, tile, smoothstep(gap * 0.5, gap * 0.5 + antialias, distanceToEdge));
}
