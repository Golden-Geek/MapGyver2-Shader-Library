/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Signal Erosion",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"Pigment clouds evolve in place with directional smears, irregular local tears, and chromatic dropouts. Set tear density, scale, and strength separately.",
  "INPUTS":[
    {"NAME":"patternScale","LABEL":"Field/Scale","TYPE":"float","DEFAULT":3.35,"MIN":0.25,"MAX":28},
    {"NAME":"smear","LABEL":"Field/Smear Length","TYPE":"float","DEFAULT":0.81,"MIN":0,"MAX":4},
    {"NAME":"direction","LABEL":"Field/Direction (deg)","TYPE":"float","DEFAULT":0,"MIN":-180,"MAX":180},
    {"NAME":"tearing","LABEL":"Glitch/Tear Strength","TYPE":"float","DEFAULT":0.5,"MIN":0,"MAX":3},
    {"NAME":"tearDensity","LABEL":"Glitch/Tear Density","TYPE":"float","DEFAULT":0.51,"MIN":0,"MAX":1},
    {"NAME":"tearScale","LABEL":"Glitch/Tear Scale","TYPE":"float","DEFAULT":5.3,"MIN":0.9,"MAX":36},
    {"NAME":"tearRate","LABEL":"Glitch/Tear Rate","TYPE":"float","DEFAULT":1.2,"MIN":0,"MAX":12},
    {"NAME":"split","LABEL":"Glitch/Color Split","TYPE":"float","DEFAULT":0.41,"MIN":0,"MAX":2},
    {"NAME":"dropout","LABEL":"Glitch/Dropouts","TYPE":"float","DEFAULT":0.38,"MIN":0,"MAX":1},
    {"NAME":"grain","LABEL":"Glitch/Grain","TYPE":"float","DEFAULT":0.31,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.52,"MIN":-16,"MAX":16},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.6,"MIN":-150,"MAX":150},
    {"NAME":"evolution","LABEL":"Motion/Pigment Evolution","TYPE":"float","DEFAULT":0.73,"MIN":-8,"MAX":8},
    {"NAME":"inkTint","LABEL":"Colors/Ink","TYPE":"color","DEFAULT":[0.035,0.039,0.095,1]},
    {"NAME":"cyanTint","LABEL":"Colors/Cool Pigment","TYPE":"color","DEFAULT":[0.085,0.78,0.68,1]},
    {"NAME":"pinkTint","LABEL":"Colors/Warm Pigment","TYPE":"color","DEFAULT":[0.88,0.075,0.52,1]},
    {"NAME":"sunTint","LABEL":"Colors/Highlights","TYPE":"color","DEFAULT":[1,0.71,0.23,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float hash21(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

float noiseLayer(vec2 i, vec2 f) {
    return mix(mix(hash21(i), hash21(i + vec2(1,0)), f.x),
               mix(hash21(i + vec2(0,1)), hash21(i + vec2(1,1)), f.x), f.y);
}

float noiseVolume(vec2 p, float t) {
    vec3 f = fract(vec3(p, t));
    f = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    vec2 i = floor(p) + floor(t) * vec2(23.713, -19.479);
    return mix(noiseLayer(i, f.xy), noiseLayer(i + vec2(23.713, -19.479), f.xy), f.z);
}

float pigment(vec2 p, float t) {
    float base = noiseVolume(p, t);
    p = vec2(1.71 * p.x + 0.91 * p.y, 1.71 * p.y - 0.91 * p.x);
    float middle = noiseVolume(p + 8.6, t * 1.33 - 9.0);
    float detail = noiseVolume(2.2 * p - 5.7, t * 0.84 + 15.9);
    return 0.56 * base + 0.29 * middle + 0.15 * detail;
}

vec4 tearPatch(vec2 grid, vec2 id, float time, float severity) {
    float timing = hash21(id + 19.61);
    float localTime = time * mix(0.46, 1.68, timing) + 68.3 * timing;
    vec2 event = id + floor(localTime) * vec2(7.43, -13.49);
    float chance = step(hash21(event + 9.2), tearDensity * mix(0.41, 1.0, severity));
    float shape = hash21(event - 1.65);
    float onset = mix(0.05, mix(0.52, 0.37, severity), shape);
    float end = min(0.97, onset + mix(0.14, 0.56, hash21(event + 31.25)) + 0.19 * severity);
    float age = fract(localTime);
    float envelope = smoothstep(onset, onset + 0.035, age) * (1.0 - smoothstep(end - 0.10, end, age));
    vec2 center = id + vec2(hash21(event + 5.6), hash21(event - 18.7)) * 0.72 + 0.14;
    vec2 size = vec2(mix(0.065, 0.49, shape * shape) + 0.19 * severity,
                     mix(0.19, 0.74, timing) + 0.10 * severity);
    vec2 q = grid - center;
    float bits = hash21(vec2(floor(q.y * mix(4.0, 18.0, timing)), shape * 33.44));
    q.x += (bits - 0.5) * 0.13;
    vec2 mask = 1.0 - smoothstep(size - 0.032, size + 0.041, abs(q));
    float weight = chance * envelope * mask.x * mask.y * mix(0.44, 1.0, bits);
    float tearDirection = 2.0 * hash21(event + 44.9) - 1.0;
    return weight * vec4((bits - 0.49) * 0.13, tearDirection * mix(0.048, 0.42, size.y), 1.0, tearDirection);
}

vec4 tearLayer(vec2 grid, float time, float severity) {
    vec2 index = floor(grid);
    vec4 fault = vec4(0.0);
    for (int i = 0; i < 9; ++i) {
        vec2 offset = vec2(float(i % 3 - 1), float(i / 3 - 1));
        vec4 patch = tearPatch(grid, index + offset, time, severity);
        fault = vec4(fault.xy + patch.xy, max(fault.z, patch.z), fault.w + patch.w);
    }
    return fault;
}

vec4 tearField(vec2 p, float time) {
    float severity = smoothstep(0.37, 2.75, tearing);
    vec4 first = tearLayer(p * tearScale * vec2(1.0, 1.18), time, severity);
    vec4 second = tearLayer(p * tearScale * vec2(1.74, 0.51) + 31.7, time, severity);
    return vec4(first.xy + second.xy, max(first.z, second.z), first.w + second.w);
}

vec4 inkColor(float paint, float detail, float coarse, float drift) {
    float tones = 0.55 + 0.45 * sin(12.3 * paint + 0.86 * coarse + 0.46 * drift);
    vec4 ink = mix(cyanTint, pinkTint, smoothstep(0.14, 0.80, tones));
    float flare = smoothstep(0.64, 0.84, paint + 0.072 * detail);
    ink = mix(ink, sunTint, flare * (0.50 + 0.50 * detail));
    return mix(inkTint, ink, smoothstep(0.24, 0.68, paint + 0.054 * drift));
}

void main() {
    float clock = TIME * speed;
    float t = phase + clock * evolution;
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    float a = radians(direction), cs = cos(a), sn = sin(a);
    vec2 screen = vec2(cs * uv.x - sn * uv.y, sn * uv.x + cs * uv.y);
    vec2 p = screen * patternScale + vec2(6.6, 3.2);
    float coarse = pigment(0.52 * p + vec2(10.2, 0.28), 0.51 * t);
    float drag = noiseVolume(vec2(10.5 * p.x, 0.38 * p.y), 0.62 * t + 11.6);
    float streak = noiseVolume(vec2(34.0 * p.x, 0.46 * p.y + 7.8), 0.39 * t);
    float drift = (0.57 * drag + 0.43 * streak - 0.50) * (0.45 + 1.43 * coarse) * smear;
    p.y += drift * 2.3 + 0.24 * smear * sin(7.7 * coarse);

    // Choose tears in screen-relative space so changing pigment scale cannot retile the glitch.
    vec4 fault = vec4(0.0);
    if (tearing > 0.0 && tearDensity > 0.0) fault = tearField(screen, phase + clock * tearRate);
    float strength = tearing * (0.22 + 0.41 * tearing);
    p += fault.xy * (strength * patternScale);
    p.x += 0.43 * coarse;
    float paint = pigment(p, t);
    vec4 color = inkColor(paint, streak, coarse, drift);
    if (fault.z > 0.0 && split > 0.0) {
        vec2 fringe = vec2(0.077, 0.049) * (fault.w * patternScale * strength * split);
        vec4 red = inkColor(pigment(p + fringe, t), streak, coarse, drift);
        vec4 blue = inkColor(pigment(p - 1.36 * fringe, t), streak, coarse, drift);
        color.rgb = mix(color.rgb, vec3(red.r, color.g, blue.b), clamp(0.88 * split, 0.0, 1.0));
    }
    float strata = 0.66 + 0.34 * noiseVolume(p * vec2(30.0, 2.0) + 7.3, 0.34 * t);
    float dith = hash21(floor(gl_FragCoord.xy));
    float gaps = smoothstep(0.06, 0.85, fault.z * strength) * (0.19 + 0.81 * streak);
    color = mix(color, inkTint, dropout * gaps);
    color.rgb *= mix(1.0, strata, min(1.0, 0.40 * smear)) * (1.0 + grain * (0.69 * dith - 0.23));
    gl_FragColor = vec4(clamp(color.rgb, 0.0, 1.0), color.a);
}
