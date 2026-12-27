/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Contour Plexus",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "A drifting plexus of luminous nodes and edges. An optional texture can shape its brightness, node motion, and colors.",
  "INPUTS": [
    {"NAME":"influenceMap","LABEL":"Optional Influence Map","TYPE":"image"},
    {"NAME":"rows","LABEL":"Network/Rows","TYPE":"long","DEFAULT":11,"MIN":5,"MAX":26},
    {"NAME":"scatter","LABEL":"Network/Scatter","TYPE":"float","DEFAULT":0.8,"MIN":0,"MAX":1},
    {"NAME":"connections","LABEL":"Network/Connections","TYPE":"float","DEFAULT":0.76,"MIN":0.18,"MAX":1},
    {"NAME":"threadWidth","LABEL":"Light/Thread Width","TYPE":"float","DEFAULT":0.012,"MIN":0.003,"MAX":0.065},
    {"NAME":"nodesSize","LABEL":"Light/Node Size","TYPE":"float","DEFAULT":0.025,"MIN":0,"MAX":0.14},
    {"NAME":"glow","LABEL":"Light/Glow","TYPE":"float","DEFAULT":0.66,"MIN":0,"MAX":1.5},
    {"NAME":"pulse","LABEL":"Motion/Pulse","TYPE":"float","DEFAULT":0.51,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.59,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.75,"MIN":0,"MAX":6.283185},
    {"NAME":"lumaMap","LABEL":"Map/Luma Influence","TYPE":"float","DEFAULT":0.85,"MIN":0,"MAX":1},
    {"NAME":"warpMap","LABEL":"Map/Node Deflection","TYPE":"float","DEFAULT":0.29,"MIN":0,"MAX":1},
    {"NAME":"tintMap","LABEL":"Map/Color Influence","TYPE":"float","DEFAULT":0.54,"MIN":0,"MAX":1},
    {"NAME":"invertMap","LABEL":"Map/Invert Luma","TYPE":"bool","DEFAULT":false},
    {"NAME":"colorA","LABEL":"Colors/Threads","TYPE":"color","DEFAULT":[0.095,0.68,0.92,1]},
    {"NAME":"colorB","LABEL":"Colors/Accent","TYPE":"color","DEFAULT":[0.48,0.24,0.89,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.009,0.017,0.045,1]},
    {"NAME":"transparentBackground","LABEL":"Colors/Transparent Backdrop","TYPE":"bool","DEFAULT":false}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
const vec3 LUMA = vec3(0.2126, 0.7152, 0.0722);

vec3 hashCell(vec2 p) {
    vec3 n = fract(vec3(p.xyx) * vec3(0.1031, 0.11369, 0.13787));
    n += dot(n, n.yzx + 33.33);
    return fract((n.xxy + n.yzz) * n.zyx);
}

vec3 threadLight(vec2 p, vec2 a, vec2 b, vec3 colorFrom, vec3 colorTo, float pixelWidth) {
    vec2 ab = b - a;
    float along = clamp(dot(p - a, ab) / max(dot(ab, ab), 0.0001), 0.0, 1.0);
    float d = length(p - a - ab * along);
    float wire = 1.0 - smoothstep(max(0.0, threadWidth - pixelWidth), threadWidth + pixelWidth, d);
    float halo = exp(-d / (0.044 + 1.5 * threadWidth));
    float lengthFade = 1.0 - smoothstep(0.83, 1.76, length(ab));
    return mix(colorFrom, colorTo, along) * lengthFade * (0.59 * wire + 0.15 * glow * halo);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 grid = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * float(rows);
    vec2 p = (uv - 0.5) * grid;
    vec2 cell = floor(p);
    float t = TIME * speed + phase;
    float pixelWidth = min(0.28, 0.70 * float(rows) / RENDERSIZE.y);
    vec2 points[9];
    vec3 light[9];
    vec3 flares = vec3(0.0);
    vec3 threads = vec3(0.0);
    bool useMap = max(lumaMap, max(warpMap, tintMap)) > 0.0;
    // Keep each point within its cell so every visible edge is covered by this neighborhood.
    for (int i = 0; i < 9; ++i) {
        vec2 neighbor = cell + vec2(float(i % 3 - 1), float(i / 3 - 1));
        vec3 rnd = hashCell(neighbor);
        vec2 initial = neighbor + 0.5 + scatter * 0.67 * (rnd.xy - 0.5);
        vec4 mapped = vec4(0.0);
        if (useMap) mapped = IMG_NORM_PIXEL(influenceMap, clamp(initial / grid + 0.5, 0.0, 1.0));
        float ink = dot(mapped.rgb, LUMA);
        if (invertMap) ink = 1.0 - ink;
        float push = warpMap * (2.0 * ink - 1.0) * mapped.a;
        vec2 swing = vec2(sin(t * 0.88 + TAU * rnd.y), cos(t * 0.73 + TAU * rnd.z));
        vec2 bias = vec2(cos(TAU * rnd.x), sin(TAU * rnd.x));
        vec2 displacement = scatter * 0.19 * swing + 0.26 * bias * push;
        points[i] = neighbor + clamp(initial - neighbor + displacement, 0.06, 0.94);
        float visibility = mix(1.0, smoothstep(0.025, 0.78, ink), lumaMap * mapped.a);
        float wave = 0.55 + 0.45 * cos(0.8 * neighbor.x - 0.55 * neighbor.y - 1.42 * t + 2.0 * rnd.z);
        float energy = (0.25 + 0.75 * rnd.z) * mix(1.0, wave, pulse) * visibility;
        vec3 color = mix(colorA.rgb, colorB.rgb, smoothstep(0.14, 0.86, rnd.y));
        color = mix(color, mapped.rgb, tintMap * mapped.a);
        light[i] = color * energy;
        if (nodesSize > 0.0) {
            float d = length(p - points[i]);
            float size = nodesSize * (0.65 + 0.75 * rnd.x);
            float dotLight = 1.0 - smoothstep(max(0.0, size - pixelWidth), size + pixelWidth, d);
            float halo = exp(-d / (0.052 + 1.15 * size));
            flares += light[i] * (1.7 * dotLight + 0.44 * glow * halo);
        }
    }

    for (int i = 0; i < 9; ++i) {
        int x = i % 3;
        int y = i / 3;
        vec2 owner = cell + vec2(float(x - 1), float(y - 1));
        vec3 chance = hashCell(owner + vec2(27.27, 16.91));
        if (x < 2 && chance.x < connections) {
            threads += threadLight(p, points[i], points[i + 1], light[i], light[i + 1], pixelWidth);
        }
        if (y < 2 && chance.y < connections) {
            threads += threadLight(p, points[i], points[i + 3], light[i], light[i + 3], pixelWidth);
        }
        if (x < 2 && y < 2 && chance.z < 0.91 * connections) {
            // Choose one diagonal per quad to avoid two overlapping crossings.
            int a = chance.x < 0.5 ? i : i + 1;
            int b = chance.x < 0.5 ? i + 4 : i + 3;
            threads += threadLight(p, points[a], points[b], light[a], light[b], pixelWidth);
        }
    }

    vec3 emission = threads + flares;
    vec3 lit = 1.0 - exp(-1.6 * emission);
    float alpha = max(max(lit.r, lit.g), lit.b);
    vec3 ground = backdrop.rgb * (0.64 + 0.36 * exp(-2.2 * dot(uv - 0.5, uv - 0.5)));
    gl_FragColor = transparentBackground
        ? vec4(lit / max(alpha, 0.00001), alpha)
        : vec4(lit + ground * (1.0 - alpha), 1.0);
}
