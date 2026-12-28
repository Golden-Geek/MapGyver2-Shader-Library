/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Ribbon Terrain",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Fly through two-sided wireframe hills with a configurable flat center and separate foreground and horizon colors for the crosswires. Set travel and wave motion independently, steer the camera, and soften depth with focus.",
  "INPUTS": [
    {"NAME":"layers","LABEL":"Terrain/Ridges","TYPE":"long","DEFAULT":30,"MIN":2,"MAX":256},
    {"NAME":"relief","LABEL":"Terrain/Relief","TYPE":"float","DEFAULT":0.22,"MIN":0,"MAX":4},
    {"NAME":"frequency","LABEL":"Terrain/Frequency","TYPE":"float","DEFAULT":2.5,"MIN":0.075,"MAX":48},
    {"NAME":"perspective","LABEL":"Terrain/Perspective","TYPE":"float","DEFAULT":1.32,"MIN":0.12,"MAX":7.5},
    {"NAME":"roughness","LABEL":"Terrain/Roughness","TYPE":"float","DEFAULT":0.38,"MIN":0,"MAX":5},
    {"NAME":"range","LABEL":"Terrain/View Distance","TYPE":"float","DEFAULT":55,"MIN":4,"MAX":420},
    {"NAME":"lineWidth","LABEL":"Lines/Ridge Width","TYPE":"float","DEFAULT":0.0014,"MIN":0,"MAX":0.035},
    {"NAME":"crosswires","LABEL":"Lines/Crosswires","TYPE":"long","DEFAULT":12,"MIN":0},
    {"NAME":"wireWidth","LABEL":"Lines/Crosswire Width","TYPE":"float","DEFAULT":0.0018,"MIN":0,"MAX":0.05},
    {"NAME":"wireGain","LABEL":"Lines/Crosswire Brightness","TYPE":"float","DEFAULT":0.82,"MIN":0,"MAX":12},
    {"NAME":"glow","LABEL":"Lines/Glow","TYPE":"float","DEFAULT":0.7,"MIN":0,"MAX":9},
    {"NAME":"flatWidth","LABEL":"Flat Center/Width","TYPE":"float","DEFAULT":1.70,"MIN":0,"MAX":72},
    {"NAME":"flatCenter","LABEL":"Flat Center/Lateral Position","TYPE":"float","DEFAULT":0,"MIN":-65,"MAX":65},
    {"NAME":"flatHeight","LABEL":"Flat Center/Height","TYPE":"float","DEFAULT":0,"MIN":-18,"MAX":18},
    {"NAME":"flatFade","LABEL":"Flat Center/Shoulder Blend","TYPE":"float","DEFAULT":0.58,"MIN":0.005,"MAX":24},
    {"NAME":"horizon","LABEL":"Camera/Horizon","TYPE":"float","DEFAULT":0.64,"MIN":-0.65,"MAX":1.65},
    {"NAME":"cameraHeight","LABEL":"Camera/Height","TYPE":"float","DEFAULT":1.35,"MIN":-30,"MAX":55},
    {"NAME":"cameraX","LABEL":"Camera/Lateral Position","TYPE":"float","DEFAULT":0,"MIN":-120,"MAX":120},
    {"NAME":"cameraZ","LABEL":"Camera/Forward Position","TYPE":"float","DEFAULT":0,"MIN":-350,"MAX":350},
    {"NAME":"yaw","LABEL":"Camera/Yaw (deg)","TYPE":"float","DEFAULT":0,"MIN":-180,"MAX":180},
    {"NAME":"pitch","LABEL":"Camera/Pitch (deg)","TYPE":"float","DEFAULT":0,"MIN":-90,"MAX":90},
    {"NAME":"roll","LABEL":"Camera/Roll (deg)","TYPE":"float","DEFAULT":0,"MIN":-180,"MAX":180},
    {"NAME":"focalLength","LABEL":"Camera/Focal Length","TYPE":"float","DEFAULT":1.08,"MIN":0.15,"MAX":8},
    {"NAME":"focusDistance","LABEL":"Depth of Field/Focus Distance","TYPE":"float","DEFAULT":5.5,"MIN":0.12,"MAX":320},
    {"NAME":"aperture","LABEL":"Depth of Field/Aperture","TYPE":"float","DEFAULT":0.022,"MIN":0,"MAX":3.5},
    {"NAME":"blurLimit","LABEL":"Depth of Field/Blur Limit","TYPE":"float","DEFAULT":0.025,"MIN":0,"MAX":0.55},
    {"NAME":"sunSize","LABEL":"Sun/Size","TYPE":"float","DEFAULT":0.109,"MIN":0,"MAX":1.4},
    {"NAME":"sunPosition","LABEL":"Sun/Position","TYPE":"point2D","DEFAULT":[0.5,0.75],"MIN":[-1,-1],"MAX":[2,2]},
    {"NAME":"sunBands","LABEL":"Sun/Bands","TYPE":"long","DEFAULT":7,"MIN":0},
    {"NAME":"sunTint","LABEL":"Sun/Color","TYPE":"color","DEFAULT":[1,0.28,0.13,1]},
    {"NAME":"speed","LABEL":"Motion/Wave Speed","TYPE":"float","DEFAULT":0.38,"MIN":-12,"MAX":12},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.8,"MIN":-75,"MAX":75},
    {"NAME":"forwardSpeed","LABEL":"Motion/Forward Speed","TYPE":"float","DEFAULT":1.8,"MIN":-120,"MAX":120},
    {"NAME":"travelDirection","LABEL":"Motion/Travel Direction (deg)","TYPE":"float","DEFAULT":0,"MIN":-180,"MAX":180},
    {"NAME":"nearLight","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.18,0.87,1,1]},
    {"NAME":"farLight","LABEL":"Colors/Horizon","TYPE":"color","DEFAULT":[1,0.23,0.54,1]},
    {"NAME":"wireTint","LABEL":"Colors/Wire Color","TYPE":"color","DEFAULT":[0.18,0.87,1,1]},
    {"NAME":"wireHorizonTint","LABEL":"Colors/Wire Horizon Color","TYPE":"color","DEFAULT":[0.37,0.38,0.93,1]},
    {"NAME":"sky","LABEL":"Colors/Sky","TYPE":"color","DEFAULT":[0.022,0.012,0.063,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"steering","LABEL":"Interaction/Steering Amount","TYPE":"float","DEFAULT":0.68,"MIN":0,"MAX":3}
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

float surfaceGap(vec3 eye, vec3 ray, float depth, float t) {
    vec3 point = eye + ray * depth;
    return point.y - terrainHeight(point.x, point.z, t);
}

vec2 terrainInterval(float eyeHeight, float raySlope) {
    float span = 2.85 * (0.79 + 0.28 * roughness);
    vec2 bounds = relief * (1.57 + vec2(-span, span));
    if (flatWidth > 0.0) {
        bounds = vec2(min(bounds.x, flatHeight), max(bounds.y, flatHeight));
    }
    bounds += vec2(-0.001, 0.001);
    if (abs(raySlope) < 0.000001) {
        return eyeHeight >= bounds.x && eyeHeight <= bounds.y ? vec2(0.0, range) : vec2(0.0);
    }
    vec2 depths = (bounds - eyeHeight) / raySlope;
    return clamp(vec2(min(depths.x, depths.y), max(depths.x, depths.y)), 0.0, range);
}

float surfaceHit(vec3 eye, vec3 ray, vec2 depths, vec2 gaps, float t) {
    for (int i = 0; i < 5; ++i) {
        float depth = mix(depths.x, depths.y, 0.5);
        float gap = surfaceGap(eye, ray, depth, t);
        if ((gap < 0.0) == (gaps.x < 0.0)) {
            depths.x = depth;
            gaps.x = gap;
        } else {
            depths.y = depth;
            gaps.y = gap;
        }
    }
    return mix(depths.x, depths.y, abs(gaps.x) / max(abs(gaps.x) + abs(gaps.y), 0.000001));
}

vec2 gridFootprint(vec3 point, vec3 ray, vec3 side, vec3 up, float depth, float t) {
    const float stepSize = 0.004;
    float base = terrainHeight(point.x, point.z, t);
    vec3 normal = vec3((base - terrainHeight(point.x + stepSize, point.z, t)) / stepSize,
                       1.0,
                       (base - terrainHeight(point.x, point.z + stepSize, t)) / stepSize);
    float incidence = dot(normal, ray);
    // Scale the two ray differentials before dividing to keep grazing hits finite.
    vec2 across = side.xz * incidence - ray.xz * dot(normal, side);
    vec2 climb = up.xz * incidence - ray.xz * dot(normal, up);
    return max(vec2(0.0001), depth * sqrt(across * across + climb * climb)
                           / (focalLength * max(abs(incidence), 0.0001)));
}

float gridLine(float position, float rate, float footprint, float width, float aa) {
    float distanceToLine = abs(fract(position * rate + 0.5) - 0.5) / (rate * footprint);
    float resolved = 1.0 - smoothstep(0.30, 0.90, rate * footprint * aa);
    return stroke(distanceToLine, width, aa) * resolved;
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
    vec3 ray = forward + (lens.x * side + lens.y * up) / focalLength;
    float travelAngle = radians(travelDirection);
    vec2 travel = TIME * forwardSpeed * vec2(sin(travelAngle), cos(travelAngle));
    vec3 eye = vec3(cameraX + travel.x, cameraHeight, cameraZ + travel.y);

    float haze = exp(-7.0 * abs(ray.y));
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
    float ridgeRate = 2.4 * perspective * float(layers - 1) / range;
    vec2 interval = terrainInterval(eye.y, ray.y);
    float priorDepth = interval.x;
    float priorGap = surfaceGap(eye, ray, priorDepth, t);
    // Keep the normal tracing budget for the original ranges. Use more samples
    // for the extended view distance or terrain detail, with a fixed upper bound.
    float traceLoad = max(max(frequency / 12.0, roughness / 1.5), max(relief / 0.85, range / 150.0));
    int traceSteps = int(clamp(96.0 * sqrt(traceLoad), 96.0, 224.0));
    // Trace from the first possible hit and shade only actual crossings, including
    // exits through the underside. The grid stays fixed in world coordinates.
    for (int i = 1; i <= traceSteps && interval.x < interval.y; ++i) {
        float fraction = float(i) / float(traceSteps);
        float depth = mix(interval.x, interval.y, fraction * mix(0.045, 1.0, fraction * fraction));
        float gap = surfaceGap(eye, ray, depth, t);
        if ((priorGap < 0.0) != (gap < 0.0)) {
            float hit = surfaceHit(eye, ray, vec2(priorDepth, depth), vec2(priorGap, gap), t);
            vec3 point = eye + ray * hit;
            vec2 footprint = gridFootprint(point, ray, side, up, hit, t);
            float aa = pixel + circleOfConfusion(hit);
            float width = lineWidth * mix(1.26, 0.73, hit / range);
            float ridgeFrequency = ridgeRate * footprint.y;
            float ridgeDistance = abs(fract(point.z * ridgeRate + 0.5) - 0.5) / ridgeFrequency;
            float ridgeResolved = 1.0 - smoothstep(0.30, 0.90, ridgeFrequency * aa);
            float ridge = stroke(ridgeDistance, width, aa) * ridgeResolved;
            float halo = exp(-ridgeDistance / (3.4 * width + aa)) * width / (width + aa) * ridgeResolved;
            float horizonBlend = smoothstep(1.6, 25.0, hit);
            vec4 light = mix(nearLight, farLight, horizonBlend);
            float fog = exp(-1.5 * hit / range);
            vec3 face = mix(sky.rgb * 0.32, light.rgb * 0.12, 0.48 + 0.28 * haze);
            vec3 rgb = mix(atmosphere * 0.75, face, fog)
                     + light.rgb * fog * (0.93 * ridge + 0.59 * glow * halo);
            vec4 surface = vec4(clamp(rgb, 0.0, 1.0) * light.a, light.a);
            if (crosswires > 0 && wireGain > 0.0 && wireWidth > 0.0 &&
                (wireTint.a > 0.0 || wireHorizonTint.a > 0.0)) {
                float wire = gridLine(point.x, float(crosswires) * 0.26, footprint.x, wireWidth, aa);
                vec4 wireNear = vec4(wireTint.rgb * wireTint.a, wireTint.a);
                vec4 wireFar = vec4(wireHorizonTint.rgb * wireHorizonTint.a, wireHorizonTint.a);
                // Apply distance and horizon opacity after the local brightness saturates.
                float fade = fog * mix(1.0, farLight.a, horizonBlend);
                vec4 wireInk = mix(wireNear, wireFar, horizonBlend) * (clamp(wireGain * wire, 0.0, 1.0) * fade);
                surface = wireInk + surface * (1.0 - wireInk.a);
            }
            terrain += surface * (1.0 - terrain.a);
            if (terrain.a >= 1.0) break;
        }
        priorDepth = depth;
        priorGap = gap;
    }
    vec4 composite = terrain + background * (1.0 - terrain.a);
    gl_FragColor = vec4(clamp(composite.rgb / max(composite.a, 0.00001), 0.0, 1.0), composite.a);
}
