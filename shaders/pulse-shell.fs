/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Pulse Shell",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"A breathing shell of incandescent dots with separate spin, fold, and color motion. Shape its lobes, stretch the dots, and reveal the far side through the front.",
  "INPUTS":[
    {"NAME":"radius","LABEL":"Form/Size","TYPE":"float","DEFAULT":0.73,"MIN":0.035,"MAX":4},
    {"NAME":"stretch","LABEL":"Form/Stretch","TYPE":"float","DEFAULT":1,"MIN":0.15,"MAX":5},
    {"NAME":"center","LABEL":"Form/Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[-0.5,-0.5],"MAX":[1.5,1.5]},
    {"NAME":"fold","LABEL":"Form/Fold Depth","TYPE":"float","DEFAULT":0.69,"MIN":0,"MAX":4.5},
    {"NAME":"lobes","LABEL":"Form/Lobes","TYPE":"long","DEFAULT":5,"MIN":1,"MAX":30},
    {"NAME":"pleats","LABEL":"Form/Surface Pleats","TYPE":"float","DEFAULT":1,"MIN":0,"MAX":4},
    {"NAME":"tilt","LABEL":"Form/Tilt (deg)","TYPE":"float","DEFAULT":32,"MIN":-180,"MAX":180},
    {"NAME":"columns","LABEL":"Dots/Columns","TYPE":"long","DEFAULT":104,"MIN":1},
    {"NAME":"rows","LABEL":"Dots/Rows","TYPE":"long","DEFAULT":56,"MIN":1},
    {"NAME":"dotSize","LABEL":"Dots/Size","TYPE":"float","DEFAULT":0.23,"MIN":0,"MAX":0.95},
    {"NAME":"dotAspect","LABEL":"Dots/Aspect","TYPE":"float","DEFAULT":1,"MIN":0.18,"MAX":5},
    {"NAME":"dotVariation","LABEL":"Dots/Size Variation","TYPE":"float","DEFAULT":1,"MIN":0,"MAX":2},
    {"NAME":"farSide","LABEL":"Dots/Far Side","TYPE":"float","DEFAULT":0.22,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.53,"MIN":-18,"MAX":18},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.8,"MIN":-100,"MAX":100},
    {"NAME":"spinRate","LABEL":"Motion/Spin Rate","TYPE":"float","DEFAULT":1,"MIN":-8,"MAX":8},
    {"NAME":"foldRate","LABEL":"Motion/Fold Rate","TYPE":"float","DEFAULT":1,"MIN":-10,"MAX":10},
    {"NAME":"foldPhase","LABEL":"Motion/Fold Phase","TYPE":"float","DEFAULT":0,"MIN":-100,"MAX":100},
    {"NAME":"breathe","LABEL":"Motion/Breathing","TYPE":"float","DEFAULT":0.16,"MIN":0,"MAX":2.5},
    {"NAME":"colorRate","LABEL":"Motion/Color Rate","TYPE":"float","DEFAULT":1,"MIN":-8,"MAX":8},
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

vec4 shellDots(vec3 n, float spin, float folding, float colorTime, float back) {
    n.xz = turn(n.xz, 0.39 * spin + fold * 0.55 * sin(3.0 * n.y + folding));
    n.yz = turn(n.yz, radians(tilt) + 0.39 * sin(0.52 * spin));
    float longitude = atan(n.z, n.x + 0.000001);
    float latitude = asin(clamp(n.y, -0.99999, 0.99999));
    float crease = sin(3.0 * longitude + 4.0 * n.y + folding) *
                   cos(3.8 * n.y - 0.7 * folding + 0.65 * cos(4.0 * longitude));
    vec2 surface = vec2(longitude / TAU, latitude / (0.5 * TAU));
    vec2 folded = surface + pleats * fold * crease * vec2(0.035, 0.041);
    vec2 density = max(vec2(float(columns), float(rows)), vec2(1.0));
    vec2 grid = folded * density;
    vec2 cell = fract(grid + 0.5) - 0.5;
    vec2 dx = dFdx(folded), dy = dFdy(folded);
    // Remove the longitude seam before scaling the footprint into dot cells.
    dx.x -= round(dFdx(surface.x));
    dy.x -= round(dFdy(surface.x));
    vec2 footprint = max(abs(dx), abs(dy)) * density;
    float aspect = sqrt(dotAspect);
    vec2 metric = vec2(1.0 / aspect, aspect);
    float aa = clamp(0.62 * length(footprint * metric), 0.006, 0.30);
    float rim = sqrt(max(1.0 - n.y * n.y, 0.0));
    float size = dotSize * (1.0 + dotVariation * mix(-0.32, 0.15, smoothstep(-0.65, 0.65, crease)));
    float dots = 1.0 - smoothstep(max(0.0, size - aa), size + aa, length(cell * metric));
    // Average unresolved dot columns and rows independently to avoid moire at high counts.
    vec2 averaged = clamp(2.0 * size / metric, 0.0, 1.0);
    vec2 crossSection = sqrt(max(vec2(0.0), size * size - pow(abs(cell * metric), vec2(2.0))));
    vec2 unresolved = smoothstep(vec2(0.46), vec2(1.25), footprint);
    float columnMean = min(1.0, 2.0 * crossSection.y / metric.x);
    float rowMean = min(1.0, 2.0 * crossSection.x / metric.y);
    float dotMean = averaged.x * averaged.y * mix(0.7854, 1.0, min(averaged.x, averaged.y));
    dots = mix(mix(dots, columnMean, unresolved.x), mix(rowMean, dotMean, unresolved.x), unresolved.y);
    dots *= smoothstep(0.0, max(0.015, 0.54 * aa), size);
    float wave = 0.5 + 0.5 * sin(6.0 * n.y - 2.0 * n.z + 0.7 * colorTime + 2.1 * crease);
    float heat = clamp(0.23 + 0.53 * wave + 0.39 * crease, 0.0, 1.0);
    vec4 ink = mix(mix(shadowTint, foldTint, smoothstep(0.08, 0.65, heat)),
                   crestTint, smoothstep(0.60, 1.0, heat));
    ink.rgb *= mix(0.44, 1.0, smoothstep(0.0, 0.82, wave)) * (1.0 - 0.31 * back);
    ink.a *= dots * smoothstep(0.03, 0.19, rim);
    return ink;
}

void main() {
    float clock = TIME * speed;
    float spin = clock * spinRate + phase;
    float folding = clock * foldRate + phase + foldPhase;
    float colorTime = clock * colorRate + phase;
    vec2 p = 2.0 * (gl_FragCoord.xy - center * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    p.x /= stretch;
    float a = atan(p.y, p.x + 0.000001);
    float breathing = 0.25 * breathe * sin(0.57 * folding);
    float shape = 0.107 * cos(float(lobes) * a + folding + 0.40 * sin(3.0 * a - folding)) +
                  0.11 * sin(3.0 * a - 0.81 * folding) + 0.043 * sin((float(lobes) + 3.0) * a + 0.61 * folding);
    float outline = exp(breathing + fold * shape);
    vec2 q = p / (radius * outline);
    float r = length(q);
    float bulge = sqrt(max(1.0 - dot(q, q), 0.0));
    // Keep the mapping continuous outside the silhouette for screen-space filtering.
    vec2 surface = q / max(r, 1.0);
    vec4 nearInk = shellDots(vec3(surface, bulge), spin, folding, colorTime, 0.0);
    vec4 farInk = shellDots(vec3(surface, -bulge), spin + 0.37, folding + 0.37, colorTime, 1.0);
    float edgeAA = max(0.014, 0.75 * fwidth(r));
    float edge = 1.0 - smoothstep(1.0 - edgeAA, 1.0 + edgeAA, r);
    nearInk.a *= edge;
    farInk.a *= edge * farSide * (1.0 - nearInk.a);
    float paper = backdrop.a * (1.0 - nearInk.a - farInk.a);
    float alpha = nearInk.a + farInk.a + paper;
    vec3 rgb = nearInk.rgb * nearInk.a + farInk.rgb * farInk.a + backdrop.rgb * paper;
    gl_FragColor = vec4(rgb / max(alpha, 0.0001), alpha);
}
