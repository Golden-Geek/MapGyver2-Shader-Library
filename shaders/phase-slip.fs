/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Phase Slip",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "Subtle glitch with intermittent horizontal slips, fine split-color edges, and a wet/dry control for live video or stills.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"strips","LABEL":"Slip/Strips","TYPE":"long","DEFAULT":24,"MIN":4},
    {"NAME":"activity","LABEL":"Slip/Activity","TYPE":"float","DEFAULT":0.38,"MIN":0,"MAX":1},
    {"NAME":"shift","LABEL":"Slip/Displacement","TYPE":"float","DEFAULT":0.043,"MIN":0,"MAX":0.2},
    {"NAME":"split","LABEL":"Slip/Color Split","TYPE":"float","DEFAULT":0.007,"MIN":0,"MAX":0.05},
    {"NAME":"trace","LABEL":"Slip/Edge Highlights","TYPE":"float","DEFAULT":0.075,"MIN":0,"MAX":0.45},
    {"NAME":"amount","LABEL":"Mix/Effect","TYPE":"float","DEFAULT":0.64,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.79,"MIN":-4,"MAX":4},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.48,"MIN":0,"MAX":6.283185}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float noiseHash(vec2 p) {
    vec3 n = fract(vec3(p.xyx) * vec3(0.1031, 0.11369, 0.13787));
    n += dot(n, n.yzx + 31.32);
    return fract((n.x + n.y) * n.z);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    vec4 dry = IMG_NORM_PIXEL(sourceImage, uv);
    float t = TIME * speed + phase;
    float row = uv.y * float(strips);
    float id = floor(row);
    float moment = t + 2.13 * noiseHash(vec2(id, 17.31));
    float tick = floor(moment);
    float progress = fract(moment);
    float gate = smoothstep(0.91 - 0.83 * activity, 1.0 - 0.83 * activity,
                            noiseHash(vec2(id + 19.13, tick + 5.79)));
    float envelope = smoothstep(0.015, 0.20, progress) * (1.0 - smoothstep(0.47, 0.92, progress));
    float edge = min(fract(row), 1.0 - fract(row));
    float rowAA = min(0.2, float(strips) / RENDERSIZE.y);
    float grip = gate * envelope * smoothstep(0.0, rowAA, edge) * smoothstep(0.0, 0.07, activity);
    grip *= 1.0 - smoothstep(0.52, 1.1, float(strips) / RENDERSIZE.y);
    if (grip <= 0.0001 || amount <= 0.0) {
        gl_FragColor = dry;
        return;
    }

    float direction = 2.0 * noiseHash(vec2(id + 39.13, tick + 12.21)) - 1.0;
    float scale = RENDERSIZE.y / RENDERSIZE.x;
    vec2 displaced = uv + vec2(grip * direction * shift * scale, 0.0);
    vec2 fringe = vec2(grip * split * scale, 0.0);
    vec4 wet = IMG_NORM_PIXEL(sourceImage, displaced);
    vec4 redTap = IMG_NORM_PIXEL(sourceImage, displaced + fringe);
    vec4 blueTap = IMG_NORM_PIXEL(sourceImage, displaced - fringe);
    vec3 rgb = vec3(mix(wet.r, redTap.r, redTap.a), wet.g, mix(wet.b, blueTap.b, blueTap.a));
    float seam = exp(-abs(fract(row) - 0.095) / max(rowAA * 1.35, 0.027));
    rgb += trace * grip * seam * (vec3(0.54, 0.81, 1.0) - 0.65 * rgb);
    float alpha = mix(dry.a, wet.a, amount);
    gl_FragColor = vec4(mix(dry.rgb * dry.a, rgb * wet.a, amount) / max(alpha, 0.00001), alpha);
}
