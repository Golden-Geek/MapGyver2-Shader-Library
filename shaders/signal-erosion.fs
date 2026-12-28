/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Signal Erosion",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"Pigment-like clouds drag into vertical data smears, with restless color separation, thin dropouts, and occasional stepped tears. Runs without a texture.",
  "INPUTS":[
    {"NAME":"patternScale","LABEL":"Field/Scale","TYPE":"float","DEFAULT":3.35,"MIN":0.8,"MAX":10},
    {"NAME":"smear","LABEL":"Field/Smear Length","TYPE":"float","DEFAULT":0.81,"MIN":0,"MAX":1.5},
    {"NAME":"direction","LABEL":"Field/Direction (deg)","TYPE":"float","DEFAULT":0,"MIN":-180,"MAX":180},
    {"NAME":"tearing","LABEL":"Glitch/Tear Strength","TYPE":"float","DEFAULT":0.5,"MIN":0,"MAX":1},
    {"NAME":"split","LABEL":"Glitch/Color Split","TYPE":"float","DEFAULT":0.41,"MIN":0,"MAX":1},
    {"NAME":"grain","LABEL":"Glitch/Grain","TYPE":"float","DEFAULT":0.31,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.52,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.6,"MIN":0,"MAX":6.283185},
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

float noise21(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1,0)), f.x),
               mix(hash21(i + vec2(0,1)), hash21(i + vec2(1,1)), f.x), f.y);
}

float pigment(vec2 p) {
    float base = noise21(p);
    p = vec2(1.71 * p.x + 0.91 * p.y, 1.71 * p.y - 0.91 * p.x);
    float middle = noise21(p + 8.6);
    float detail = noise21(2.2 * p - 5.7);
    return 0.56 * base + 0.29 * middle + 0.15 * detail;
}

void main() {
    float t = TIME * speed + phase;
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    float a = radians(direction), cs = cos(a), sn = sin(a);
    vec2 p = vec2(cs * uv.x - sn * uv.y, sn * uv.x + cs * uv.y) * patternScale;
    p += vec2(6.6 - 0.17 * t, 3.2 + 0.46 * t);

    float coarse = pigment(0.52 * p + vec2(10.2, -0.10 * t));
    float drag = noise21(vec2(10.5 * p.x, 0.38 * p.y - 0.35 * t));
    float streak = noise21(vec2(34.0 * p.x, 0.46 * p.y + 7.8));
    float drift = (0.57 * drag + 0.43 * streak - 0.50) * (0.45 + 1.43 * coarse) * smear;
    p.y += drift * 2.3 + 0.24 * smear * sin(7.7 * coarse);

    // Narrow bursts stay local to a strip instead of flashing the whole canvas.
    float beat = t * 1.5;
    float tick = floor(beat);
    float tail = smoothstep(0.02, 0.16, fract(beat)) * (1.0 - smoothstep(0.4, 0.93, fract(beat)));
    vec2 block = vec2(floor(p.x * 2.5), floor(p.y * 1.5 + 0.6));
    float fault = smoothstep(0.68, 0.91, hash21(block + vec2(7.32 * tick, -3.1 * tick)));
    float lineJitter = hash21(vec2(floor(p.y * 45.0), tick + 10.1));
    p.y += tearing * fault * tail * smear * (0.40 + 0.85 * drag);
    p.x += tearing * fault * tail * (0.31 * (lineJitter - 0.5) + 0.22 * (streak - 0.5));

    float paint = pigment(p + vec2(0.43 * coarse, 0.11 * t));
    float bleed = mix(paint, noise21(p * vec2(1.6, 0.72) + 21.3), split * (0.48 + 0.45 * streak));
    float tones = 0.55 + 0.45 * sin(12.3 * bleed + 0.86 * coarse + 0.46 * drift);
    vec4 ink = mix(cyanTint, pinkTint, smoothstep(0.14, 0.80, tones));
    float flare = smoothstep(0.64, 0.84, paint + 0.072 * streak);
    ink = mix(ink, sunTint, flare * (0.5 + 0.5 * drag));
    float inkCoverage = smoothstep(0.24, 0.68, paint + 0.054 * drift);
    float strata = 0.66 + 0.34 * noise21(p * vec2(30.0, 2.0) + 7.3);
    float dith = hash21(gl_FragCoord.xy + vec2(tick * 0.81, -tick));
    float bars = 1.0 - smoothstep(0.01, 0.19, fract(p.y * 22.0));
    float dropout = tearing * fault * tail * bars * smoothstep(0.64, 1.0, lineJitter);
    vec4 color = mix(inkTint, ink, inkCoverage * (1.0 - 0.65 * dropout));
    color.rgb *= mix(1.0, strata, 0.40 * smear) * (1.0 + grain * (0.69 * dith - 0.23));
    gl_FragColor = vec4(clamp(color.rgb, 0.0, 1.0), color.a);
}
