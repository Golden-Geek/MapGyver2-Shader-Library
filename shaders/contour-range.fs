/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Contour Range",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"Fly low over sculpted ridges traced in luminous elevation contours. Relief, contour spacing, and two independent motion controls shape the landscape.",
  "INPUTS":[
    {"NAME":"relief","LABEL":"Terrain/Relief","TYPE":"float","DEFAULT":1.53,"MIN":0.1,"MAX":2.5},
    {"NAME":"terrainScale","LABEL":"Terrain/Scale","TYPE":"float","DEFAULT":1,"MIN":0.35,"MAX":2.4},
    {"NAME":"bands","LABEL":"Contours/Density","TYPE":"float","DEFAULT":14,"MIN":2,"MAX":36},
    {"NAME":"lineSize","LABEL":"Contours/Line Weight","TYPE":"float","DEFAULT":0.105,"MIN":0.025,"MAX":0.36},
    {"NAME":"majorLines","LABEL":"Contours/Major Lines","TYPE":"float","DEFAULT":0.79,"MIN":0,"MAX":1.5},
    {"NAME":"cameraHeight","LABEL":"Camera/Height","TYPE":"float","DEFAULT":2.40,"MIN":0.35,"MAX":4.5},
    {"NAME":"pitch","LABEL":"Camera/Look Down (deg)","TYPE":"float","DEFAULT":13,"MIN":-8,"MAX":55},
    {"NAME":"travel","LABEL":"Motion/Travel Speed","TYPE":"float","DEFAULT":0.46,"MIN":-4,"MAX":4},
    {"NAME":"speed","LABEL":"Motion/Evolution Speed","TYPE":"float","DEFAULT":0.26,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.9,"MIN":0,"MAX":6.283185},
    {"NAME":"stoneTint","LABEL":"Colors/Surface","TYPE":"color","DEFAULT":[0.009,0.051,0.105,1]},
    {"NAME":"lineTint","LABEL":"Colors/Minor Lines","TYPE":"color","DEFAULT":[0.12,0.63,0.79,1]},
    {"NAME":"crestTint","LABEL":"Colors/Major Lines","TYPE":"color","DEFAULT":[0.48,0.98,1,1]},
    {"NAME":"skyTint","LABEL":"Colors/Sky","TYPE":"color","DEFAULT":[0.008,0.036,0.078,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float elevation(vec2 p, float t) {
    p *= terrainScale;
    float ridge = p.x * 1.26 + 0.62 * sin(p.y * 0.78 - t) + 0.44 * sin(p.y * 0.33 + t * 0.55);
    float mass = 0.5 + 0.5 * cos(ridge);
    float saddle = 0.54 + 0.46 * cos(p.y * 0.92 + p.x * 0.36 + t * 0.65);
    float shoulder = 0.5 + 0.5 * sin(dot(p, vec2(-0.74, 1.58)) + 0.73 * cos(ridge) - t * 0.72);
    float grain = cos(dot(p, vec2(3.0, -2.13)) + t) * sin(2.94 * p.y + p.x);
    return relief * (0.13 + 1.23 * mass * mass * mass * saddle +
                     0.21 * shoulder * shoulder * (1.0 - 0.51 * mass) + 0.034 * grain);
}

float gapAt(vec3 eye, vec3 ray, float depth, float t) {
    vec3 p = eye + ray * depth;
    return p.y - elevation(p.xz, t);
}

float surfaceDepth(vec3 eye, vec3 ray, float t) {
    const float limit = 30.0;
    float start = 0.035;
    if (eye.y > 1.62 * relief && ray.y < 0.0) {
        start = max(start, (1.62 * relief - eye.y) / ray.y);
    }
    float before = gapAt(eye, ray, start, t);
    float farDepth = ray.y < -0.001 ? min(limit, (0.095 * relief - eye.y) / ray.y) : limit;
    for (int i = 0; i < 114; ++i) {
        if (start >= farDepth) break;
        // A small gap needs a short step at steep slopes. Allow wider steps into the fog.
        float advance = max(0.026 + 0.016 * start,
                            min(0.42, 0.62 * abs(before) / (0.45 + relief * terrainScale)));
        float end = min(start + advance, farDepth);
        float after = gapAt(eye, ray, end, t);
        if ((before > 0.0) != (after > 0.0)) {
            for (int j = 0; j < 6; ++j) {
                float mid = 0.5 * (start + end);
                float value = gapAt(eye, ray, mid, t);
                if ((value > 0.0) == (before > 0.0)) {
                    start = mid;
                    before = value;
                } else {
                    end = mid;
                    after = value;
                }
            }
            return mix(start, end, abs(before) / max(abs(before) + abs(after), 0.000001));
        }
        start = end;
        before = after;
    }
    return limit;
}

float contour(float coordinate, float width, float footprint) {
    float distanceToLine = abs(fract(coordinate + 0.5) - 0.5);
    float aa = clamp(0.56 * footprint, 0.004, 0.24);
    float line = 1.0 - smoothstep(max(0.0, width - aa), width + aa, distanceToLine);
    return line * (1.0 - smoothstep(0.44, 1.15, footprint));
}

void main() {
    float t = TIME * speed + phase;
    vec2 p = (2.0 * gl_FragCoord.xy - RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lean = radians(pitch), yaw = 0.31 + 0.16 * sin(0.58 * t);
    vec3 forward = vec3(sin(yaw) * cos(lean), -sin(lean), cos(yaw) * cos(lean));
    vec3 right = vec3(cos(yaw), 0.0, -sin(yaw));
    vec3 up = cross(forward, right);
    vec3 ray = forward * 1.54 + right * p.x + up * p.y;
    vec3 eye = vec3(-0.86 + 0.44 * sin(0.73 * t), cameraHeight, -0.9 + TIME * travel);
    vec2 uv = isf_FragNormCoord;
    vec4 sky = vec4(skyTint.rgb * (0.42 + 0.62 * exp(-4.2 * abs(ray.y + 0.02))) *
                    (0.78 + 0.22 * sin(3.141593 * uv.x)), skyTint.a);
    float depth = surfaceDepth(eye, ray, t);
    if (depth >= 30.0) {
        gl_FragColor = sky;
        return;
    }

    vec3 hit = eye + ray * depth;
    const float delta = 0.006;
    float h = elevation(hit.xz, t);
    vec2 slope = (vec2(elevation(hit.xz + vec2(delta, 0.0), t),
                       elevation(hit.xz + vec2(0.0, delta), t)) - h) / delta;
    vec3 plane = vec3(-slope.x, 1.0, -slope.y);
    vec3 n = normalize(plane);
    float incidence = dot(plane, ray);
    vec2 altitudeDerivative = vec2(right.y * incidence - ray.y * dot(plane, right),
                                  up.y * incidence - ray.y * dot(plane, up));
    float pixel = 2.0 / min(RENDERSIZE.x, RENDERSIZE.y);
    float footprint = bands * depth * pixel * length(altitudeDerivative) / max(abs(incidence), 0.025);
    float major = contour(h * bands * 0.20, lineSize * 0.24, footprint * 0.20) * majorLines;
    float minor = contour(h * bands, lineSize, footprint);
    float lambert = max(0.0, dot(n, normalize(vec3(-0.59, 0.75, 0.28))));
    float grazing = 1.0 - abs(dot(n, normalize(ray)));
    vec3 stone = stoneTint.rgb * (0.32 + 1.45 * lambert * lambert + 0.27 * grazing);
    vec4 terrain = vec4(stone, stoneTint.a);
    terrain.rgb *= terrain.a;
    float minorInk = minor * lineTint.a * (0.48 + 0.52 * lambert);
    float majorInk = clamp(major * crestTint.a, 0.0, 1.0);
    terrain.rgb = mix(terrain.rgb, lineTint.rgb, minorInk);
    terrain.a = mix(terrain.a, 1.0, minorInk);
    terrain.rgb = mix(terrain.rgb, crestTint.rgb, majorInk);
    terrain.a = mix(terrain.a, 1.0, majorInk);
    vec4 shaded = mix(terrain, vec4(sky.rgb * sky.a, sky.a), smoothstep(5.5, 17.0, depth));
    gl_FragColor = vec4(shaded.rgb / max(shaded.a, 0.0001), shaded.a);
}
