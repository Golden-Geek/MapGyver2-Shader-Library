/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Vortex Dye",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Streams of colored dye stretch into eddies around moving vortices. Control circulation, ribbon density, and fine marbling.",
  "INPUTS": [
    {"NAME":"eddies","LABEL":"Flow/Eddies","TYPE":"long","DEFAULT":4,"MIN":1,"MAX":24},
    {"NAME":"circulation","LABEL":"Flow/Circulation","TYPE":"float","DEFAULT":2.9,"MIN":-6,"MAX":6},
    {"NAME":"core","LABEL":"Flow/Core Size","TYPE":"float","DEFAULT":0.36,"MIN":0.12,"MAX":0.75},
    {"NAME":"density","LABEL":"Dye/Ribbons","TYPE":"float","DEFAULT":8.0,"MIN":2,"MAX":20},
    {"NAME":"marbling","LABEL":"Dye/Marbling","TYPE":"float","DEFAULT":0.67,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.56,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.55,"MIN":0,"MAX":6.283185},
    {"NAME":"ink","LABEL":"Colors/Deep Water","TYPE":"color","DEFAULT":[0.045,0.16,0.31,1]},
    {"NAME":"dye","LABEL":"Colors/Dye","TYPE":"color","DEFAULT":[0.07,0.73,0.66,1]},
    {"NAME":"filament","LABEL":"Colors/Filament","TYPE":"color","DEFAULT":[1,0.44,0.19,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec2 rotatePoint(vec2 p, float angle) {
    float c = cos(angle);
    float s = sin(angle);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

void main() {
    float aspect = RENDERSIZE.x / RENDERSIZE.y;
    vec2 p = (isf_FragNormCoord - 0.5) * vec2(aspect, 1.0);
    float t = TIME * speed + phase;
    vec2 q = p;
    vec2 cursor = (pointerPosition - 0.5) * vec2(aspect, 1.0);
    for (int i = 0; i < 24; ++i) {
        if (i >= eddies) break;
        float k = float(i);
        float a = 2.399963 * k + t * (0.19 + 0.12 * sin(k));
        float orbit = mix(0.10, 0.39, sqrt((k + 0.5) / float(eddies)));
        vec2 center = orbit * vec2(aspect * cos(a), 0.88 * sin(a));
        if (i == 0) center += cursor;
        vec2 v = q - center;
        float direction = mod(k, 2.0) == 0.0 ? 1.0 : -1.0;
        float twist = direction * circulation * (1.0 + 0.27 * sin(t + a)) * exp(-dot(v, v) / (core * core));
        q = center + rotatePoint(v, twist);
    }

    q += marbling * 0.028 * vec2(sin(29.0 * q.y + 3.0 * q.x + 0.24 * t),
                                 sin(22.0 * q.x - 0.31 * t));
    float stream = density * (0.54 * q.x + 0.87 * q.y + 0.09 * sin(7.0 * q.x - 0.24 * t)) - 0.29 * t;
    float stripe = 0.5 + 0.5 * sin(6.283185 * stream);
    float aa = clamp(fwidth(stream) * 0.62, 0.001, 0.48);
    float fine = 1.0 - smoothstep(0.06 - aa, 0.06 + aa, abs(fract(stream + 0.19) - 0.5));
    fine *= 1.0 - smoothstep(0.16, 0.48, aa);
    float variation = 0.5 + 0.5 * sin(6.0 * q.x - 5.0 * q.y + 0.46 * t);
    vec3 body = mix(ink.rgb, dye.rgb, (0.26 + 0.63 * pow(stripe, 1.5)) * (0.50 + 0.50 * variation));
    body = mix(body, filament.rgb, fine * (0.24 + 0.64 * variation));
    body *= 0.58 + 0.42 * exp(-1.45 * dot(p, p));
    gl_FragColor = vec4(clamp(body, 0.0, 1.0), 1.0);
}
