/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Contour Plexus",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "A steerable network of luminous threads. Scatter and coherent noise bend its geometry, while an optional image drives brightness, deflection, and color.",
  "INPUTS": [
    {"NAME":"influenceMap","LABEL":"Optional Influence Map","TYPE":"image"},
    {"NAME":"rows","LABEL":"Network/Rows","TYPE":"long","DEFAULT":11,"MIN":3},
    {"NAME":"scatter","LABEL":"Network/Scatter","TYPE":"float","DEFAULT":0.8,"MIN":0,"MAX":3},
    {"NAME":"connections","LABEL":"Network/Connections","TYPE":"float","DEFAULT":0.76,"MIN":0.18,"MAX":1},
    {"NAME":"threadWidth","LABEL":"Light/Thread Width","TYPE":"float","DEFAULT":0.012,"MIN":0.003,"MAX":0.065},
    {"NAME":"nodesSize","LABEL":"Light/Node Size","TYPE":"float","DEFAULT":0.025,"MIN":0,"MAX":0.14},
    {"NAME":"glow","LABEL":"Light/Glow","TYPE":"float","DEFAULT":0.66,"MIN":0,"MAX":1.5},
    {"NAME":"pulse","LABEL":"Motion/Pulse","TYPE":"float","DEFAULT":0.51,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.59,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.75,"MIN":0,"MAX":6.283185},
    {"NAME":"noiseAmount","LABEL":"Noise/Turbulence","TYPE":"float","DEFAULT":0.20,"MIN":0,"MAX":3},
    {"NAME":"noiseScale","LABEL":"Noise/Frequency","TYPE":"float","DEFAULT":2.21,"MIN":0.35,"MAX":18},
    {"NAME":"noiseRate","LABEL":"Noise/Speed","TYPE":"float","DEFAULT":0.64,"MIN":0,"MAX":4},
    {"NAME":"seed","LABEL":"Noise/Seed","TYPE":"float","DEFAULT":0,"MIN":0,"MAX":200},
    {"NAME":"lumaMap","LABEL":"Map/Luma Influence","TYPE":"float","DEFAULT":0.85,"MIN":0,"MAX":1},
    {"NAME":"warpMap","LABEL":"Map/Node Deflection","TYPE":"float","DEFAULT":0.29,"MIN":0,"MAX":1},
    {"NAME":"tintMap","LABEL":"Map/Color Influence","TYPE":"float","DEFAULT":0.54,"MIN":0,"MAX":1},
    {"NAME":"invertMap","LABEL":"Map/Invert Luma","TYPE":"bool","DEFAULT":false},
    {"NAME":"colorA","LABEL":"Colors/Threads","TYPE":"color","DEFAULT":[0.095,0.68,0.92,1]},
    {"NAME":"colorB","LABEL":"Colors/Accent","TYPE":"color","DEFAULT":[0.48,0.24,0.89,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.009,0.017,0.045,1]},
    {"NAME":"transparentBackground","LABEL":"Colors/Transparent Backdrop","TYPE":"bool","DEFAULT":false},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"pointerStrength","LABEL":"Interaction/Pull","TYPE":"float","DEFAULT":0.82,"MIN":-2,"MAX":2}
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

vec2 noiseVector(vec2 p) {
    vec2 cell = floor(p);
    vec2 w = fract(p);
    w = w * w * (3.0 - 2.0 * w);
    vec2 bottom = mix(hashCell(cell).xy, hashCell(cell + vec2(1.0, 0.0)).xy, w.x);
    vec2 top = mix(hashCell(cell + vec2(0.0, 1.0)).xy, hashCell(cell + 1.0).xy, w.x);
    return 2.0 * mix(bottom, top, w.y) - 1.0;
}

