/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Contour Flow",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Animated topographic lines from a continuously changing field, with an optional tinted fill.",
  "INPUTS": [
    {"NAME":"scale","LABEL":"Field/Scale","TYPE":"float","DEFAULT":4.2,"MIN":0.5,"MAX":16},
    {"NAME":"density","LABEL":"Pattern/Density","TYPE":"float","DEFAULT":12,"MIN":1,"MAX":40},
    {"NAME":"width","LABEL":"Pattern/Line Width","TYPE":"float","DEFAULT":0.16,"MIN":0.025,"MAX":0.5},
    {"NAME":"fill","LABEL":"Colors/Field Fill","TYPE":"float","DEFAULT":0.27,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.23,"MIN":-3,"MAX":3},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.13,0.87,0.7,1]},
    {"NAME":"accent","LABEL":"Colors/Accent","TYPE":"color","DEFAULT":[1,0.5,0.14,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.013,0.022,0.05,1]},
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
    float height = 0.72 * noise2(p + vec2(t, 0.16 * t)) + 0.28 * noise2(1.83 * p + vec2(-0.49 * t, 3.2));
    float phase = height * density;
    float aa = clamp(fwidth(phase), 0.004, 0.22);
    float contour = 1.0 - smoothstep(width * 0.5 - aa, width * 0.5 + aa, abs(fract(phase) - 0.5));
    vec4 tint = mix(background, accent, height * fill);
    gl_FragColor = mix(tint, foreground, contour);
}
