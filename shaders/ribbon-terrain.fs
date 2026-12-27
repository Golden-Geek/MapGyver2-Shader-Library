/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Ribbon Terrain",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Luminous wireframe hills with a configurable flat center. Steer the camera, soften depth with focus, and set terrain opacity with the color alpha channels.",
  "INPUTS": [
    {"NAME":"layers","LABEL":"Terrain/Ridges","TYPE":"long","DEFAULT":30,"MIN":5,"MAX":96},
    {"NAME":"relief","LABEL":"Terrain/Relief","TYPE":"float","DEFAULT":0.22,"MIN":0,"MAX":0.85},
    {"NAME":"frequency","LABEL":"Terrain/Frequency","TYPE":"float","DEFAULT":2.5,"MIN":0.5,"MAX":12},
    {"NAME":"perspective","LABEL":"Terrain/Perspective","TYPE":"float","DEFAULT":1.32,"MIN":0.65,"MAX":2.2},
    {"NAME":"roughness","LABEL":"Terrain/Roughness","TYPE":"float","DEFAULT":0.38,"MIN":0,"MAX":1.5},
    {"NAME":"range","LABEL":"Terrain/View Distance","TYPE":"float","DEFAULT":55,"MIN":12,"MAX":150},
    {"NAME":"lineWidth","LABEL":"Lines/Ridge Width","TYPE":"float","DEFAULT":0.0014,"MIN":0.0004,"MAX":0.006},
    {"NAME":"crosswires","LABEL":"Lines/Crosswires","TYPE":"long","DEFAULT":12,"MIN":0},
    {"NAME":"wireWidth","LABEL":"Lines/Crosswire Width","TYPE":"float","DEFAULT":0.0018,"MIN":0.0002,"MAX":0.009},
    {"NAME":"wireGain","LABEL":"Lines/Crosswire Brightness","TYPE":"float","DEFAULT":0.82,"MIN":0,"MAX":2},
    {"NAME":"glow","LABEL":"Lines/Glow","TYPE":"float","DEFAULT":0.7,"MIN":0,"MAX":1.5},
    {"NAME":"flatWidth","LABEL":"Flat Center/Width","TYPE":"float","DEFAULT":1.70,"MIN":0,"MAX":12},
    {"NAME":"flatCenter","LABEL":"Flat Center/Lateral Position","TYPE":"float","DEFAULT":0,"MIN":-5,"MAX":5},
    {"NAME":"flatHeight","LABEL":"Flat Center/Height","TYPE":"float","DEFAULT":0,"MIN":-1.6,"MAX":1.6},
    {"NAME":"flatFade","LABEL":"Flat Center/Shoulder Blend","TYPE":"float","DEFAULT":0.58,"MIN":0.025,"MAX":3.2},
    {"NAME":"horizon","LABEL":"Camera/Horizon","TYPE":"float","DEFAULT":0.64,"MIN":0.15,"MAX":0.9},
    {"NAME":"cameraHeight","LABEL":"Camera/Height","TYPE":"float","DEFAULT":1.35,"MIN":0.30,"MAX":5.5},
    {"NAME":"cameraX","LABEL":"Camera/Lateral Position","TYPE":"float","DEFAULT":0,"MIN":-5,"MAX":5},
    {"NAME":"cameraZ","LABEL":"Camera/Forward Position","TYPE":"float","DEFAULT":0,"MIN":-50,"MAX":50},
    {"NAME":"yaw","LABEL":"Camera/Yaw (deg)","TYPE":"float","DEFAULT":0,"MIN":-60,"MAX":60},
    {"NAME":"pitch","LABEL":"Camera/Pitch (deg)","TYPE":"float","DEFAULT":0,"MIN":-35,"MAX":35},
    {"NAME":"roll","LABEL":"Camera/Roll (deg)","TYPE":"float","DEFAULT":0,"MIN":-80,"MAX":80},
    {"NAME":"focalLength","LABEL":"Camera/Focal Length","TYPE":"float","DEFAULT":1.08,"MIN":0.45,"MAX":2.7},
    {"NAME":"focusDistance","LABEL":"Depth of Field/Focus Distance","TYPE":"float","DEFAULT":5.5,"MIN":0.75,"MAX":65},
    {"NAME":"aperture","LABEL":"Depth of Field/Aperture","TYPE":"float","DEFAULT":0.022,"MIN":0,"MAX":0.49},
    {"NAME":"blurLimit","LABEL":"Depth of Field/Blur Limit","TYPE":"float","DEFAULT":0.025,"MIN":0.002,"MAX":0.15},
    {"NAME":"sunSize","LABEL":"Sun/Size","TYPE":"float","DEFAULT":0.109,"MIN":0,"MAX":0.30},
    {"NAME":"sunPosition","LABEL":"Sun/Position","TYPE":"point2D","DEFAULT":[0.5,0.75],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"sunBands","LABEL":"Sun/Bands","TYPE":"long","DEFAULT":7,"MIN":0},
    {"NAME":"sunTint","LABEL":"Sun/Color","TYPE":"color","DEFAULT":[1,0.28,0.13,1]},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.38,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.8,"MIN":0,"MAX":6.283185},
    {"NAME":"nearLight","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.18,0.87,1,1]},
    {"NAME":"farLight","LABEL":"Colors/Horizon","TYPE":"color","DEFAULT":[1,0.23,0.54,1]},
    {"NAME":"sky","LABEL":"Colors/Sky","TYPE":"color","DEFAULT":[0.022,0.012,0.063,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"steering","LABEL":"Interaction/Steering Amount","TYPE":"float","DEFAULT":0.68,"MIN":0,"MAX":1}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float terrainHeight(float x, float z, float t) {
    float wave = frequency * 0.82 * x + 0.58 * z - 0.63 * t;
    float detail = roughness * sin(1.73 * wave - 0.57 * z + 0.34 * t);
    float shape = 0.47 * sin(wave) + 0.32 * cos(1.34 * x - 0.26 * z) + 0.28 * detail;
    float altitude = relief * (1.57 + 2.85 * shape);
    float shoulderDistance = abs(x - flatCenter) - 0.5 * flatWidth;
    float hills = flatWidth > 0.0 ? smoothstep(0.0, flatFade, shoulderDistance) : 1.0;
    return mix(flatHeight, altitude, hills);
}

float circleOfConfusion(float depth) {
    return min(blurLimit, aperture * abs(1.0 / max(depth, 0.55) - 1.0 / focusDistance));
}

float stroke(float distanceToLine, float width, float feather) {
    return (1.0 - smoothstep(max(0.0, width - feather), width + feather, abs(distanceToLine)))
           * width / (width + 0.45 * feather);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    float aspect = RENDERSIZE.x / RENDERSIZE.y;
    float pixel = 1.0 / RENDERSIZE.y;
    float t = TIME * speed + phase;
    vec2 pointer = (pointerPosition - 0.5) * steering;
    float heading = radians(yaw + 56.0 * pointer.x);
    float tilt = radians(pitch + 28.0 * pointer.y);
    float rotation = radians(roll);
    vec3 forward = vec3(sin(heading) * cos(tilt), sin(tilt), cos(heading) * cos(tilt));
    vec3 side = vec3(cos(heading), 0.0, -sin(heading));
    vec3 up = cross(forward, side);
    vec2 lens = vec2((uv.x - 0.5) * aspect, uv.y - horizon);
    lens = vec2(cos(rotation) * lens.x - sin(rotation) * lens.y,
                sin(rotation) * lens.x + cos(rotation) * lens.y);
    vec3 ray = focalLength * forward + lens.x * side + lens.y * up;
    float terrainStart = cameraZ + 3.2 * t;

    float haze = exp(-7.0 * abs(ray.y / focalLength));
    vec3 atmosphere = sky.rgb * (0.73 + 0.27 * uv.y) + 0.30 * farLight.rgb * haze;
    vec4 background = vec4(atmosphere * sky.a, sky.a);
    vec2 sunLoc = lens - vec2((sunPosition.x - 0.5) * aspect - 0.55 * sin(heading),
                             sunPosition.y - horizon - 0.63 * sin(tilt));
    if (sunSize > 0.0) {
        float distanceToSun = length(sunLoc);
        float disc = 1.0 - smoothstep(sunSize - pixel, sunSize + pixel, distanceToSun);
        float stripe = 1.0;
        if (sunBands > 0) {
            float bandFrequency = float(sunBands) / max(sunSize, 0.001);
            float rows = bandFrequency * (sunLoc.y + sunSize);
            float gap = mix(0.43, 0.07, smoothstep(-sunSize, 0.46 * sunSize, sunLoc.y));
            float band = smoothstep(gap - bandFrequency * pixel, gap + bandFrequency * pixel, fract(rows));
            stripe = mix(band, 1.0 - gap, smoothstep(0.26, 0.96, bandFrequency * pixel));
        }
        vec3 sunlight = mix(sunTint.rgb * 0.65, min(vec3(1.0), 0.55 + sunTint.rgb), smoothstep(-sunSize, sunSize, sunLoc.y));
        float corona = 0.17 * exp(-4.0 * distanceToSun / sunSize);
        float sunlightAlpha = sunTint.a * max(corona, disc * stripe);
        background = vec4(sunlight * sunlightAlpha, sunlightAlpha) + background * (1.0 - sunlightAlpha);
    }

    vec4 terrain = vec4(0.0);
    if (ray.z > 0.025) {
        // A ray crosses a strip where its height changes from above the surface to
        // below it. Use that intersection for both directions of the same mesh.
        float horizontal = ray.x / ray.z;
        float vertical = ray.y / ray.z;
        float nearPlane = max(0.13, cameraHeight * focalLength / (horizon + 0.21
                         + max(0.0, -forward.y) * focalLength + 0.70 * aspect * abs(sin(rotation))));
        float priorDepth = nearPlane;
        float priorHeight = cameraHeight + nearPlane * vertical
                          - terrainHeight(cameraX + nearPlane * horizontal, terrainStart + nearPlane, t);
        float count = float(layers - 1);
        for (int i = 1; i < 96; ++i) {
            if (i >= layers) break;
            float slice = 1.0 - float(i) / count;
            float depth = 1.0 / mix(1.0 / range, 1.0 / nearPlane, pow(slice, perspective));
            float height = cameraHeight + depth * vertical
                         - terrainHeight(cameraX + depth * horizontal, terrainStart + depth, t);
            if ((priorHeight >= 0.0 && height < 0.0) || (i == 1 && priorHeight < 0.0 && height <= 0.0)) {
                float phaseInStrip = clamp(priorHeight / max(priorHeight - height, 0.00001), 0.0, 1.0);
                float hit = mix(priorDepth, depth, phaseInStrip);
                float projected = focalLength * ray.z / hit;
                float x = cameraX + hit * horizontal;
                float aa = pixel + circleOfConfusion(hit);
                float width = lineWidth * mix(0.73, 1.26, slice);
                float distanceToRidge = min(abs(priorHeight) / priorDepth, abs(height) / depth)
                                      * focalLength * ray.z;
                float ridge = stroke(distanceToRidge, width, aa);
                float halo = exp(-distanceToRidge / (3.4 * width + aa)) * width / (width + aa);
                float wire = 0.0;
                if (crosswires > 0) {
                    float rate = float(crosswires) * 0.26;
                    float wireDistance = abs(fract(x * rate + 0.5) - 0.5) * projected / rate;
                    float resolved = 1.0 - smoothstep(0.30, 0.90, rate * aa / max(projected, 0.0001));
                    wire = stroke(wireDistance, wireWidth, aa) * resolved;
                }

                vec4 light = mix(nearLight, farLight, smoothstep(1.6, 25.0, hit));
                float fog = exp(-1.5 * hit / range);
                vec3 face = mix(sky.rgb * 0.32, light.rgb * 0.12, 0.48 + 0.28 * haze);
                vec3 rgb = mix(atmosphere * 0.75, face, fog)
                         + light.rgb * fog * (0.93 * ridge + wireGain * wire + 0.59 * glow * halo);
                terrain += vec4(clamp(rgb, 0.0, 1.0), 1.0) * (light.a * (1.0 - terrain.a));
                if (terrain.a >= 1.0) break;
            }
            priorDepth = depth;
            priorHeight = height;
        }
    }
    vec4 composite = terrain + background * (1.0 - terrain.a);
    gl_FragColor = vec4(clamp(composite.rgb / max(composite.a, 0.00001), 0.0, 1.0), composite.a);
}