vec2 turbulence(vec2 p, float t) {
    vec2 noiseUV = p * noiseScale + vec2(1.73, 2.2) * seed;
    vec2 drift = noiseRate * t * vec2(0.36, -0.21);
    return noiseAmount * (noiseVector(noiseUV + drift)
                          + 0.39 * noiseVector(2.07 * noiseUV - drift + vec2(9.63, 1.46)));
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
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 grid = aspect * float(rows);
    float t = TIME * speed + phase;
    vec2 world = (uv - 0.5) * aspect;
    vec2 cursor = (pointerPosition - 0.5) * aspect;
    vec2 fromCursor = world - cursor;
    vec2 pull = 3.9 * pointerStrength * cursor * exp(-4.2 * dot(fromCursor, fromCursor));
    vec2 warp = turbulence(world, t) - pull;
    vec2 p = (uv - 0.5) * grid + warp;
    vec2 center = floor(p);
    vec2 local = fract(p);
    float footprint = max(length(dFdx(p)), length(dFdy(p)));
    float pixelWidth = min(0.31, 0.70 * footprint);
    float dense = smoothstep(0.44, 1.12, footprint);
    float jitter = 1.0 - exp(-0.88 * scatter);
    vec2 points[9];
    vec3 light[9];
    vec3 flares = vec3(0.0);
    vec3 threads = vec3(0.0);
    bool useMap = max(lumaMap, max(warpMap, tintMap)) > 0.0;
    // Keep each point within its cell so every visible edge is covered by this neighborhood.
    for (int i = 0; i < 9; ++i) {
        vec2 neighbor = vec2(float(i % 3 - 1), float(i / 3 - 1));
        vec2 stable = center + neighbor;
        vec3 rnd = hashCell(stable + vec2(seed, -0.32 * seed));
        vec2 initial = 0.5 + jitter * (rnd.xy - 0.5);
        vec4 mapped = vec4(0.0);
        if (useMap)
            mapped = IMG_NORM_PIXEL(influenceMap, clamp((stable + initial - warp) / grid + 0.5, 0.0, 1.0));
        float ink = dot(mapped.rgb, LUMA);
        if (invertMap) ink = 1.0 - ink;
        float push = warpMap * (2.0 * ink - 1.0) * mapped.a;
        vec2 swing = vec2(sin(t * 0.88 + TAU * rnd.y), cos(t * 0.73 + TAU * rnd.z));
        vec2 bias = vec2(cos(TAU * rnd.x), sin(TAU * rnd.x));
        vec2 displacement = jitter * 0.285 * swing + 0.26 * bias * push;
        points[i] = neighbor + clamp(initial + displacement, 0.015, 0.985);
        float visibility = mix(1.0, smoothstep(0.025, 0.78, ink), lumaMap * mapped.a);
        float wave = 0.55 + 0.45 * cos(0.8 * stable.x - 0.55 * stable.y - 1.42 * t + 2.0 * rnd.z);
        float energy = (0.25 + 0.75 * rnd.z) * mix(1.0, wave, pulse) * visibility;
        vec3 color = mix(colorA.rgb, colorB.rgb, smoothstep(0.14, 0.86, rnd.y));
        color = mix(color, mapped.rgb, tintMap * mapped.a);
        light[i] = color * energy;
        if (nodesSize > 0.0) {
            float d = length(local - points[i]);
            float size = nodesSize * (0.65 + 0.75 * rnd.x);
            float dotLight = 1.0 - smoothstep(max(0.0, size - pixelWidth), size + pixelWidth, d);
            float halo = exp(-d / (0.052 + 1.15 * size));
            flares += light[i] * (1.7 * dotLight + 0.44 * glow * halo);
        }
    }

    for (int i = 0; i < 9; ++i) {
        int x = i % 3;
        int y = i / 3;
        vec2 owner = center + vec2(float(x - 1), float(y - 1));
        vec3 chance = hashCell(owner + vec2(27.27 + seed, 16.91 - seed));
        if (x < 2 && chance.x < connections) {
            threads += threadLight(local, points[i], points[i + 1], light[i], light[i + 1], pixelWidth);
        }
        if (y < 2 && chance.y < connections) {
            threads += threadLight(local, points[i], points[i + 3], light[i], light[i + 3], pixelWidth);
        }
        if (x < 2 && y < 2 && chance.z < 0.91 * connections) {
            // Choose one diagonal per quad to avoid two overlapping crossings.
            int a = chance.x < 0.5 ? i : i + 1;
            int b = chance.x < 0.5 ? i + 4 : i + 3;
            threads += threadLight(local, points[a], points[b], light[a], light[b], pixelWidth);
        }
    }

    vec4 mapped = useMap && dense > 0.0 ? IMG_NORM_PIXEL(influenceMap, uv) : vec4(0.0);
    float mapLuma = dot(mapped.rgb, LUMA);
    if (invertMap) mapLuma = 1.0 - mapLuma;
    float aggregate = (0.32 + 0.54 * glow) * (threadWidth * connections + 0.55 * nodesSize);
    vec3 averaged = mix(0.5 * (colorA.rgb + colorB.rgb), mapped.rgb, tintMap * mapped.a) * aggregate;
    averaged *= mix(1.0, smoothstep(0.025, 0.78, mapLuma), lumaMap * mapped.a);
    vec3 emission = mix(threads + flares, averaged, dense);
    vec3 lit = 1.0 - exp(-1.6 * emission);
    float alpha = max(max(lit.r, lit.g), lit.b);
    vec3 ground = backdrop.rgb * (0.64 + 0.36 * exp(-2.2 * dot(uv - 0.5, uv - 0.5)));
    gl_FragColor = transparentBackground
        ? vec4(lit / max(alpha, 0.00001), alpha)
        : vec4(lit + ground * (1.0 - alpha), 1.0);
}
