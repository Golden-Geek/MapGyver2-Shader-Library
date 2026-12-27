/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Wave Tank",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Circular wave emitters meet in a lit water surface. Adjust the wavelength, emitter spacing, damping, and illumination.",
  "INPUTS": [
    {"NAME":"emitters","LABEL":"Waves/Emitters","TYPE":"long","DEFAULT":3,"MIN":1,"MAX":24},
    {"NAME":"spacing","LABEL":"Waves/Emitter Spread","TYPE":"float","DEFAULT":0.29,"MIN":0,"MAX":0.65},
    {"NAME":"wavelength","LABEL":"Waves/Wavelength","TYPE":"float","DEFAULT":0.14,"MIN":0.035,"MAX":0.36},
    {"NAME":"damping","LABEL":"Waves/Damping","TYPE":"float","DEFAULT":2.1,"MIN":0,"MAX":8},
    {"NAME":"strength","LABEL":"Waves/Amplitude","TYPE":"float","DEFAULT":0.59,"MIN":0,"MAX":1.5},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.92,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.5,"MIN":0,"MAX":6.283185},
    {"NAME":"angle","LABEL":"Light/Azimuth","TYPE":"float","DEFAULT":0.75,"MIN":-3.141593,"MAX":3.141593},
    {"NAME":"gleam","LABEL":"Light/Gleam","TYPE":"float","DEFAULT":0.77,"MIN":0,"MAX":1},
    {"NAME":"deep","LABEL":"Colors/Depth","TYPE":"color","DEFAULT":[0.055,0.09,0.26,1]},
    {"NAME":"shallow","LABEL":"Colors/Crests","TYPE":"color","DEFAULT":[0.11,0.54,0.76,1]},
    {"NAME":"lightTint","LABEL":"Colors/Light","TYPE":"color","DEFAULT":[1,0.83,0.55,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    float aspect = RENDERSIZE.x / RENDERSIZE.y;
    vec2 p = (isf_FragNormCoord - 0.5) * vec2(aspect, 1.0);
    float t = TIME * speed + phase;
    float waveNumber = 6.283185 / wavelength;
    float height = 0.0;
    vec2 slope = vec2(0.0);
    vec2 cursor = (pointerPosition - 0.5) * vec2(aspect, 1.0);
    for (int i = 0; i < 24; ++i) {
        if (i >= emitters) break;
        float k = float(i);
        float bearing = 6.283185 * k / float(emitters) + 0.25 + 0.17 * sin(t * 0.47);
        vec2 source = spacing * vec2(aspect * 0.72 * cos(bearing), sin(bearing));
        if (i == 0) source += cursor;
        vec2 v = p - source;
        float r = sqrt(dot(v, v) + 0.0002);
        float wave = waveNumber * r - 3.0 * t + 0.81 * k;
        float decay = exp(-damping * r) / sqrt(1.0 + 5.0 * r);
        float h = decay * cos(wave);
        float derivative = -decay * waveNumber * sin(wave) - h * (damping + 2.5 / (1.0 + 5.0 * r));
        height += h;
        slope += derivative * v / r;
    }

    float weight = strength / sqrt(float(emitters));
    vec3 n = normalize(vec3(-2.7 * weight * slope / waveNumber, 1.0));
    vec3 light = normalize(vec3(0.64 * cos(angle), 0.64 * sin(angle), 0.77));
    float diffuse = max(dot(n, light), 0.0);
    float specular = pow(max(dot(n, normalize(light + vec3(0.0, 0.0, 1.0))), 0.0), 26.0);
    float rim = pow(1.0 - n.z, 1.5);
    float tone = clamp(0.08 + 0.65 * diffuse + 0.38 * height * weight, 0.0, 1.0);
    vec3 rgb = mix(deep.rgb, shallow.rgb, tone);
    rgb += lightTint.rgb * gleam * (0.76 * specular + 0.25 * rim);
    rgb *= 0.60 + 0.40 * exp(-1.3 * dot(p, p));
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), 1.0);
}
