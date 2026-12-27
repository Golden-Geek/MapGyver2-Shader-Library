/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Vector Displace",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "Two textures. Use the second texture’s red and green channels to displace the first, with optional animated drift.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"vectorImage","LABEL":"Vector Map","TYPE":"image"},
    {"NAME":"strength","LABEL":"Displace/Strength","TYPE":"float","DEFAULT":0.12,"MIN":0,"MAX":0.55},
    {"NAME":"scale","LABEL":"Displace/Map Scale","TYPE":"float","DEFAULT":1,"MIN":0.2,"MAX":6},
    {"NAME":"tile","LABEL":"Displace/Tile Map","TYPE":"bool","DEFAULT":true},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.12,"MIN":-3,"MAX":3}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 mapUV = (uv - 0.5) * scale + 0.5 + TIME * speed * vec2(0.37, 0.22);
    vec4 field = IMG_NORM_PIXEL(vectorImage, tile ? fract(mapUV) : mapUV);
    vec2 offset = (field.rg * 2.0 - 1.0) * field.a * strength / vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    gl_FragColor = IMG_NORM_PIXEL(sourceImage, uv + offset);
}
