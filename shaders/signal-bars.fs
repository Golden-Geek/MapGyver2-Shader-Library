/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Signal Bars",
  "CATEGORIES": ["Calibration"],
  "DESCRIPTION": "Primary and secondary color bars with a stepped or continuous gray ramp for output checks.",
  "INPUTS": [
    {"NAME":"level","LABEL":"Signal/Level","TYPE":"float","DEFAULT":0.8,"MIN":0.05,"MAX":1},
    {"NAME":"rampHeight","LABEL":"Signal/Ramp Height","TYPE":"float","DEFAULT":0.24,"MIN":0.1,"MAX":0.75},
    {"NAME":"stepped","LABEL":"Signal/Stepped Gray Ramp","TYPE":"bool","DEFAULT":true},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 uv = isf_FragNormCoord;
    float x = fract(uv.x + pointerPosition.x - 0.5);
    int bar = min(7, int(floor(x * 8.0)));
    vec3 rgb = vec3(float((bar & 1) == 0),
                    float((bar & 2) == 0),
                    float((bar & 4) == 0));
    if (uv.y < clamp(rampHeight + 0.8 * (pointerPosition.y - 0.5), 0.02, 0.96)) {
        float gray = stepped ? float(bar) / 7.0 : x;
        rgb = vec3(gray);
    }
    gl_FragColor = vec4(level * rgb, 1.0);
}
