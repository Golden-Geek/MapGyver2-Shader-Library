/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Halftone Signal",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Hard monochrome halftone circles or diamonds. Moving circular wavefronts inflate the marks and cut a shifting white disc through the grid.",
  "INPUTS": [
    {"NAME":"density","LABEL":"Screen/Rows","TYPE":"float","DEFAULT":32,"MIN":8,"MAX":100},
    {"NAME":"angle","LABEL":"Screen/Rotation","TYPE":"float","DEFAULT":0.17,"MIN":-3.141593,"MAX":3.141593},
    {"NAME":"diamond","LABEL":"Screen/Diamond Shape","TYPE":"float","DEFAULT":0.08,"MIN":0,"MAX":1},
    {"NAME":"contrast","LABEL":"Screen/Contrast","TYPE":"float","DEFAULT":1.25,"MIN":0.3,"MAX":2.6},
    {"NAME":"negative","LABEL":"Screen/Invert","TYPE":"bool","DEFAULT":false},
    {"NAME":"discSize","LABEL":"Signal/Disc Radius","TYPE":"float","DEFAULT":0.32,"MIN":0,"MAX":1.2},
    {"NAME":"waveCount","LABEL":"Signal/Wave Frequency","TYPE":"float","DEFAULT":3.4,"MIN":0.5,"MAX":12},
    {"NAME":"bend","LABEL":"Signal/Wave Bend","TYPE":"float","DEFAULT":0.22,"MIN":0,"MAX":0.8},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.65,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.55,"MIN":0,"MAX":6.283185},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 p = (isf_FragNormCoord - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float c = cos(angle);
    float s = sin(angle);
    p = vec2(c * p.x - s * p.y, s * p.x + c * p.y);
    vec2 grid = p * density;
    vec2 cell = floor(grid + 0.5);
    vec2 local = grid - cell;
    vec2 center = cell / density;
    float t = TIME * speed + phase;
    vec2 cursor = (pointerPosition - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 origin = 0.15 * vec2(cos(t), sin(0.74 * t))
                  + vec2(c * cursor.x - s * cursor.y, s * cursor.x + c * cursor.y);
    float radius = length(center - origin);
    float wave = cos(6.283185 * waveCount * radius - 2.0 * t
                     + 6.0 * bend * sin(4.0 * center.y + t))
                 + 0.34 * cos(8.0 * center.x + 6.0 * center.y + t);
    float coverage = clamp(0.49 + 0.32 * contrast * wave - 0.33 * radius, 0.0, 1.0);
    float metric = mix(length(local), 0.76 * (abs(local.x) + abs(local.y)), diamond);
    float aa = clamp(0.65 * density / min(RENDERSIZE.x, RENDERSIZE.y), 0.001, 0.38);
    float dotRadius = mix(-aa, 0.54 + aa, sqrt(coverage));
    float mark = 1.0 - smoothstep(dotRadius - aa, dotRadius + aa, metric);
    float disc = 1.0 - smoothstep(discSize, discSize + 1.0 / RENDERSIZE.y,
                                 length(p - origin));
    float paper = mix(mark, 1.0 - mark, disc);
    gl_FragColor = vec4(vec3(negative ? 1.0 - paper : paper), 1.0);
}
