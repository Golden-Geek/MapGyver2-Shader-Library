/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Channel Prism",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "One texture. Separate red and blue in opposite directions and animate the split.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"spread","LABEL":"Prism/Spread","TYPE":"float","DEFAULT":0.015,"MIN":0,"MAX":0.18},
    {"NAME":"pulse","LABEL":"Motion/Pulse Depth","TYPE":"float","DEFAULT":0.45,"MIN":0,"MAX":1},
    {"NAME":"angle","LABEL":"Pattern/Angle","TYPE":"float","DEFAULT":-18,"MIN":-180,"MAX":180},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.45,"MIN":-3,"MAX":3}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
void main() {
    vec2 uv = isf_FragNormCoord;
    float a = radians(angle);
    float motion = mix(1.0, 0.5 + 0.5 * sin(TAU * TIME * speed), pulse);
    vec2 delta = vec2(cos(a), sin(a)) * spread * motion / vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec4 r = IMG_NORM_PIXEL(sourceImage, uv + delta);
    vec4 g = IMG_NORM_PIXEL(sourceImage, uv);
    vec4 b = IMG_NORM_PIXEL(sourceImage, uv - delta);
    float alpha = max(max(r.a, g.a), b.a);
    gl_FragColor = vec4(vec3(r.r * r.a, g.g * g.a, b.b * b.a) / max(alpha, 0.00001), alpha);
}
