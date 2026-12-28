/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Cellular Reliquary",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"A continuously evolving cellular surface with rounded walls and independent warp and cell motion. Choose glossy gel or cracked ceramic with glowing pigment.",
  "INPUTS":[
    {"NAME":"ceramic","LABEL":"Surface/Cracked Ceramic","TYPE":"bool","DEFAULT":false},
    {"NAME":"cells","LABEL":"Cells/Scale","TYPE":"float","DEFAULT":4.65,"MIN":0.3,"MAX":75},
    {"NAME":"width","LABEL":"Cells/Wall Width","TYPE":"float","DEFAULT":0.19,"MIN":0.005,"MAX":0.88},
    {"NAME":"rounding","LABEL":"Cells/Corner Roundness","TYPE":"float","DEFAULT":0.16,"MIN":0.008,"MAX":0.58},
    {"NAME":"fluidWarp","LABEL":"Warp/Strength","TYPE":"float","DEFAULT":0.67,"MIN":0,"MAX":6},
    {"NAME":"warpScale","LABEL":"Warp/Scale","TYPE":"float","DEFAULT":0.53,"MIN":0.025,"MAX":4.5},
    {"NAME":"warpDetail","LABEL":"Warp/Detail","TYPE":"float","DEFAULT":0.29,"MIN":0,"MAX":1},
    {"NAME":"cracks","LABEL":"Surface/Crack Strength","TYPE":"float","DEFAULT":0.92,"MIN":0,"MAX":2.5},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.48,"MIN":-16,"MAX":16},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.1,"MIN":-160,"MAX":160},
    {"NAME":"warpRate","LABEL":"Motion/Warp Evolution","TYPE":"float","DEFAULT":0.78,"MIN":-10,"MAX":10},
    {"NAME":"cellRate","LABEL":"Motion/Cell Drift","TYPE":"float","DEFAULT":0.54,"MIN":-8,"MAX":8},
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

vec2 warpHash(vec3 p) {
    p = fract(p * vec3(0.1031, 0.1099, 0.1379));
    p += dot(p, p.yzx + 31.32);
    return fract((p.xx + p.yz) * p.zy);
}

vec2 warpNoise(vec3 p) {
    vec3 i = floor(p);
    vec3 f = fract(p);
    f = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    vec2 bottom = mix(mix(warpHash(i), warpHash(i + vec3(1,0,0)), f.x),
                      mix(warpHash(i + vec3(0,1,0)), warpHash(i + vec3(1,1,0)), f.x), f.y);
    vec2 top = mix(mix(warpHash(i + vec3(0,0,1)), warpHash(i + vec3(1,0,1)), f.x),
                   mix(warpHash(i + vec3(0,1,1)), warpHash(i + vec3(1,1,1)), f.x), f.y);
    return 2.0 * mix(bottom, top, f.z) - 1.0;
}

struct Cell {
    vec2 center;
    vec2 id;
    vec2 axis;
    float border;
    float tone;
};

vec2 siteOffset(vec2 random, float t) {
    // Each site interpolates through its own stream of positions at its own rate.
    float clock = t * mix(0.52, 1.24, random.x) + 25.0 * random.y;
    float index = floor(clock);
    float blend = smoothstep(0.0, 1.0, fract(clock));
    vec2 key = vec2(134.7 * random.x, 183.1 * random.y);
    vec2 from = hashCell(key + index * vec2(1.13, -2.37));
    vec2 to = hashCell(key + (index + 1.0) * vec2(1.13, -2.37));
    return 0.15 + 0.70 * mix(from, to, blend);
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
    float edge = 2.0;
    float reach = length(cell.center) + 2.0 * (nearest + rounding);
    for (int y = -2; y <= 2; ++y) {
        for (int x = -2; x <= 2; ++x) {
            if (x == 0 && y == 0) continue;
            vec2 id = cell.id + vec2(float(x), float(y));
            vec2 margin = max(abs(id + 0.5 - p) - 0.35, 0.0);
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
    float clock = TIME * speed;
    float driftTime = clock * cellRate + phase;
    float warpTime = clock * warpRate + phase;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    p *= cells;
    if (fluidWarp > 0.0) {
        vec3 q = vec3(warpScale * p, warpTime);
        vec2 large = warpNoise(q + vec3(5.3, -9.1, 17.8));
        vec2 angled = vec2(1.69 * q.x + 1.36 * q.y, 1.36 * q.x - 1.69 * q.y);
        vec2 detail = warpNoise(vec3(angled + 0.68 * large, warpTime * 1.47) - vec3(7.5, 1.7, 11.6));
        p += fluidWarp * (large + 0.65 * warpDetail * detail);
    }
    Cell cell = roundedCell(p + 7.42, driftTime);
    float aa = clamp(0.65 * fwidth(cell.border), 0.005, 0.13);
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
        Cell fracture = nearestCell(p * 4.3 + 0.29 * sin(p.yx * 4.3), driftTime * 0.30);
        float crack = 1.0 - smoothstep(0.012, 0.036 + aa, fracture.border);
        float pigment = smoothstep(0.14, 0.65, fracture.tone - 0.60 * length(cell.center)) * bowl;
        float pits = pow(0.5 + 0.5 * sin(p.x * 72.0 + 3.24 * cos(p.y * 59.0)), 4.0);
        float mineral = 0.65 + 0.35 * sin(dot(p, vec2(29.0, -23.6)) + 5.0 * sin(p.y * 15.0));
        vec3 clay = ceramicTint.rgb * (0.73 + 0.34 * rim * rimLight + 0.14 * mineral +
                                      0.12 * grain - 0.24 * pits * mineral);
        vec3 well = ceramicTint.rgb * (0.085 + 0.27 * rimLight) * (0.79 + 0.19 * mineral + 0.14 * grain);
        vec3 coals = emberTint.rgb * (0.63 + 0.49 * grain) * (1.0 - 0.94 * min(cracks * crack, 1.0));
        vec4 basin = mix(vec4(well, ceramicTint.a), vec4(coals, emberTint.a), pigment);
        result = mix(vec4(clay, ceramicTint.a), basin, inside);
    }
    gl_FragColor = vec4(clamp(result.rgb, 0.0, 1.0), result.a);
}
