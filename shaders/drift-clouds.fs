/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Drift Clouds",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Slowly evolving layered clouds with adjustable detail, contrast and color.",
  "INPUTS": [
    {"NAME":"scale","LABEL":"Noise/Scale","TYPE":"float","DEFAULT":4,"MIN":0.5,"MAX":20},
    {"NAME":"detail","LABEL":"Noise/Detail","TYPE":"float","DEFAULT":0.53,"MIN":0,"MAX":0.86},
    {"NAME":"contrast","LABEL":"Noise/Contrast","TYPE":"float","DEFAULT":0.65,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.18,"MIN":-3,"MAX":3},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.44,0.78,0.96,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.055,0.046,0.16,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float hashCell(vec2 p) {
    vec3 n = fract(vec3(p.xyx) * 0.1031);
    n += dot(n, n.yzx + 33.33);
    return fract((n.x + n.y) * n.z);
}

float noise2(vec2 p) {
    vec2 cell = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hashCell(cell), hashCell(cell + vec2(1, 0)), f.x),
               mix(hashCell(cell + vec2(0, 1)), hashCell(cell + vec2(1, 1)), f.x), f.y);
}

void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * scale;
    float t = TIME * speed;
    vec2 bend = vec2(noise2(p * 0.6 + vec2(t * 0.3, 5)), noise2(p * 0.6 + vec2(8, t * 0.23)));
    p += 1.65 * bend + vec2(t * 0.44, -t * 0.19);
    float sum = 0.0;
    float total = 0.0;
    float weight = 1.0;
    for (int i = 0; i < 5; ++i) {
        sum += weight * noise2(p + float(i) * vec2(t * 0.11, 0.63));
        total += weight;
        p = mat2(1.64, 1.22, -1.22, 1.64) * p;
        weight *= detail;
    }
    float clouds = smoothstep(0.13 + 0.23 * contrast, 0.88 - 0.22 * contrast, sum / total);
    gl_FragColor = mix(background, foreground, clouds);
}
