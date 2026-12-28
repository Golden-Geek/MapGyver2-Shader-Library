/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Pulse Shell",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"A breathing shell of incandescent dots. Spin the surface, deepen its folds, or reveal the far side through the front.",
  "INPUTS":[
    {"NAME":"radius","LABEL":"Form/Size","TYPE":"float","DEFAULT":0.73,"MIN":0.25,"MAX":1.1},
    {"NAME":"fold","LABEL":"Form/Fold Depth","TYPE":"float","DEFAULT":0.69,"MIN":0,"MAX":1},
    {"NAME":"columns","LABEL":"Dots/Columns","TYPE":"long","DEFAULT":104,"MIN":24,"MAX":200},
    {"NAME":"rows","LABEL":"Dots/Rows","TYPE":"long","DEFAULT":56,"MIN":12,"MAX":120},
    {"NAME":"dotSize","LABEL":"Dots/Size","TYPE":"float","DEFAULT":0.23,"MIN":0.07,"MAX":0.43},
    {"NAME":"farSide","LABEL":"Dots/Far Side","TYPE":"float","DEFAULT":0.22,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.53,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.8,"MIN":0,"MAX":6.283185},
    {"NAME":"shadowTint","LABEL":"Colors/Shadow","TYPE":"color","DEFAULT":[0.18,0.12,0.65,1]},
    {"NAME":"foldTint","LABEL":"Colors/Fold","TYPE":"color","DEFAULT":[1,0.12,0.24,1]},
    {"NAME":"crestTint","LABEL":"Colors/Crest","TYPE":"color","DEFAULT":[1,0.65,0.19,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.002,0.002,0.009,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;

vec2 turn(vec2 p, float angle) {
    float c = cos(angle), s = sin(angle);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

vec4 shellDots(vec3 n, float t, float back) {
    n.xz = turn(n.xz, 0.39 * t + fold * 0.55 * sin(3.0 * n.y + t));
    n.yz = turn(n.yz, 0.56 + 0.39 * sin(0.52 * t));
    float longitude = atan(n.z, n.x + 0.000001);
    float latitude = asin(clamp(n.y, -0.99999, 0.99999));
    float crease = sin(3.0 * longitude + 4.0 * n.y + t) *
                   cos(3.8 * n.y - 0.7 * t + 0.65 * cos(4.0 * longitude));
    vec2 grid = vec2((longitude / TAU + fold * 0.035 * crease) * float(columns),
                     (latitude / (0.5 * TAU) + fold * 0.041 * crease) * float(rows));
    vec2 cell = fract(grid + 0.5) - 0.5;
    vec2 dx = dFdx(grid), dy = dFdy(grid);
    // At the longitude seam the grid wraps by a whole number of columns.
    dx.x -= float(columns) * round(dx.x / float(columns));
    dy.x -= float(columns) * round(dy.x / float(columns));
    float footprint = max(length(dx), length(dy));
    float aa = clamp(0.62 * footprint, 0.006, 0.25);
    float rim = sqrt(max(1.0 - n.y * n.y, 0.0));
    float size = dotSize * mix(0.68, 1.15, smoothstep(-0.65, 0.65, crease));
    float dots = 1.0 - smoothstep(max(0.0, size - aa), size + aa, length(cell));
    // Average subpixel dots into the underlying color to avoid a noisy rim.
    dots = mix(dots, 3.141593 * size * size, smoothstep(0.46, 1.25, footprint));
    float wave = 0.5 + 0.5 * sin(6.0 * n.y - 2.0 * n.z + 0.7 * t + 2.1 * crease);
    float heat = clamp(0.23 + 0.53 * wave + 0.39 * crease, 0.0, 1.0);
    vec4 ink = mix(mix(shadowTint, foldTint, smoothstep(0.08, 0.65, heat)),
                   crestTint, smoothstep(0.60, 1.0, heat));
    ink.rgb *= mix(0.44, 1.0, smoothstep(0.0, 0.82, wave)) * (1.0 - 0.31 * back);
    ink.a *= dots * smoothstep(0.03, 0.19, rim);
    return ink;
}

void main() {
    float t = TIME * speed + phase;
    vec2 p = (2.0 * gl_FragCoord.xy - RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    float a = atan(p.y, p.x + 0.000001);
    float outline = 1.0 + fold * (0.107 * cos(5.0 * a + t + 0.40 * sin(3.0 * a - t)) +
                                 0.11 * sin(3.0 * a - 0.81 * t) + 0.043 * sin(8.0 * a + 0.61 * t));
    vec2 q = p / (radius * outline);
    float r = length(q);
    float bulge = sqrt(max(1.0 - dot(q, q), 0.0));
    // Keep the mapping continuous outside the silhouette for screen-space filtering.
    vec2 surface = q / max(r, 1.0);
    vec4 nearInk = shellDots(vec3(surface, bulge), t, 0.0);
    vec4 farInk = shellDots(vec3(surface, -bulge), t + 0.37, 1.0);
    float edge = 1.0 - smoothstep(0.973, 1.006, r);
    nearInk.a *= edge;
    farInk.a *= edge * farSide * (1.0 - nearInk.a);
    float paper = backdrop.a * (1.0 - nearInk.a - farInk.a);
    float alpha = nearInk.a + farInk.a + paper;
    vec3 rgb = nearInk.rgb * nearInk.a + farInk.rgb * farInk.a + backdrop.rgb * paper;
    gl_FragColor = vec4(rgb / max(alpha, 0.0001), alpha);
}
