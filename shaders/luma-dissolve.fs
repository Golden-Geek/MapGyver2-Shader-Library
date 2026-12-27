/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Luma Dissolve",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "Three textures. Dissolve between A and B using the luminance of an optional third texture as the mask.",
  "INPUTS": [
    {"NAME":"sourceA","LABEL":"Source A","TYPE":"image"},
    {"NAME":"sourceB","LABEL":"Source B","TYPE":"image"},
    {"NAME":"maskImage","LABEL":"Optional Mask","TYPE":"image"},
    {"NAME":"progress","LABEL":"Transition/Progress","TYPE":"float","DEFAULT":0.5,"MIN":0,"MAX":1},
    {"NAME":"softness","LABEL":"Transition/Softness","TYPE":"float","DEFAULT":0.07,"MIN":0.001,"MAX":0.35},
    {"NAME":"animate","LABEL":"Motion/Auto Cycle","TYPE":"bool","DEFAULT":false},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.2,"MIN":-3,"MAX":3}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;
void main() {
    vec2 uv = isf_FragNormCoord;
    vec4 mask = IMG_NORM_PIXEL(maskImage, uv);
    float luminance = mix(uv.x, dot(mask.rgb, vec3(0.2126, 0.7152, 0.0722)), mask.a);
    float cycle = animate ? 0.5 - 0.5 * cos(TAU * TIME * speed) : progress;
    float threshold = mix(-softness, 1.0 + softness, cycle);
    float blend = 1.0 - smoothstep(threshold - softness, threshold + softness, luminance);
    vec4 a = IMG_NORM_PIXEL(sourceA, uv);
    vec4 b = IMG_NORM_PIXEL(sourceB, uv);
    float alpha = mix(a.a, b.a, blend);
    gl_FragColor = vec4(mix(a.rgb * a.a, b.rgb * b.a, blend) / max(alpha, 0.00001), alpha);
}
