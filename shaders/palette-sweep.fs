/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Palette Sweep",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "A three-color gradient that can scroll, rotate or loop across a surface.",
  "INPUTS": [
    {"NAME":"repeats","LABEL":"Pattern/Repeats","TYPE":"float","DEFAULT":1,"MIN":0.25,"MAX":8},
    {"NAME":"angle","LABEL":"Pattern/Angle","TYPE":"float","DEFAULT":25,"MIN":-180,"MAX":180},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.12,"MIN":-3,"MAX":3},
    {"NAME":"colorA","LABEL":"Colors/Start","TYPE":"color","DEFAULT":[0.48,0.18,0.72,1]},
    {"NAME":"colorB","LABEL":"Colors/Middle","TYPE":"color","DEFAULT":[0.08,0.35,0.92,1]},
    {"NAME":"colorC","LABEL":"Colors/End","TYPE":"color","DEFAULT":[0.13,0.87,0.7,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float a = radians(angle + 75.0 * (pointerPosition.y - 0.5));
    float axis = dot(p, vec2(cos(a), sin(a)));
    float u = 0.5 + 0.5 * sin(TAU * (axis * repeats - TIME * speed));
    vec4 left = mix(colorA, colorB, smoothstep(0.0, 0.5, u));
    gl_FragColor = mix(left, colorC, smoothstep(0.5, 1.0, u));
}
