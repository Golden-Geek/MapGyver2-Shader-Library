/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Voxel Descent",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Glide through a three-dimensional field of beveled cubes, from close geometric blocks to tiny metallic points in the distance.",
  "INPUTS":[
    {"NAME":"occupancy","LABEL":"Field/Occupancy","TYPE":"float","DEFAULT":0.49,"MIN":0.05,"MAX":1},
    {"NAME":"cubeSize","LABEL":"Field/Cube Size","TYPE":"float","DEFAULT":0.37,"MIN":0.12,"MAX":0.90},
    {"NAME":"sizeVariation","LABEL":"Field/Size Variation","TYPE":"float","DEFAULT":0.86,"MIN":0,"MAX":1},
    {"NAME":"seed","LABEL":"Field/Seed","TYPE":"long","DEFAULT":12,"MIN":0,"MAX":999},
    {"NAME":"inlay","LABEL":"Surface/Inlay","TYPE":"float","DEFAULT":0.54,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Travel Speed","TYPE":"float","DEFAULT":0.60,"MIN":-5,"MAX":5},
    {"NAME":"phase","LABEL":"Motion/Depth Offset","TYPE":"float","DEFAULT":0.3,"MIN":-30,"MAX":30},
    {"NAME":"sway","LABEL":"Motion/Sway","TYPE":"float","DEFAULT":0.6,"MIN":0,"MAX":1},
    {"NAME":"coolTint","LABEL":"Colors/Blue Metal","TYPE":"color","DEFAULT":[0.35,0.57,0.95,1]},
    {"NAME":"warmTint","LABEL":"Colors/Warm Metal","TYPE":"color","DEFAULT":[0.88,0.67,0.42,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.006,0.008,0.017,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec3 cellRandom(vec3 p) {
    vec3 q = fract((p + float(seed) * vec3(0.85, 0.37, 0.62)) * vec3(0.1031, 0.11369, 0.13787));
    q += dot(q, q.yxz + 19.19);
    return fract((q.xxy + q.yxx) * q.zyx);
}

vec4 drawCube(vec3 delta, vec3 axes, float halfSize, float distance, vec3 random) {
    vec3 face = axes * sign(delta);
    vec3 across = abs(delta / halfSize) * (1.0 - axes);
    float edge = max(across.x, max(across.y, across.z));
    float aa = clamp(distance * 1.15 / (halfSize * min(RENDERSIZE.x, RENDERSIZE.y)), 0.003, 0.28);
    float bevel = smoothstep(0.84 - aa, 0.96 + aa, edge);
    vec3 bevelDirection = vec3(smoothstep(0.75, 1.0, across.x), smoothstep(0.75, 1.0, across.y),
                               smoothstep(0.75, 1.0, across.z)) * sign(delta);
    vec3 n = normalize(face + 0.78 * bevelDirection);
    vec3 light = normalize(vec3(-0.55, 0.76, -0.39));
    float diffuse = max(dot(n, light), 0.0);
    float metalMix = clamp(0.31 + 0.38 * random.z + 0.32 * n.x - 0.32 * n.y, 0.0, 1.0);
    vec4 metal = mix(coolTint, warmTint, metalMix);
    float fill = 1.0 - smoothstep(0.43 - aa, 0.55 + aa, edge);
    float etched = (1.0 - smoothstep(0.026, 0.052 + aa, abs(edge - 0.62))) * (1.0 - aa * 2.7);
    float depthLight = 0.55 + 0.58 * sin(distance * 0.31 + random.y * 2.8);
    vec3 rgb = metal.rgb * (0.38 + 0.62 * diffuse + bevel * (0.20 + 0.28 * diffuse));
    rgb *= 1.0 - 0.56 * inlay * fill * (0.4 + 0.6 * random.y);
    rgb += inlay * etched * (0.13 + 0.18 * diffuse) * mix(metal.rgb, vec3(0.91, 0.95, 1.0), 0.55);
    rgb += 0.11 * max(depthLight, 0.0) * bevel;
    return vec4(rgb, metal.a);
}

void main() {
    float t = TIME * speed + phase;
    vec2 p = (2.0 * gl_FragCoord.xy - RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 eye = vec3(vec2(0.48, 0.54) + sway * vec2(0.33 * cos(t * 0.24), 0.35 * sin(t * 0.32)),
                    mod(t, 2048.0));
    float roll = 0.13 + 0.10 * sway * sin(t * 0.21);
    vec2 view = vec2(cos(roll) * p.x - sin(roll) * p.y, sin(roll) * p.x + cos(roll) * p.y);
    vec3 ray = normalize(vec3(view - vec2(0.15, 0.12) - 0.16 * (eye.xy - 0.5), 1.57));
    // Test only the cube in the current cell, then advance to the next grid boundary.
    vec3 stepDirection = mix(vec3(-1.0), vec3(1.0), step(vec3(0.0), ray));
    vec3 inv = stepDirection / max(abs(ray), vec3(0.00001));
    vec3 cell = floor(eye);
    vec3 nextPlane = (cell + max(stepDirection, vec3(0.0)) - eye) * inv;
    float entry = 0.0;
    vec4 result = backdrop;
    for (int i = 0; i < 62; ++i) {
        vec3 random = cellRandom(vec3(cell.xy, mod(cell.z, 2048.0)));
        vec3 offset = 0.39 * (random - 0.5);
        vec3 center = cell + 0.5 + offset;
        float size = 0.49 * cubeSize * mix(1.0, 0.22 + 1.06 * pow(random.y, 2.6), sizeVariation);
        size = min(size, 0.49 - max(abs(offset.x), max(abs(offset.y), abs(offset.z))));
        float exitDepth = min(nextPlane.x, min(nextPlane.y, nextPlane.z));
        float nearClearance = 0.94 * (1.0 - smoothstep(0.0, 5.0, entry));
        if (random.x < occupancy && length(center.xy - eye.xy) > nearClearance) {
            vec3 relative = (center - eye) * inv;
            vec3 margin = size * abs(inv);
            vec3 nearPlane = relative - margin;
            vec3 farPlane = relative + margin;
            float front = max(nearPlane.x, max(nearPlane.y, nearPlane.z));
            float rear = min(farPlane.x, min(farPlane.y, farPlane.z));
            if (front < rear && front > max(0.87, entry) && front < exitDepth) {
                vec3 normalAxis = nearPlane.x >= max(nearPlane.y, nearPlane.z) ? vec3(1,0,0) :
                                  (nearPlane.y >= nearPlane.z ? vec3(0,1,0) : vec3(0,0,1));
                vec4 cube = drawCube(eye + ray * front - center, normalAxis, size, front, random);
                cube.a *= 1.0 - 0.87 * smoothstep(9.0, 38.0, front);
                cube.rgb *= 0.44 + 0.56 * exp(-0.027 * front);
                float behind = backdrop.a * (1.0 - cube.a);
                result.a = cube.a + behind;
                result.rgb = (cube.rgb * cube.a + backdrop.rgb * behind) / max(result.a, 0.0001);
                break;
            }
        }
        if (exitDepth >= 43.0) break;
        vec3 crossed = step(nextPlane, vec3(exitDepth));
        nextPlane += crossed * abs(inv);
        cell += crossed * stepDirection;
        entry = exitDepth;
    }
    gl_FragColor = result;
}
