/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Ink Interference",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Black-and-white interference engravings. Pull two families of ink lines apart, bend them into a lens, or flip the paper and ink.",
  "INPUTS": [
    {"NAME":"density","LABEL":"Print/Line Density","TYPE":"float","DEFAULT":25,"MIN":5,"MAX":68},
    {"NAME":"inkWidth","LABEL":"Print/Ink Width","TYPE":"float","DEFAULT":0.32,"MIN":0.08,"MAX":0.66},
    {"NAME":"crosshatch","LABEL":"Print/Crosshatch","TYPE":"float","DEFAULT":0.65,"MIN":0,"MAX":1},
    {"NAME":"invertInk","LABEL":"Print/Invert","TYPE":"bool","DEFAULT":false},
    {"NAME":"curvature","LABEL":"Lens/Curvature","TYPE":"float","DEFAULT":0.72,"MIN":0,"MAX":1.6},
    {"NAME":"separation","LABEL":"Lens/Separation","TYPE":"float","DEFAULT":0.47,"MIN":0.03,"MAX":0.95},
    {"NAME":"angle","LABEL":"Lens/Rotation","TYPE":"float","DEFAULT":-0.31,"MIN":-3.141593,"MAX":3.141593},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.30,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.2,"MIN":0,"MAX":6.283185},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float stroke(float linePhase, float width) {
    float aa = clamp(fwidth(linePhase) * 0.62, 0.001, 0.48);
    float distanceToLine = abs(fract(linePhase + 0.5) - 0.5);
    float mask = 1.0 - smoothstep(width * 0.5 - aa, width * 0.5 + aa, distanceToLine);
    return mix(mask, width, smoothstep(0.16, 0.48, aa));
}

void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float c = cos(angle);
    float s = sin(angle);
    p = vec2(c * p.x - s * p.y, s * p.x + c * p.y);
    float t = TIME * speed + phase;
    vec2 focus = separation * vec2(cos(0.55 * t), 0.52 * sin(0.79 * t));
    vec2 left = p - focus;
    vec2 right = p + focus;
    float lensA = sqrt(0.048 + dot(left, left));
    float lensB = sqrt(0.048 + dot(right, right));
    float a = density * (0.42 * p.y + curvature * lensA) + 0.59 * t;
    float b = density * (0.19 * p.x + 0.42 * p.y + curvature * lensB) - 0.33 * t;
    float warp = 0.5 + 0.5 * cos(6.283185 * (a - b) * 0.18);
    float primary = stroke(a, inkWidth * mix(0.65, 1.35, warp));
    float secondary = stroke(b, inkWidth * mix(0.48, 0.95, 1.0 - warp));
    float ink = max(primary, secondary * crosshatch * (0.32 + 0.68 * warp));
    gl_FragColor = vec4(vec3(invertInk ? ink : 1.0 - ink), 1.0);
}
