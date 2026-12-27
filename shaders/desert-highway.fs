/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Desert Highway",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"A retro highway winds through warm sand, layered mesas, and saguaro silhouettes. Steer toward a striped desert sunset.",
  "INPUTS":[
    {"NAME":"roadWidth","LABEL":"Highway/Width","TYPE":"float","DEFAULT":1.85,"MIN":0.45,"MAX":4.5},
    {"NAME":"curve","LABEL":"Highway/Curve","TYPE":"float","DEFAULT":0.74,"MIN":-2.8,"MAX":2.8},
    {"NAME":"dashSpacing","LABEL":"Highway/Dash Spacing","TYPE":"float","DEFAULT":2.8,"MIN":0.4,"MAX":13},
    {"NAME":"laneMarkers","LABEL":"Highway/Center Markings","TYPE":"bool","DEFAULT":true},
    {"NAME":"asphalt","LABEL":"Highway/Asphalt","TYPE":"color","DEFAULT":[0.035,0.023,0.051,1]},
    {"NAME":"paint","LABEL":"Highway/Paint","TYPE":"color","DEFAULT":[1,0.66,0.29,1]},
    {"NAME":"mesaHeight","LABEL":"Desert/Mesa Height","TYPE":"float","DEFAULT":2.86,"MIN":0,"MAX":5.5},
    {"NAME":"mesaSpread","LABEL":"Desert/Mesa Spread","TYPE":"float","DEFAULT":0.82,"MIN":0.3,"MAX":1.8},
    {"NAME":"sandDetail","LABEL":"Desert/Sand Detail","TYPE":"float","DEFAULT":0.49,"MIN":0,"MAX":1.35},
    {"NAME":"cacti","LABEL":"Desert/Cacti","TYPE":"bool","DEFAULT":true},
    {"NAME":"sand","LABEL":"Colors/Sand","TYPE":"color","DEFAULT":[0.49,0.204,0.083,1]},
    {"NAME":"rock","LABEL":"Colors/Mesa","TYPE":"color","DEFAULT":[0.28,0.072,0.092,1]},
    {"NAME":"mirage","LABEL":"Colors/Horizon","TYPE":"color","DEFAULT":[0.75,0.27,0.17,1]},
    {"NAME":"sky","LABEL":"Colors/Sky","TYPE":"color","DEFAULT":[0.102,0.057,0.155,1]},
    {"NAME":"sunTint","LABEL":"Sun/Color","TYPE":"color","DEFAULT":[1,0.62,0.21,1]},
    {"NAME":"sunSize","LABEL":"Sun/Size","TYPE":"float","DEFAULT":0.116,"MIN":0,"MAX":0.31},
    {"NAME":"sunBands","LABEL":"Sun/Bands","TYPE":"long","DEFAULT":8,"MIN":0},
    {"NAME":"height","LABEL":"Camera/Height","TYPE":"float","DEFAULT":1.28,"MIN":0.35,"MAX":4.5},
    {"NAME":"truck","LABEL":"Camera/Lateral Position","TYPE":"float","DEFAULT":0,"MIN":-4,"MAX":4},
    {"NAME":"yaw","LABEL":"Camera/Yaw (deg)","TYPE":"float","DEFAULT":0,"MIN":-52,"MAX":52},
    {"NAME":"pitch","LABEL":"Camera/Pitch (deg)","TYPE":"float","DEFAULT":0,"MIN":-24,"MAX":24},
    {"NAME":"horizon","LABEL":"Camera/Horizon","TYPE":"float","DEFAULT":0.60,"MIN":0.15,"MAX":0.88},
    {"NAME":"roll","LABEL":"Camera/Roll (deg)","TYPE":"float","DEFAULT":0,"MIN":-75,"MAX":75},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.56,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Position","TYPE":"float","DEFAULT":0.8,"MIN":0,"MAX":100},
    {"NAME":"grain","LABEL":"Finish/Grain","TYPE":"float","DEFAULT":0.026,"MIN":0,"MAX":0.16},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"steering","LABEL":"Interaction/Steering Amount","TYPE":"float","DEFAULT":0.62,"MIN":0,"MAX":1}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float roadCenter(float z) {
    return curve * (sin(0.20 * z) + 0.39 * sin(0.37 * z + 0.82));
}

float sandNoise(vec2 p) {
    vec3 n = fract(vec3(p.xyx) * vec3(0.1031, 0.11369, 0.13787));
    n += dot(n, n.yzx + 31.32);
    return fract((n.x + n.y) * n.z);
}

