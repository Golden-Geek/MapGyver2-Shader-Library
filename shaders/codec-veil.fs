/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Codec Veil",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "Subtle glitch that lets softly edged codec blocks surface and dissolve, tinting pockets of the image with delayed color.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"rows","LABEL":"Blocks/Rows","TYPE":"long","DEFAULT":16,"MIN":5},
    {"NAME":"coverage","LABEL":"Blocks/Coverage","TYPE":"float","DEFAULT":0.42,"MIN":0,"MAX":1},
    {"NAME":"softness","LABEL":"Blocks/Softness","TYPE":"float","DEFAULT":0.13,"MIN":0.015,"MAX":0.4},
    {"NAME":"detail","LABEL":"Signal/Detail Retention","TYPE":"float","DEFAULT":0.68,"MIN":0,"MAX":1},
    {"NAME":"drift","LABEL":"Signal/Color Drift","TYPE":"float","DEFAULT":0.083,"MIN":0,"MAX":0.26},
    {"NAME":"bleed","LABEL":"Signal/Chroma Bleed","TYPE":"float","DEFAULT":0.48,"MIN":0,"MAX":1},
    {"NAME":"amount","LABEL":"Mix/Effect","TYPE":"float","DEFAULT":0.64,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.64,"MIN":-4,"MAX":4},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.94,"MIN":0,"MAX":6.283185}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const vec3 LUMA = vec3(0.2126, 0.7152, 0.0722);

float noiseHash(vec2 p) {
    vec3 n = fract(vec3(p.xyx) * vec3(0.1031, 0.1073, 0.1379));
    n += dot(n, n.yzx + 29.27);
    return fract((n.x + n.y) * n.z);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    vec4 dry = IMG_NORM_PIXEL(sourceImage, uv);
    vec2 grid = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * float(rows);
    vec2 p = uv * grid;
    vec2 cell = floor(p);
    vec2 local = fract(p);
    vec2 cluster = floor(cell * 0.5);
    float time = TIME * speed + phase;
    float clock = time + 1.7 * noiseHash(cluster + 6.27);
    float tick = floor(clock);
    float f = fract(clock);
    float chance = 0.63 * noiseHash(cluster + vec2(0.71 * tick, -1.13 * tick))
                   + 0.37 * noiseHash(cell + vec2(15.1 - tick, 8.19 + tick));
    float gate = smoothstep(0.85 - 0.70 * coverage, 0.98 - 0.70 * coverage, chance);
    float envelope = smoothstep(0.015, 0.25, f) * (1.0 - smoothstep(0.54, 0.99, f));
    vec2 bounds = min(local, 1.0 - local);
    float border = min(bounds.x, bounds.y);
    float mask = amount * gate * envelope * smoothstep(0.0, max(softness, float(rows) / RENDERSIZE.y), border)
                 * smoothstep(0.0, 0.07, coverage);
    mask *= 1.0 - smoothstep(0.52, 1.1, float(rows) / RENDERSIZE.y);
    if (mask <= 0.0001 || dry.a <= 0.0) {
        gl_FragColor = dry;
        return;
    }

    float direction = 2.0 * noiseHash(cluster + vec2(2.95 + tick, -3.72)) - 1.0;
    vec2 tapUV = (cell + 0.5) / grid + vec2(drift * direction * RENDERSIZE.y / RENDERSIZE.x, 0.0);
    vec4 core = IMG_NORM_PIXEL(sourceImage, tapUV);
    vec4 wing = IMG_NORM_PIXEL(sourceImage, tapUV + vec2(0.42 / grid.x, 0.14 / grid.y));
    vec3 sampled = (core.rgb * core.a + wing.rgb * wing.a) / max(core.a + wing.a, 0.00001);
    float luma = dot(dry.rgb, LUMA);
    float tileLuma = dot(sampled, LUMA);
    vec3 tint = mix(dry.rgb - luma, sampled - tileLuma, bleed);
    vec3 wet = clamp(mix(tileLuma, luma, detail) + tint, 0.0, 1.0);
    gl_FragColor = vec4(mix(dry.rgb, wet, mask * 0.5 * (core.a + wing.a)), dry.a);
}
