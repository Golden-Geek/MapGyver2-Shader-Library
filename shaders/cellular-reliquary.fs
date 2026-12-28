/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Cellular Reliquary",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"A slowly shifting tessellation with rounded walls. Choose glossy colored gel or cracked ceramic with dark wells and glowing pigment.",
  "INPUTS":[
    {"NAME":"ceramic","LABEL":"Surface/Cracked Ceramic","TYPE":"bool","DEFAULT":false},
    {"NAME":"cells","LABEL":"Cells/Scale","TYPE":"float","DEFAULT":4.65,"MIN":1.7,"MAX":18},
    {"NAME":"width","LABEL":"Cells/Wall Width","TYPE":"float","DEFAULT":0.19,"MIN":0.045,"MAX":0.40},
    {"NAME":"fluidWarp","LABEL":"Cells/Warp","TYPE":"float","DEFAULT":0.67,"MIN":0,"MAX":1.6},
    {"NAME":"cracks","LABEL":"Surface/Crack Strength","TYPE":"float","DEFAULT":0.92,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.48,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.1,"MIN":0,"MAX":6.283185},
    {"NAME":"gelTint","LABEL":"Colors/Gel","TYPE":"color","DEFAULT":[0.035,0.83,0.96,1]},
    {"NAME":"wallTint","LABEL":"Colors/Gel Wall","TYPE":"color","DEFAULT":[0.012,0.016,0.025,1]},
    {"NAME":"ceramicTint","LABEL":"Colors/Ceramic","TYPE":"color","DEFAULT":[0.83,0.88,0.84,1]},
    {"NAME":"emberTint","LABEL":"Colors/Pigment","TYPE":"color","DEFAULT":[0.96,0.17,0.048,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec2 hashCell(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    q += dot(q, q.yzx + 33.33);
    return fract((q.xx + q.yz) * q.zy);
}

struct Cell {
    vec2 center;
    vec2 id;
    vec2 axis;
    float border;
    float tone;
};

vec2 siteOffset(vec2 random, float t) {
    return 0.5 + 0.35 * cos(6.283185 * random + t * vec2(0.91, 0.76));
}

Cell nearestCell(vec2 p, float t) {
    vec2 base = floor(p);
    vec2 random = hashCell(base);
    vec2 nearSite = base + siteOffset(random, t) - p;
    float first = dot(nearSite, nearSite), second = 8.0;
    vec2 nearId = base, otherSite = vec2(0.0);
    float tone = random.y;
    for (int y = -2; y <= 2; ++y) {
        for (int x = -2; x <= 2; ++x) {
            if (x == 0 && y == 0) continue;
            vec2 id = base + vec2(float(x), float(y));
            vec2 margin = max(abs(id + 0.5 - p) - 0.35, 0.0);
            if (dot(margin, margin) >= second) continue;
            random = hashCell(id);
            vec2 v = id + siteOffset(random, t) - p;
            float d = dot(v, v);
            if (d < first) {
                second = first;
                otherSite = nearSite;
                first = d;
                nearSite = v;
                nearId = id;
                tone = random.y;
            } else if (d < second) {
                second = d;
                otherSite = v;
            }
        }
    }
    vec2 axis = otherSite - nearSite;
    float separation = max(length(axis), 0.001);
    return Cell(nearSite, nearId, axis / separation, (second - first) / (2.0 * separation), tone);
}

Cell roundedCell(vec2 p, float t) {
    Cell cell = nearestCell(p, t);
    vec2 site = p + cell.center;
    float nearest = cell.border;
    vec2 direction = cell.axis;
    // Blend bisectors near a corner to make a continuous curved bevel.
    const float rounding = 0.16;
    float edge = 2.0;
    for (int y = -2; y <= 2; ++y) {
        for (int x = -2; x <= 2; ++x) {
            if (x == 0 && y == 0) continue;
            vec2 id = cell.id + vec2(float(x), float(y));
            vec2 margin = max(abs(id + 0.5 - p) - 0.35, 0.0);
            float reach = length(cell.center) + 2.0 * (nearest + rounding);
            if (dot(margin, margin) > reach * reach) continue;
            vec2 difference = id + siteOffset(hashCell(id), t) - site;
            float spacing = max(length(difference), 0.001);
            vec2 normal = difference / spacing;
            float border = 0.5 * spacing + dot(cell.center, normal);
            float blend = clamp(0.5 + 0.5 * (edge - border) / rounding, 0.0, 1.0);
            direction = mix(direction, normal, blend);
            edge = mix(edge, border, blend) - rounding * blend * (1.0 - blend);
        }
    }
    cell.axis = direction;
    cell.border = edge;
    return cell;
}

void main() {
    float t = TIME * speed + phase;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    p *= cells;
    p += fluidWarp * vec2(sin(p.y * 0.92 + 0.61 * t + 0.41 * cos(p.x)),
                          cos(p.x * 1.05 - 0.52 * t + 0.32 * sin(p.y)));
    Cell cell = roundedCell(p + 7.42, t * 0.54);
    float aa = clamp(0.65 * fwidth(cell.border), 0.005, 0.075);
    float cellWidth = width * mix(0.39, 0.62, cell.tone);
    float inside = smoothstep(cellWidth - aa, cellWidth + aa, cell.border);
    float bowl = smoothstep(cellWidth * 0.66, cellWidth + 0.18, cell.border);
    float rim = smoothstep(cellWidth * 0.53, cellWidth, cell.border) *
                (1.0 - smoothstep(cellWidth, cellWidth + 0.078, cell.border));
    vec2 towardLight = normalize(vec2(-0.51, 0.86));
    float rimLight = 0.25 + 0.75 * max(0.0, dot(cell.axis, towardLight));
    float grain = hashCell(floor(gl_FragCoord.xy)).x;
    vec4 result;
    if (!ceramic) {
        vec3 n = normalize(vec3(-2.2 * cell.center + 0.74 * rim * cell.axis, 0.58 + 0.48 * bowl));
        float gloss = pow(max(dot(n, normalize(vec3(-0.45, 0.61, 0.65))), 0.0), 38.0);
        float soft = pow(max(dot(n, normalize(vec3(0.58, -0.39, 0.73))), 0.0), 9.0);
        float lobe = smoothstep(0.0, 0.74, dot(n.xy, towardLight));
        vec3 gel = gelTint.rgb * (0.12 + 0.65 * bowl + 0.27 * lobe) * mix(0.74, 1.13, cell.tone);
        gel += (0.89 * gloss + 0.16 * soft) * vec3(0.68, 0.97, 1.0);
        vec3 rubber = wallTint.rgb * (0.66 + 2.3 * rim * rimLight + 0.14 * grain);
        result = mix(vec4(rubber, wallTint.a), vec4(gel, gelTint.a), inside);
    } else {
        Cell fracture = nearestCell(p * 4.3 + 0.29 * sin(p.yx * 4.3), t * 0.16);
        float crack = 1.0 - smoothstep(0.012, 0.036 + aa, fracture.border);
        float pigment = smoothstep(0.14, 0.65, fracture.tone - 0.60 * length(cell.center)) * bowl;
        float pits = pow(0.5 + 0.5 * sin(p.x * 72.0 + 3.24 * cos(p.y * 59.0)), 4.0);
        float mineral = 0.65 + 0.35 * sin(dot(p, vec2(29.0, -23.6)) + 5.0 * sin(p.y * 15.0));
        vec3 clay = ceramicTint.rgb * (0.73 + 0.34 * rim * rimLight + 0.14 * mineral +
                                      0.12 * grain - 0.24 * pits * mineral);
        vec3 well = ceramicTint.rgb * (0.085 + 0.27 * rimLight) * (0.79 + 0.19 * mineral + 0.14 * grain);
        vec3 coals = emberTint.rgb * (0.63 + 0.49 * grain) * (1.0 - cracks * 0.94 * crack);
        vec4 basin = mix(vec4(well, ceramicTint.a), vec4(coals, emberTint.a), pigment);
        result = mix(vec4(clay, ceramicTint.a), basin, inside);
    }
    gl_FragColor = vec4(clamp(result.rgb, 0.0, 1.0), result.a);
}