float plateau(float x, float center, float span, float tall) {
    float q = abs(x - center) / span;
    float cap = 1.0 - smoothstep(0.51, 1.0, q);
    float uneven = 0.018 * sin(7.5 * x) + 0.021 * cos(2.4 * x);
    return max(0.0, tall * cap * (1.0 + uneven));
}

float capsule(vec2 p, vec2 a, vec2 b, float radius) {
    vec2 d = b - a;
    return length(p - a - d * clamp(dot(p - a, d) / dot(d, d), 0.0, 1.0)) - radius;
}

float saguaro(vec2 p, float pixelWidth) {
    float trunk = capsule(p, vec2(0.0, 0.035), vec2(0.0, 0.93), 0.052);
    float leftElbow = capsule(p, vec2(-0.02, 0.39), vec2(-0.19, 0.46), 0.034);
    float leftArm = capsule(p, vec2(-0.19, 0.46), vec2(-0.19, 0.68), 0.035);
    float rightElbow = capsule(p, vec2(0.0, 0.58), vec2(0.19, 0.64), 0.032);
    float rightArm = capsule(p, vec2(0.19, 0.64), vec2(0.19, 0.82), 0.032);
    float d = min(trunk, min(min(leftElbow, leftArm), min(rightElbow, rightArm)));
    return 1.0 - smoothstep(-pixelWidth, pixelWidth, d);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    float aspect = RENDERSIZE.x / RENDERSIZE.y;
    float pixel = 1.0 / RENDERSIZE.y;
    vec2 cursor = (pointerPosition - 0.5) * steering;
    float heading = radians(yaw + 55.0 * cursor.x);
    float tilt = radians(pitch + 31.0 * cursor.y);
    float rotation = radians(roll);
    vec3 forward = vec3(sin(heading) * cos(tilt), sin(tilt), cos(heading) * cos(tilt));
    vec3 side = vec3(cos(heading), 0.0, -sin(heading));
    vec3 up = cross(forward, side);
    vec2 lens = vec2((uv.x - 0.5) * aspect, uv.y - horizon);
    vec2 rotated = vec2(cos(rotation) * lens.x - sin(rotation) * lens.y,
                        sin(rotation) * lens.x + cos(rotation) * lens.y);
    vec3 ray = 1.1 * forward + rotated.x * side + rotated.y * up;
    float travel = 5.2 * (TIME * speed + phase);
    float origin = roadCenter(travel) + truck;

    float haze = exp(-8.5 * abs(ray.y));
    vec3 rgb = mix(sky.rgb * (0.67 + 0.41 * uv.y), mirage.rgb, 0.72 * haze);
    if (sunSize > 0.0) {
        vec2 sunLoc = rotated - vec2(0.13 - 0.45 * sin(heading), 0.11 - 0.52 * sin(tilt));
        float radius = length(sunLoc);
        float disc = 1.0 - smoothstep(sunSize - pixel, sunSize + pixel, radius);
        float stripe = 1.0;
        if (sunBands > 0) {
            float scale = float(sunBands) / max(0.001, sunSize);
            float cutoff = mix(0.49, 0.08, smoothstep(-sunSize, 0.65 * sunSize, sunLoc.y));
            float band = smoothstep(cutoff - scale * pixel, cutoff + scale * pixel, fract(scale * (sunLoc.y + sunSize)));
            stripe = mix(band, 1.0 - cutoff, smoothstep(0.24, 0.96, scale * pixel));
        }
        rgb += sunTint.rgb * 0.21 * exp(-4.4 * radius / sunSize);
        vec3 sun = mix(sunTint.rgb * 0.83, min(vec3(1.0), sunTint.rgb + 0.34), smoothstep(-sunSize, sunSize, sunLoc.y));
        rgb = mix(rgb, sun, stripe * disc * sunTint.a);
    }

    if (ray.z > 0.025 && ray.y < -0.003) {
        float distance = -height / ray.y;
        vec2 pos = vec2(origin, travel) + ray.xz * distance;
        float projected = 1.1 / max(0.55, distance);
        float offset = pos.x - roadCenter(pos.y);
        float shoulder = abs(offset) - roadWidth * 0.5;
        float dust = 0.53 + 0.24 * sin(1.37 * pos.x + sin(0.39 * pos.y))
                   + 0.23 * cos(0.91 * pos.y - 0.64 * pos.x);
        float ripple = sin(17.0 * pos.y + 3.2 * sin(1.4 * pos.x) + 6.0 * pos.x);
        float rippleFade = exp(-0.083 * distance);
        vec3 desert = sand.rgb * (0.66 + sandDetail * (0.66 * dust + 0.16 * ripple * rippleFade));
        desert += paint.rgb * 0.11 * exp(-3.3 * abs(shoulder));
        float edge = 1.0 - smoothstep(-pixel, pixel, shoulder * projected);
        float edgeLine = 1.0 - smoothstep(0.001, 0.001 + pixel, abs(shoulder + 0.095) * projected);
        float dash = fract(pos.y / dashSpacing);
        float dashAA = min(0.43, pixel * distance * distance / (dashSpacing * height));
        float dashShape = smoothstep(0.06, 0.06 + dashAA, dash) * (1.0 - smoothstep(0.49, 0.49 + dashAA, dash));
        float center = laneMarkers ? dashShape * (1.0 - smoothstep(0.0015, 0.0015 + pixel, abs(offset) * projected)) : 0.0;
        float grit = 0.89 + 0.11 * cos(28.0 * offset) * rippleFade;
        vec3 pavement = asphalt.rgb * grit + paint.rgb * (0.64 * edgeLine + 0.94 * center);
        vec3 ground = mix(desert, pavement, edge);
        rgb = mix(rgb, mix(mirage.rgb * 0.68, ground, exp(-0.021 * distance)),
                  1.0 - smoothstep(85.0, 145.0, distance));
    }

    if (ray.z > 0.025) {
        // Layered sandstone silhouettes and their strata sit on the same ground as the road.
        float segment = floor(travel / 16.0);
        for (int i = 4; i >= 1; --i) {
            float id = segment + float(i);
            float z = 16.0 * id;
            float d = z - travel;
            float sampleDepth = d / ray.z;
            float projected = 1.1 / max(0.55, sampleDepth);
            float x = origin + ray.x * sampleDepth;
            float y = height + ray.y * sampleDepth;
            float center = roadCenter(z);
            float space = mesaSpread * (4.4 + 0.20 * d);
            float a = plateau(x, center - space, 2.8 + 0.17 * d, mesaHeight * (0.74 + 0.24 * sin(5.62 * id)));
            float b = plateau(x, center + space * 1.17, 3.2 + 0.14 * d, mesaHeight * (0.86 + 0.29 * cos(3.21 * id)));
            float cap = max(a, b);
            float silhouette = smoothstep(0.0, pixel, cap * projected)
                             * smoothstep(-pixel, pixel, y * projected)
                             * (1.0 - smoothstep(-pixel, pixel, (y - cap) * projected))
                             * smoothstep(2.8, 7.5, d);
            float layer = 10.2 * y + 0.59 * sin(1.1 * x);
            float strata = 0.54 + 0.34 * cos(layer) + 0.12 * sin(2.3 * layer + 0.76);
            float crown = smoothstep(0.78, 0.985, y / max(cap, 0.08));
            float flank = 0.73 + 0.27 * smoothstep(center - space, center + space, x);
            vec3 sandstone = rock.rgb * (0.62 + 0.81 * strata) * flank
                            + paint.rgb * (0.072 * pow(strata, 3.0) + 0.14 * crown);
            rgb = mix(rgb, mix(mirage.rgb * 0.46, sandstone, exp(-0.017 * d)), silhouette);
        }
        if (cacti) {
            float cell = floor(travel / 11.0);
            for (int i = 3; i >= 1; --i) {
                float index = cell + float(i);
                float z = 11.0 * index;
                float d = z - travel;
                if (d < 1.8) continue;
                float distance = d / ray.z;
                float a = 0.65 + 0.51 * sandNoise(vec2(index, 4.12));
                float x = origin + ray.x * distance;
                float y = height + ray.y * distance;
                float sideOfRoad = mod(index, 2.0) < 1.0 ? -1.0 : 1.0;
                float offset = roadCenter(z) + sideOfRoad * (roadWidth * 0.55 + 1.18 + 1.5 * sandNoise(vec2(index, 9.1)));
                float mask = saguaro(vec2(x - offset, y) / a, pixel * distance / a)
                           * smoothstep(1.8, 3.2, d);
                vec3 silhouette = mix(vec3(0.031, 0.036, 0.059), rock.rgb * 0.61, 1.0 - exp(-0.025 * d));
                rgb = mix(rgb, silhouette, mask);
            }
        }
    }

    float noise = sandNoise(floor(uv * RENDERSIZE) + floor(travel * 8.0));
    gl_FragColor = vec4(clamp(rgb * (1.0 + grain * (2.0 * noise - 1.0)), 0.0, 1.0), 1.0);
}
