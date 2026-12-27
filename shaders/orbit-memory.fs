/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Orbit Memory",
  "CATEGORIES": ["Feedback Effects"],
  "DESCRIPTION": "Two textures. Swirl a persistent copy of the source through an optional red-green flow map as it fades.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"vectorImage","LABEL":"Optional Flow Map","TYPE":"image"},
    {"NAME":"lifetime","LABEL":"Feedback/Half Life (s)","TYPE":"float","DEFAULT":1.55,"MIN":0.05,"MAX":4},
    {"NAME":"injection","LABEL":"Feedback/Source Injection","TYPE":"float","DEFAULT":0.24,"MIN":0,"MAX":1},
    {"NAME":"spin","LABEL":"Feedback/Rotation (deg/s)","TYPE":"float","DEFAULT":26,"MIN":-150,"MAX":150},
    {"NAME":"inward","LABEL":"Feedback/Zoom per Second","TYPE":"float","DEFAULT":0.24,"MIN":-1,"MAX":1},
    {"NAME":"drift","LABEL":"Feedback/Flow Strength","TYPE":"float","DEFAULT":0.23,"MIN":0,"MAX":1.6},
    {"NAME":"pivot","LABEL":"Feedback/Center","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"clearHistory","LABEL":"Feedback/Clear History","TYPE":"bool","DEFAULT":false}
  ],
  "PASSES": [{"TARGET":"memory","PERSISTENT":true},{}]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 uv = isf_FragNormCoord;
    if (PASSINDEX == 0) {
        float dt = clamp(TIMEDELTA, 0.001, 0.2);
        float a = radians(spin) * dt;
        vec2 p = (uv - pivot) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
        vec2 previousUV = mat2(cos(a), sin(a), -sin(a), cos(a)) * p * exp(-inward * dt);
        vec4 field = IMG_NORM_PIXEL(vectorImage, uv);
        previousUV = pivot + (previousUV - (field.rg * 2.0 - 1.0) * field.a * dt * drift) / vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
        bool inside = all(greaterThanEqual(previousUV, vec2(0.0))) && all(lessThanEqual(previousUV, vec2(1.0)));
        vec4 previous = inside && !clearHistory && FRAMEINDEX > 0 ? IMG_NORM_PIXEL(memory, previousUV) : vec4(0.0);
        vec4 fresh = IMG_NORM_PIXEL(sourceImage, uv);
        float incoming = fresh.a * (1.0 - pow(1.0 - injection, dt * 30.0));
        float old = previous.a * exp2(-dt / lifetime) * (1.0 - incoming);
        float alpha = incoming + old;
        gl_FragColor = vec4((fresh.rgb * incoming + previous.rgb * old) / max(alpha, 0.00001), alpha);
    } else {
        gl_FragColor = IMG_NORM_PIXEL(memory, uv);
    }
}
