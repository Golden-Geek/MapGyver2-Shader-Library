/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Prism Tiles",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "A faceted triangular mosaic whose two accent colors cycle independently from tile to tile.",
  "INPUTS": [
    {"NAME":"density","LABEL":"Pattern/Density","TYPE":"float","DEFAULT":9,"MIN":1,"MAX":64},
    {"NAME":"grout","LABEL":"Pattern/Seam Width","TYPE":"float","DEFAULT":0.055,"MIN":0,"MAX":0.3},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.2,"MIN":-3,"MAX":3},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.08,0.35,0.92,1]},
    {"NAME":"accent","LABEL":"Colors/Accent","TYPE":"color","DEFAULT":[1,0.5,0.14,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.013,0.022,0.05,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * density;
    p = vec2(p.x - 0.57735027 * p.y, 1.15470054 * p.y);
    vec2 cell = floor(p);
    vec2 q = fract(p);
    float facet = step(1.0, q.x + q.y);
    vec2 bary = mix(q, 1.0 - q, facet);
    float edge = min(min(bary.x, bary.y), 1.0 - bary.x - bary.y);
    float tone = 0.5 + 0.5 * cos(TAU * (0.29 * cell.x + 0.37 * cell.y + 0.23 * facet + speed * TIME + 0.45 * (pointerPosition.y - 0.5)));
    vec4 ink = mix(foreground, accent, smoothstep(0.12, 0.94, tone));
    gl_FragColor = mix(background, ink, smoothstep(grout, grout + density / RENDERSIZE.y, edge));
}
