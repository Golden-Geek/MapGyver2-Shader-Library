/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Alignment Grid",
  "CATEGORIES": ["Calibration"],
  "DESCRIPTION": "Square grid with alternating cells, center crosshair and image border for projector alignment.",
  "INPUTS": [
    {"NAME":"rows","LABEL":"Grid/Rows","TYPE":"long","DEFAULT":10,"MIN":2},
    {"NAME":"linePixels","LABEL":"Grid/Line Width (px)","TYPE":"float","DEFAULT":2,"MIN":1,"MAX":12},
    {"NAME":"crosshair","LABEL":"Guides/Center Crosshair","TYPE":"bool","DEFAULT":true},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.13,0.87,0.7,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.013,0.022,0.05,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 pixels = uv * RENDERSIZE;
    float cellPixels = RENDERSIZE.y / float(rows);
    vec2 cell = (pixels - pointerPosition * RENDERSIZE) / cellPixels;
    vec2 delta = abs(fract(cell + 0.5) - 0.5) * cellPixels;
    float grid = 1.0 - smoothstep(linePixels * 0.5, linePixels * 0.5 + 1.0, min(delta.x, delta.y));
    vec2 edge = min(pixels, RENDERSIZE - pixels);
    float border = 1.0 - smoothstep(linePixels, linePixels + 1.0, min(edge.x, edge.y));
    float checker = mix(0.5, mod(floor(cell.x) + floor(cell.y), 2.0), smoothstep(0.9, 2.5, cellPixels));
    vec4 ink = mix(background, foreground, 0.08 * checker + 0.55 * grid);
    vec2 center = abs(pixels - pointerPosition * RENDERSIZE);
    float centerLine = crosshair ? 1.0 - smoothstep(linePixels, linePixels + 1.0, min(center.x, center.y)) : 0.0;
    gl_FragColor = mix(ink, foreground, max(centerLine, border));
}
