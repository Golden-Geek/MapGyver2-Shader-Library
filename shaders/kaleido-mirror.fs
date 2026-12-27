/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Kaleido Mirror",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "One texture. Fold media into rotating mirrored wedges with a movable origin and zoom.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"wedges","LABEL":"Mirror/Wedges","TYPE":"long","DEFAULT":7,"MIN":2,"MAX":24},
    {"NAME":"zoom","LABEL":"Mirror/Zoom","TYPE":"float","DEFAULT":1.45,"MIN":0.35,"MAX":5},
    {"NAME":"center","LABEL":"Mirror/Source Center","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"angle","LABEL":"Pattern/Angle","TYPE":"float","DEFAULT":0,"MIN":-180,"MAX":180},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.11,"MIN":-3,"MAX":3}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
void main() {
    vec2 p = (isf_FragNormCoord - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float theta = length(p) > 0.00001 ? atan(p.y, p.x) : 0.0;
    float sector = TAU / float(wedges);
    float turn = radians(angle) + TIME * speed;
    float folded = abs(mod(theta + turn + 0.5 * sector, sector) - 0.5 * sector);
    vec2 direction = vec2(cos(folded - turn), sin(folded - turn));
    gl_FragColor = IMG_NORM_PIXEL(sourceImage, center + direction * length(p) / (zoom * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0)));
}
