/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Flow Warp",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "One texture. Bend live video or stills with layered traveling waves and a wet/dry mix.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"strength","LABEL":"Warp/Strength","TYPE":"float","DEFAULT":0.09,"MIN":0,"MAX":0.35},
    {"NAME":"frequency","LABEL":"Warp/Frequency","TYPE":"float","DEFAULT":5,"MIN":1,"MAX":24},
    {"NAME":"angle","LABEL":"Pattern/Angle","TYPE":"float","DEFAULT":21,"MIN":-180,"MAX":180},
    {"NAME":"amount","LABEL":"Mix/Effect","TYPE":"float","DEFAULT":1,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.45,"MIN":-3,"MAX":3}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
void main() {
    vec2 uv = isf_FragNormCoord;
    float a = radians(angle);
    vec2 axis = vec2(cos(a), sin(a));
    vec2 crossAxis = vec2(-axis.y, axis.x);
    vec2 p = (uv - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float t = TIME * speed;
    float wave = sin(TAU * (dot(p, crossAxis) * frequency + t));
    float ripple = sin(TAU * (dot(p, axis) * frequency * 0.57 - t * 0.72));
    vec2 offset = strength * (0.7 * axis * wave + 0.3 * crossAxis * ripple) / vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec4 dry = IMG_NORM_PIXEL(sourceImage, uv);
    vec4 wet = IMG_NORM_PIXEL(sourceImage, uv + offset);
    float alpha = mix(dry.a, wet.a, amount);
    vec3 rgb = mix(dry.rgb * dry.a, wet.rgb * wet.a, amount) / max(alpha, 0.00001);
    gl_FragColor = vec4(rgb, alpha);
}
