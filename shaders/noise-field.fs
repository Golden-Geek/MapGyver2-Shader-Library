/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Noise Field",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Shape animated procedural noise into soft clouds, fine grain, billows, or ridges. Tune scale, detail, distortion, drift, and evolution in grayscale or with a three-color palette.",
  "INPUTS": [
    {"NAME":"scale","LABEL":"Pattern/Scale","TYPE":"float","DEFAULT":5.5,"MIN":0.5,"MAX":240},
    {"NAME":"stretch","LABEL":"Pattern/Horizontal Stretch","TYPE":"float","DEFAULT":1.2,"MIN":0.2,"MAX":8},
    {"NAME":"angle","LABEL":"Pattern/Rotation","TYPE":"float","DEFAULT":-18,"MIN":-180,"MAX":180},
    {"NAME":"seed","LABEL":"Pattern/Seed","TYPE":"long","DEFAULT":12,"MIN":0,"MAX":65535},
    {"NAME":"octaves","LABEL":"Detail/Octaves","TYPE":"long","DEFAULT":4,"MIN":1,"MAX":7},
    {"NAME":"persistence","LABEL":"Detail/Persistence","TYPE":"float","DEFAULT":0.58,"MIN":0,"MAX":0.95},
    {"NAME":"lacunarity","LABEL":"Detail/Frequency Ratio","TYPE":"float","DEFAULT":2.1,"MIN":1.2,"MAX":4},
    {"NAME":"fold","LABEL":"Detail/Fold","TYPE":"float","DEFAULT":0,"MIN":-1,"MAX":1},
    {"NAME":"warpAmount","LABEL":"Detail/Distortion","TYPE":"float","DEFAULT":1.4,"MIN":0,"MAX":8},
    {"NAME":"warpScale","LABEL":"Detail/Distortion Scale","TYPE":"float","DEFAULT":0.7,"MIN":0.1,"MAX":4},
    {"NAME":"animate","LABEL":"Motion/Animate","TYPE":"bool","DEFAULT":true},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":1,"MIN":-4,"MAX":4},
    {"NAME":"drift","LABEL":"Motion/Drift","TYPE":"point2D","DEFAULT":[0.035,0.016],"MIN":[-1,-1],"MAX":[1,1]},
    {"NAME":"evolution","LABEL":"Motion/Evolution","TYPE":"float","DEFAULT":0.32,"MIN":0,"MAX":4},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.6,"MIN":-60,"MAX":60},
    {"NAME":"monochrome","LABEL":"Color/Monochrome","TYPE":"bool","DEFAULT":false},
    {"NAME":"contrast","LABEL":"Color/Contrast","TYPE":"float","DEFAULT":1.85,"MIN":0,"MAX":8},
    {"NAME":"brightness","LABEL":"Color/Brightness","TYPE":"float","DEFAULT":0,"MIN":-1,"MAX":1},
    {"NAME":"invert","LABEL":"Color/Invert","TYPE":"bool","DEFAULT":false},
    {"NAME":"lowColor","LABEL":"Color/Shadows","TYPE":"color","DEFAULT":[0.008,0.015,0.05,1]},
    {"NAME":"midColor","LABEL":"Color/Midtones","TYPE":"color","DEFAULT":[0.025,0.42,0.57,1]},
    {"NAME":"highColor","LABEL":"Color/Highlights","TYPE":"color","DEFAULT":[1,0.58,0.25,1]},
    {"NAME":"midpoint","LABEL":"Color/Palette Midpoint","TYPE":"float","DEFAULT":0.62,"MIN":0.05,"MAX":0.95},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float latticeValue(vec3 cell) {
    vec3 n = fract(mod(cell, 1024.0) * vec3(0.1031, 0.11369, 0.13787));
    n += dot(n, n.yzx + 19.19);
    return fract((n.x + n.y) * n.z);
}

float valueNoise(vec3 position) {
    vec3 cell = floor(position);
    vec3 f = fract(position);
    // Quintic interpolation keeps motion smooth across lattice boundaries.
    vec3 w = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    float lower = mix(
        mix(latticeValue(cell), latticeValue(cell + vec3(1, 0, 0)), w.x),
        mix(latticeValue(cell + vec3(0, 1, 0)), latticeValue(cell + vec3(1, 1, 0)), w.x), w.y);
    float upper = mix(
        mix(latticeValue(cell + vec3(0, 0, 1)), latticeValue(cell + vec3(1, 0, 1)), w.x),
        mix(latticeValue(cell + vec3(0, 1, 1)), latticeValue(cell + vec3(1, 1, 1)), w.x), w.y);
    return mix(lower, upper, w.z);
}

float fractalNoise(vec3 position, float footprint) {
    const mat2 turn = mat2(0.8, 0.6, -0.6, 0.8);
    float sum = 0.0;
    float total = 0.0;
    float weight = 1.0;
    for (int i = 0; i < 7; ++i) {
        if (i >= octaves || weight < 0.001) break;
        // Fade unresolved detail toward its mean to limit shimmer at high frequencies.
        float visibility = 1.0 - smoothstep(0.32, 0.9, footprint);
        float sampleValue = 0.5;
        if (visibility > 0.0) {
            float value = valueNoise(position);
            float billow = clamp(0.5 + (abs(2.0 * value - 1.0) - 0.31) * 1.5, 0.0, 1.0);
            float shaped = mix(value, fold < 0.0 ? billow : 1.0 - billow, abs(fold));
            sampleValue = mix(0.5, shaped, visibility);
        }
        sum += sampleValue * weight;
        total += weight;
        weight *= persistence;
        position.xy = turn * position.xy * lacunarity + vec2(23.37, 17.11);
        position.z += 11.57;
        footprint *= lacunarity;
    }
    return sum / total;
}

void main() {
    float t = animate ? TIME * speed : 0.0;
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 p = (isf_FragNormCoord - pointerPosition) * aspect - drift * t;
    float r = radians(angle);
    p = mat2(cos(r), -sin(r), sin(r), cos(r)) * p;
    p *= vec2(scale / stretch, scale);

    float s = float(seed);
    vec3 offset = mod(s * vec3(37.0, 67.0, 97.0), vec3(509.0, 521.0, 541.0));
    float z = phase + t * evolution + offset.z;
    float baseFootprint = max(length(dFdx(p)), length(dFdy(p)));
    float warpStrength = warpAmount * (1.0 - smoothstep(0.32, 0.9, baseFootprint * warpScale));
    if (warpStrength > 0.0) {
        vec3 q = vec3(p * warpScale + offset.xy, z);
        vec2 warp = vec2(valueNoise(q + vec3(31.7, 0.0, 2.4)),
                         valueNoise(q + vec3(0.0, 47.3, 5.2)));
        p += (warp - 0.5) * warpStrength;
    }
    float footprint = max(length(dFdx(p)), length(dFdy(p)));
    float value = fractalNoise(vec3(p + offset.xy, z), footprint);
    float tone = clamp((value - 0.5) * contrast + 0.5 + brightness, 0.0, 1.0);
    if (invert) tone = 1.0 - tone;
    if (monochrome) {
        gl_FragColor = vec4(vec3(tone), 1.0);
    } else {
        gl_FragColor = tone < midpoint
            ? mix(lowColor, midColor, tone / midpoint)
            : mix(midColor, highColor, (tone - midpoint) / (1.0 - midpoint));
    }
}
