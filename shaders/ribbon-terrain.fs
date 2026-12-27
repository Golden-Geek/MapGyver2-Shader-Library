/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Ribbon Terrain",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "A retro road through luminous wireframe hills. Steer the camera, frame a striped sunset, and choose a depth-of-field focus distance.",
  "INPUTS": [
    {"NAME":"layers","LABEL":"Terrain/Ridges","TYPE":"long","DEFAULT":30,"MIN":5,"MAX":96},
    {"NAME":"relief","LABEL":"Terrain/Relief","TYPE":"float","DEFAULT":0.22,"MIN":0,"MAX":0.85},
    {"NAME":"frequency","LABEL":"Terrain/Frequency","TYPE":"float","DEFAULT":2.5,"MIN":0.5,"MAX":12},
    {"NAME":"perspective","LABEL":"Terrain/Perspective","TYPE":"float","DEFAULT":1.32,"MIN":0.65,"MAX":2.2},
    {"NAME":"roughness","LABEL":"Terrain/Roughness","TYPE":"float","DEFAULT":0.38,"MIN":0,"MAX":1.5},
    {"NAME":"range","LABEL":"Terrain/View Distance","TYPE":"float","DEFAULT":55,"MIN":12,"MAX":150},
    {"NAME":"lineWidth","LABEL":"Lines/Ridge Width","TYPE":"float","DEFAULT":0.0014,"MIN":0.0004,"MAX":0.006},
    {"NAME":"crosswires","LABEL":"Lines/Crosswires","TYPE":"long","DEFAULT":12,"MIN":0},
    {"NAME":"glow","LABEL":"Lines/Glow","TYPE":"float","DEFAULT":0.7,"MIN":0,"MAX":1.5},
    {"NAME":"roadEnabled","LABEL":"Road/Show Road","TYPE":"bool","DEFAULT":true},
    {"NAME":"roadWidth","LABEL":"Road/Width","TYPE":"float","DEFAULT":1.55,"MIN":0.32,"MAX":4.5},
    {"NAME":"roadCurve","LABEL":"Road/Curve","TYPE":"float","DEFAULT":0.37,"MIN":-2.6,"MAX":2.6},
    {"NAME":"shoulder","LABEL":"Road/Shoulder","TYPE":"float","DEFAULT":0.46,"MIN":0.08,"MAX":1.9},
    {"NAME":"laneMarkers","LABEL":"Road/Center Markings","TYPE":"bool","DEFAULT":true},
    {"NAME":"dashSpacing","LABEL":"Road/Dash Spacing","TYPE":"float","DEFAULT":2.5,"MIN":0.25,"MAX":12},
    {"NAME":"roadColor","LABEL":"Road/Asphalt","TYPE":"color","DEFAULT":[0.035,0.016,0.065,1]},
    {"NAME":"markColor","LABEL":"Road/Markings","TYPE":"color","DEFAULT":[1,0.59,0.22,1]},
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

float roadCenter(float z) {
    return roadCurve * (sin(0.21 * z) + 0.32 * sin(0.46 * z));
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
    float roadStart = cameraZ + 3.2 * t;
    float originX = roadCenter(roadStart) + cameraX;

    float haze = exp(-7.0 * abs(ray.y / focalLength));
    vec3 rgb = sky.rgb * (0.73 + 0.27 * uv.y) + 0.30 * farLight.rgb * haze;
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
        rgb += 0.17 * sunTint.rgb * exp(-4.0 * distanceToSun / sunSize);
        vec3 sunlight = mix(sunTint.rgb * 0.65, min(vec3(1.0), 0.55 + sunTint.rgb), smoothstep(-sunSize, sunSize, sunLoc.y));
        rgb = mix(rgb, sunlight, disc * stripe);
    }

    if (ray.z > 0.025) {
        if (roadEnabled && ray.y < -0.003) {
            float travel = -cameraHeight / ray.y;
            float depth = travel * ray.z;
            float z = depth + roadStart;
            float offset = originX + travel * ray.x - roadCenter(z);
            float projected = focalLength / max(travel, 0.65);
            float blur = circleOfConfusion(depth);
            float aa = pixel + blur;
            float coverage = (1.0 - smoothstep(-aa, aa, (abs(offset) - 0.5 * roadWidth) * projected))
                             * (1.0 - smoothstep(0.69 * range, range, depth));
            float sideLine = stroke((abs(offset) - 0.463 * roadWidth) * projected, 1.65 * lineWidth, aa);
            float band = fract(z / dashSpacing + 0.13);
            float dashAA = min(0.48, pixel * travel * travel / (dashSpacing * cameraHeight * focalLength));
            float dash = smoothstep(0.07 - dashAA, 0.07 + dashAA, band)
                       * (1.0 - smoothstep(0.52 - dashAA, 0.52 + dashAA, band));
            dash = mix(dash, 0.45, smoothstep(0.20, 0.48, dashAA));
            float centerLine = laneMarkers ? dash * stroke(offset * projected, 2.2 * lineWidth, aa) : 0.0;
            vec3 asphalt = roadColor.rgb * (0.76 + 0.24 * exp(-0.15 * depth));
            asphalt += markColor.rgb * (0.83 * sideLine + 0.9 * centerLine);
            rgb = mix(rgb, asphalt, coverage);
        }

        float previous = 1.0;
        float count = float(layers - 1);
        for (int i = 0; i < 96; ++i) {
            if (i >= layers) break;
            float slice = float(i) / count;
            float depth = 1.0 / mix(1.0 / range, 1.0 / 1.05, pow(slice, perspective));
            float projected = focalLength * ray.z / depth;
            float z = depth + roadStart;
            float x = originX + depth * ray.x / ray.z;
            float roadDistance = abs(x - roadCenter(z)) - 0.5 * roadWidth;
            float land = roadEnabled ? smoothstep(-pixel, pixel, roadDistance * projected) : 1.0;
            float rise = roadEnabled ? smoothstep(0.0, shoulder, roadDistance) : 1.0;
            float wave = frequency * 0.82 * x + 0.58 * z - 0.63 * t;
            float detail = roughness * sin(1.73 * wave - 0.57 * z + 0.34 * t);
            float shape = 0.47 * sin(wave) + 0.32 * cos(1.34 * x - 0.26 * z) + 0.28 * detail;
            float altitude = rise * relief * (1.57 + 2.85 * shape);
            float d = (cameraHeight + depth * ray.y / ray.z - altitude) * projected;
            float blur = circleOfConfusion(depth);
            float aa = pixel + blur;
            float width = lineWidth * mix(0.56, 1.32, slice);
            float wire = 0.0;
            if (crosswires > 0 && i > 0) {
                float rate = float(crosswires) * 0.26;
                float wireDistance = abs(fract(x * rate + 0.5) - 0.5) * projected / rate;
                float resolved = 1.0 - smoothstep(0.28, 1.0, rate * aa / max(projected, 0.0001));
                wire = stroke(wireDistance, width * 0.65, aa) * resolved
                     * smoothstep(0.0, aa, previous) * (1.0 - smoothstep(0.0, aa, d));
            }
            vec3 light = mix(nearLight.rgb, farLight.rgb, smoothstep(1.6, 25.0, depth));
            vec3 face = mix(sky.rgb * 0.33, light * 0.12, 0.45 + 0.31 * haze);
            float fog = exp(-1.5 * depth / range);
            float halo = exp(-abs(d) / (3.8 * width + aa)) * width / (width + aa);
            rgb = mix(rgb, face, land * (1.0 - smoothstep(-aa, aa, d)) * fog);
            rgb += light * land * fog * (0.97 * stroke(d, width, aa) + 0.59 * wire + 0.61 * glow * halo);
            previous = d;
        }
    }
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), 1.0);
}
