/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Ribbon Terrain",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "A perspective landscape of luminous ridgelines and crosswires. Shape the relief, horizon, spacing, and two-tone light.",
  "INPUTS": [
    {"NAME":"layers","LABEL":"Terrain/Ridges","TYPE":"long","DEFAULT":22,"MIN":5,"MAX":36},
    {"NAME":"horizon","LABEL":"Terrain/Horizon","TYPE":"float","DEFAULT":0.68,"MIN":0.32,"MAX":0.85},
    {"NAME":"relief","LABEL":"Terrain/Relief","TYPE":"float","DEFAULT":0.16,"MIN":0,"MAX":0.33},
    {"NAME":"frequency","LABEL":"Terrain/Frequency","TYPE":"float","DEFAULT":2.5,"MIN":0.5,"MAX":7},
    {"NAME":"perspective","LABEL":"Terrain/Perspective","TYPE":"float","DEFAULT":1.32,"MIN":0.65,"MAX":2.2},
    {"NAME":"lineWidth","LABEL":"Lines/Ridge Width","TYPE":"float","DEFAULT":0.0014,"MIN":0.0004,"MAX":0.006},
    {"NAME":"crosswires","LABEL":"Lines/Crosswires","TYPE":"long","DEFAULT":12,"MIN":0,"MAX":36},
    {"NAME":"glow","LABEL":"Lines/Glow","TYPE":"float","DEFAULT":0.7,"MIN":0,"MAX":1.5},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.38,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.8,"MIN":0,"MAX":6.283185},
    {"NAME":"nearLight","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.18,0.87,1,1]},
    {"NAME":"farLight","LABEL":"Colors/Horizon","TYPE":"color","DEFAULT":[1,0.23,0.54,1]},
    {"NAME":"sky","LABEL":"Colors/Sky","TYPE":"color","DEFAULT":[0.022,0.012,0.063,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec2 ridge(float x, float depth, float t) {
    float scale = mix(0.25, 1.7, depth);
    float worldX = x / scale;
    float a = frequency * worldX + 5.2 * depth - t;
    float b = 1.73 * frequency * worldX - 7.0 * depth + 0.63 * t;
    float shape = 0.58 * sin(a) + 0.23 * sin(b) + 0.13 * cos(a + b);
    float slope = (0.58 * cos(a) + 0.398 * cos(b) - 0.355 * sin(a + b))
                  * frequency / scale;
    float height = relief * mix(0.24, 1.0, depth);
    return vec2(horizon - (horizon + 0.15) * pow(depth, perspective) + height * shape,
                height * slope);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    float x = (uv.x - 0.5) * RENDERSIZE.x / RENDERSIZE.y;
    float pixel = 1.0 / RENDERSIZE.y;
    float t = TIME * speed + phase;
    float haze = exp(-8.0 * abs(uv.y - horizon));
    vec3 rgb = sky.rgb * (0.65 + 0.35 * uv.y) + 0.20 * farLight.rgb * haze;
    float previous = horizon;
    float count = float(layers - 1);
    for (int i = 0; i < 36; ++i) {
        if (i >= layers) break;
        float depth = float(i) / count;
        vec2 curve = ridge(x, depth, t);
        float dy = uv.y - curve.x;
        float signedDistance = dy / sqrt(1.0 + curve.y * curve.y);
        float width = lineWidth * mix(0.45, 1.3, depth);
        float line = 1.0 - smoothstep(max(0.0, width - pixel), width + pixel, abs(signedDistance));
        float halo = exp(-abs(signedDistance) / (3.4 * width + pixel));
        vec3 light = mix(farLight.rgb, nearLight.rgb, smoothstep(0.17, 0.88, depth));
        float under = 1.0 - smoothstep(-pixel, pixel, signedDistance);
        vec3 face = mix(sky.rgb * 0.46, light * 0.12, 0.42 + 0.4 * haze);

        if (crosswires > 0 && i > 0) {
            float band = clamp(dy / max(previous - curve.x, pixel), 0.0, 1.0);
            float scale = mix(0.25, 1.7, depth - band / count);
            float rate = 0.5 * float(crosswires) / scale;
            float wireDistance = abs(fract(x * rate + 0.5) - 0.5) / rate;
            float wire = 1.0 - smoothstep(width * 0.24, width * 0.24 + pixel, wireDistance);
            rgb += light * wire * (0.21 + 0.23 * depth)
                   * smoothstep(0.0, pixel, dy) * smoothstep(0.0, pixel, previous - uv.y);
        }

        rgb = mix(rgb, face, under);
        rgb += light * (line * 0.90 + halo * glow * 0.27);
        previous = curve.x;
    }
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), 1.0);
}
