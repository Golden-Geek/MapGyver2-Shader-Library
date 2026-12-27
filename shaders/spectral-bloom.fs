/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Spectral Bloom",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "A psychedelic rosette of nested neon petals. Change the symmetry, twist the light bands, and orbit a three-color spectrum.",
  "INPUTS": [
    {"NAME":"petals","LABEL":"Rosette/Petals","TYPE":"long","DEFAULT":9,"MIN":3},
    {"NAME":"scale","LABEL":"Rosette/Scale","TYPE":"float","DEFAULT":1.05,"MIN":0.4,"MAX":2.5},
    {"NAME":"bands","LABEL":"Rosette/Bands","TYPE":"float","DEFAULT":7,"MIN":2,"MAX":20},
    {"NAME":"twist","LABEL":"Rosette/Twist","TYPE":"float","DEFAULT":2.2,"MIN":-7,"MAX":7},
    {"NAME":"fold","LABEL":"Rosette/Petal Depth","TYPE":"float","DEFAULT":0.72,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.62,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.8,"MIN":0,"MAX":6.283185},
    {"NAME":"cycle","LABEL":"Colors/Cycle","TYPE":"float","DEFAULT":0.42,"MIN":-2,"MAX":2},
    {"NAME":"colorA","LABEL":"Colors/Magenta","TYPE":"color","DEFAULT":[1,0.075,0.40,1]},
    {"NAME":"colorB","LABEL":"Colors/Cyan","TYPE":"color","DEFAULT":[0.10,0.93,1,1]},
    {"NAME":"colorC","LABEL":"Colors/Gold","TYPE":"color","DEFAULT":[1,0.60,0.075,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec3 palette(float hue) {
    float index = fract(hue) * 3.0;
    vec3 a = mix(colorA.rgb, colorB.rgb, smoothstep(0.0, 1.0, index));
    vec3 b = mix(colorB.rgb, colorC.rgb, smoothstep(1.0, 2.0, index));
    return index < 1.0 ? a : (index < 2.0 ? b : mix(b, colorA.rgb, smoothstep(2.0, 3.0, index)));
}

void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) / scale;
    float r = length(p);
    float angle = atan(p.y, p.x + 0.000001);
    float t = TIME * speed + phase;
    float sector = float(petals) * (angle + twist * r * (0.25 + 0.85 * r)) + 0.55 * t;
    float envelope = smoothstep(0.015, 0.24, r);
    float angularDensity = float(petals) / (max(r, 0.015) * scale * RENDERSIZE.y);
    float resolved = 1.0 - smoothstep(0.26, 1.7, angularDensity);
    float upper = resolved * cos(sector + 2.7 * r - 0.41 * t);
    float lower = resolved * cos(2.0 * sector - 9.0 * r + 0.33 * t);
    float phaseLine = bands * r + fold * envelope * (0.59 * upper + 0.15 * lower) - 0.21 * t;
    float wave = cos(6.283185 * phaseLine);
    float fringePhase = phaseLine + 0.15 * lower * envelope;
    float aa = clamp(fwidth(phaseLine) * 0.58, 0.001, 0.36);
    float thin = 1.0 - smoothstep(0.035 - aa, 0.035 + aa, abs(fract(fringePhase) - 0.5));
    float shade = pow(0.5 + 0.5 * wave, 2.5);
    float facets = mix(0.7, 0.28 + 0.72 * smoothstep(-0.88, 0.23, upper), envelope);
    float iris = smoothstep(0.015, 0.067, r);
    float falloff = exp(-1.5 * r * r);
    vec3 hue = palette(0.21 * phaseLine + 0.15 * upper * envelope + cycle * t);
    vec3 edgeHue = palette(0.23 * phaseLine + 0.13 * lower * envelope + cycle * t + 0.30);
    vec3 rgb = hue * ((0.09 + 0.80 * shade) * facets)
               + edgeHue * (0.32 * thin + 0.14 * pow(shade, 3.0));
    rgb = rgb * iris * falloff + hue * 0.22 * exp(-28.0 * r);
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), 1.0);
}
