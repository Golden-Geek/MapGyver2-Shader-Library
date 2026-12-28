/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Voxel Descent",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Fly through a stable field of rotating beveled cubes. Steer the camera and its travel independently, and tune the brushed metal, reflection, and inset faces.",
  "INPUTS":[
    {"NAME":"occupancy","LABEL":"Field/Occupancy","TYPE":"float","DEFAULT":0.49,"MIN":0,"MAX":1},
    {"NAME":"cubeSize","LABEL":"Field/Cube Size","TYPE":"float","DEFAULT":0.37,"MIN":0.025,"MAX":1.8},
    {"NAME":"sizeVariation","LABEL":"Field/Size Variation","TYPE":"float","DEFAULT":0.86,"MIN":0,"MAX":2},
    {"NAME":"jitter","LABEL":"Field/Position Variation","TYPE":"float","DEFAULT":0.47,"MIN":0,"MAX":1},
    {"NAME":"seed","LABEL":"Field/Seed","TYPE":"long","DEFAULT":12,"MIN":0},
    {"NAME":"cubeRotation","LABEL":"Rotation/Random Angles (deg)","TYPE":"float","DEFAULT":31,"MIN":0,"MAX":180},
    {"NAME":"cubeSpin","LABEL":"Rotation/Spin Speed (deg/s)","TYPE":"float","DEFAULT":11,"MIN":-360,"MAX":360},
    {"NAME":"spinPhase","LABEL":"Rotation/Spin Phase (deg)","TYPE":"float","DEFAULT":0,"MIN":-360,"MAX":360},
    {"NAME":"inlay","LABEL":"Surface/Inlay","TYPE":"float","DEFAULT":0.54,"MIN":0,"MAX":1},
    {"NAME":"metallic","LABEL":"Surface/Metallic","TYPE":"float","DEFAULT":0.79,"MIN":0,"MAX":1},
    {"NAME":"roughness","LABEL":"Surface/Roughness","TYPE":"float","DEFAULT":0.34,"MIN":0.035,"MAX":1},
    {"NAME":"bevelWidth","LABEL":"Surface/Bevel","TYPE":"float","DEFAULT":0.18,"MIN":0,"MAX":0.49},
    {"NAME":"brushing","LABEL":"Surface/Brushing","TYPE":"float","DEFAULT":0.32,"MIN":0,"MAX":1},
    {"NAME":"lightAngle","LABEL":"Surface/Light Angle (deg)","TYPE":"float","DEFAULT":-37,"MIN":-180,"MAX":180},
    {"NAME":"cameraX","LABEL":"Camera/Horizontal Position","TYPE":"float","DEFAULT":0.48,"MIN":-8192,"MAX":8192},
    {"NAME":"cameraY","LABEL":"Camera/Vertical Position","TYPE":"float","DEFAULT":0.54,"MIN":-8192,"MAX":8192},
    {"NAME":"phase","LABEL":"Motion/Depth Offset","TYPE":"float","DEFAULT":0.3,"MIN":-8192,"MAX":8192},
    {"NAME":"yaw","LABEL":"Camera/Yaw (deg)","TYPE":"float","DEFAULT":-5,"MIN":-180,"MAX":180},
    {"NAME":"pitch","LABEL":"Camera/Pitch (deg)","TYPE":"float","DEFAULT":-4,"MIN":-90,"MAX":90},
    {"NAME":"roll","LABEL":"Camera/Roll (deg)","TYPE":"float","DEFAULT":8,"MIN":-180,"MAX":180},
    {"NAME":"focalLength","LABEL":"Camera/Focal Length","TYPE":"float","DEFAULT":1.57,"MIN":0.15,"MAX":6},
    {"NAME":"viewDistance","LABEL":"Camera/View Distance","TYPE":"float","DEFAULT":43,"MIN":4,"MAX":120},
    {"NAME":"nearFade","LABEL":"Camera/Near Fade","TYPE":"float","DEFAULT":0.78,"MIN":0.08,"MAX":3.5},
    {"NAME":"speed","LABEL":"Motion/Travel Speed","TYPE":"float","DEFAULT":0.60,"MIN":-48,"MAX":48},
    {"NAME":"travelYaw","LABEL":"Motion/Travel Heading (deg)","TYPE":"float","DEFAULT":0,"MIN":-180,"MAX":180},
    {"NAME":"travelPitch","LABEL":"Motion/Travel Elevation (deg)","TYPE":"float","DEFAULT":0,"MIN":-90,"MAX":90},
    {"NAME":"sway","LABEL":"Motion/Sway","TYPE":"float","DEFAULT":0.6,"MIN":0,"MAX":4},
    {"NAME":"coolTint","LABEL":"Colors/Blue Metal","TYPE":"color","DEFAULT":[0.35,0.57,0.95,1]},
    {"NAME":"warmTint","LABEL":"Colors/Warm Metal","TYPE":"color","DEFAULT":[0.88,0.67,0.42,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.006,0.008,0.017,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec3 cellRandom(ivec3 id) {
    uvec3 bits = uvec3(id) * uvec3(1597334677u, 3812015801u, 2798796415u);
    uint mixed = bits.x ^ bits.y ^ bits.z ^ (uint(seed) * 2246822519u);
    uvec3 state = uvec3(mixed) + uvec3(0u, 286331153u, 2911926141u);
    state ^= state >> 16u;
    state *= 2246822519u;
    state ^= state >> 13u;
    state *= 3266489917u;
    state ^= state >> 16u;
    return vec3(state >> 8u) * (1.0 / 16777216.0);
}

vec3 direction(float heading, float elevation) {
    return vec3(sin(heading) * cos(elevation), sin(elevation), cos(heading) * cos(elevation));
}

mat3 rotation(vec3 angles) {
    vec3 s = sin(angles), c = cos(angles);
    mat3 x = mat3(vec3(1,0,0), vec3(0,c.x,s.x), vec3(0,-s.x,c.x));
    mat3 y = mat3(vec3(c.y,0,-s.y), vec3(0,1,0), vec3(s.y,0,c.y));
    mat3 z = mat3(vec3(c.z,s.z,0), vec3(-s.z,c.z,0), vec3(0,0,1));
    return z * y * x;
}

vec3 safeInverse(vec3 ray) {
    vec3 signs = mix(vec3(-1.0), vec3(1.0), step(vec3(0.0), ray));
    return signs / max(abs(ray), vec3(0.000001));
}

vec4 drawCube(vec3 delta, vec3 face, mat3 orientation, float aa, vec3 random, vec3 ray, vec3 key) {
    vec3 axes = abs(face);
    vec3 across = min(abs(delta), 1.0) * (1.0 - axes);
    float edge = max(across.x, max(across.y, across.z));
    vec3 bevel = smoothstep(vec3(1.0 - max(0.001, bevelWidth)), vec3(1.0), across) * sign(delta);
    vec3 localNormal = normalize(face + 1.04 * bevel);
    vec3 normal = orientation * localNormal;
    vec3 reflected = reflect(ray, normal);
    float diffuse = max(dot(normal, key), 0.0);
    float rim = pow(1.0 - clamp(dot(normal, -ray), 0.0, 1.0), 4.0);
    float temper = clamp(0.70 * random.z + 0.2 * face.y + 0.23 + 0.16 * face.x, 0.0, 1.0);
    vec4 metal = mix(coolTint, warmTint, temper);
    vec3 lightAcross = normalize(cross(key, vec3(0.0, 1.0, 0.0)));
    vec3 lightUp = cross(lightAcross, key);
    vec2 studio = vec2(dot(reflected, lightAcross), dot(reflected, lightUp)) /
                  mix(vec2(0.12, 0.48), vec2(0.59, 0.91), roughness);
    float softbox = exp2(-1.6 * dot(studio, studio)) * smoothstep(0.0, 0.58, dot(reflected, key));
    float bounce = pow(max(dot(reflected, normalize(vec3(0.73, 0.18, 0.66))), 0.0), mix(22.0, 1.5, roughness));
    float warmBounce = pow(max(dot(reflected, normalize(vec3(-0.49, -0.22, 0.84))), 0.0), mix(38.0, 2.8, roughness));
    float sky = smoothstep(-0.4, 0.51, reflected.y);
    float brush = sin(dot(delta * (1.0 - axes), vec3(56.0, 105.0, 87.0)) + 11.0 * random.y);
    brush *= brushing * (1.0 - smoothstep(0.003, 0.023, aa));
    float inset = 1.0 - smoothstep(0.48 - aa, 0.51 + aa, edge);
    float trim = (1.0 - smoothstep(0.013 + aa * 0.3, 0.033 + aa, abs(edge - 0.57))) *
                 (1.0 - smoothstep(0.09, 0.26, aa));
    vec3 reflectedColor = mix(vec3(0.76, 0.88, 1.0), metal.rgb, 0.87 * metallic);
    vec3 rgb = metal.rgb * ((0.09 + 0.69 * diffuse) * (1.0 - 0.64 * metallic) + 0.04);
    rgb += reflectedColor * (0.06 + 0.25 * sky + softbox * (1.07 - 0.42 * roughness) + 0.47 * rim);
    rgb += bounce * vec3(0.13, 0.32, 0.68) * (0.28 + 0.62 * metallic);
    rgb += warmBounce * vec3(0.58, 0.24, 0.058) * (0.23 + 0.66 * metallic);
    rgb *= (1.0 - 0.65 * inlay * inset) * (1.0 + 0.105 * brush);
    rgb += inlay * trim * (0.075 + 0.18 * diffuse + 0.20 * softbox) * mix(metal.rgb, vec3(0.91, 0.95, 1.0), 0.52);
    return vec4(clamp(rgb / (0.82 + 0.34 * rgb), 0.0, 1.0), metal.a);
}

void main() {
    float travel = TIME * speed;
    float travelAngle = radians(travelYaw);
    vec3 travelVector = direction(travelAngle, radians(travelPitch));
    vec3 travelRight = vec3(cos(travelAngle), 0.0, -sin(travelAngle));
    vec3 travelUp = cross(travelVector, travelRight);
    vec3 eye = vec3(cameraX, cameraY, phase) + travelVector * travel;
    eye += sway * (0.36 * sin(travel * 0.44) * travelRight + 0.33 * sin(travel * 0.32) * travelUp);
    float heading = radians(yaw), pitchAngle = radians(pitch), bank = radians(roll);
    vec3 forward = direction(heading, pitchAngle);
    vec3 right = vec3(cos(heading), 0.0, -sin(heading));
    vec3 up = cross(forward, right);
    float pixel = 2.0 / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) * pixel;
    vec2 plane = vec2(cos(bank) * p.x - sin(bank) * p.y, sin(bank) * p.x + cos(bank) * p.y);
    vec3 ray = normalize(focalLength * forward + plane.x * right + plane.y * up);
    float cone = 0.65 * pixel / length(vec3(plane, focalLength));
    float keyAngle = radians(lightAngle);
    vec3 key = normalize(vec3(sin(keyAngle), 0.83, -cos(keyAngle)));
    float spin = radians(TIME * cubeSpin + spinPhase);

    // Keep intersections relative to the camera's cell, with stable integer world IDs.
    ivec3 cellId = ivec3(floor(eye));
    vec3 cell = vec3(0.0);
    vec3 origin = fract(eye);
    vec3 inv = safeInverse(ray);
    vec3 stepDirection = sign(inv);
    vec3 nextPlane = (max(stepDirection, vec3(0.0)) - origin) * inv;
    vec4 result = vec4(0.0);
    for (int i = 0; i < 216; ++i) {
        vec3 random = cellRandom(cellId + ivec3(cell));
        float exitDepth = min(nextPlane.x, min(nextPlane.y, nextPlane.z));
        if (random.x < occupancy) {
            vec3 offset = 0.77 * jitter * (random - 0.5);
            vec3 center = cell + 0.5 + offset;
            vec3 angles = radians(cubeRotation) * (2.0 * random.zyx - 1.0);
            angles += spin * vec3(0.18 + 0.23 * random.x, 0.47 + 0.38 * random.z, -0.29 - 0.19 * random.y);
            mat3 orientation = rotation(angles);
            float boxWeight = max(0.035, 1.0 + sizeVariation * (1.12 * pow(random.y, 2.2) - 0.80));
            vec3 room = 0.5 - abs(offset);
            // Fit the circumscribed sphere inside the cell so every rotation uses the same size.
            float limit = 0.577350269 * min(room.x, min(room.y, room.z));
            float size = 0.91 * limit * (1.0 - exp(-2.7 * cubeSize * boxWeight));
            float pixelRadius = cone * max(0.08, dot(center - origin, ray));
            float feather = max(0.00001, min(limit - size, pixelRadius));
            mat3 inverseRotation = transpose(orientation);
            vec3 localRay = inverseRotation * ray;
            vec3 localEye = inverseRotation * (origin - center);
            vec3 localInv = safeInverse(localRay);
            vec3 mid = -localEye * localInv;
            vec3 margin = (size + feather) * abs(localInv);
            vec3 closePlane = mid - margin, farPlane = mid + margin;
            float closeT = max(closePlane.x, max(closePlane.y, closePlane.z));
            float farT = min(farPlane.x, min(farPlane.y, farPlane.z));
            if (farT > max(closeT, 0.0)) {
                vec3 inner = size * abs(localInv);
                vec3 sides = mid - inner, ends = mid + inner;
                float front = max(sides.x, max(sides.y, sides.z));
                float rear = min(ends.x, min(ends.y, ends.z));
                float span = farT - closeT;
                float coverage = smoothstep(-1.0, 1.0, (rear - front) / max(0.000001, span - (rear - front)));
                coverage *= min(1.0, size * size / max(0.00000001, pixelRadius * pixelRadius));
                float distance = clamp(front, max(closeT, 0.0), farT);
                coverage *= smoothstep(0.025, nearFade, distance) *
                            (1.0 - smoothstep(0.46 * viewDistance, viewDistance, distance));
                if (coverage > 0.0001) {
                    vec3 axis = sides.x >= max(sides.y, sides.z) ? vec3(1,0,0) :
                                (sides.y >= sides.z ? vec3(0,1,0) : vec3(0,0,1));
                    vec4 cube = drawCube((localEye + localRay * distance) / size, -axis * sign(localInv),
                                         orientation, clamp(feather / size, 0.002, 0.35), random, ray, key);
                    cube.a *= coverage * (1.0 - result.a);
                    result += vec4(cube.rgb * cube.a, cube.a);
                    if (result.a >= 0.998) break;
                }
            }
        }
        if (exitDepth >= viewDistance) break;
        vec3 crossed = step(nextPlane, vec3(exitDepth));
        nextPlane += crossed * abs(inv);
        cell += crossed * stepDirection;
    }
    result += vec4(backdrop.rgb * backdrop.a, backdrop.a) * (1.0 - result.a);
    gl_FragColor = vec4(result.rgb / max(result.a, 0.0001), result.a);
}
