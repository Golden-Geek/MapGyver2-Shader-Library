/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Orbit Etude",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Bend a constellation of etched tracks and traveling satellites. Left drag pulls nearby orbits into a gravity well, right drag twists and fans the whole system, and middle drag pushes the tracks away.",
  "INPUTS":[
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.48,0.54],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"pointerState","LABEL":"Interaction/Pointer State","TYPE":"long","DEFAULT":0,"MIN":0,"MAX":7},
    {"NAME":"rings","LABEL":"Orbits/Count","TYPE":"long","DEFAULT":8,"MIN":2,"MAX":48},
    {"NAME":"scale","LABEL":"Orbits/Scale","TYPE":"float","DEFAULT":0.77,"MIN":0.25,"MAX":1.65},
    {"NAME":"stretch","LABEL":"Orbits/Eccentricity","TYPE":"float","DEFAULT":0.46,"MIN":0,"MAX":0.73},
    {"NAME":"fan","LABEL":"Orbits/Fan","TYPE":"float","DEFAULT":1.17,"MIN":0,"MAX":2.4},
    {"NAME":"pointSize","LABEL":"Orbits/Satellite Size","TYPE":"float","DEFAULT":0.014,"MIN":0.004,"MAX":0.044},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.64,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.74,"MIN":0,"MAX":6.283185},
    {"NAME":"innerTint","LABEL":"Colors/Inner Orbit","TYPE":"color","DEFAULT":[1,0.40,0.17,1]},
    {"NAME":"outerTint","LABEL":"Colors/Outer Orbit","TYPE":"color","DEFAULT":[0.14,0.82,0.87,1]},
    {"NAME":"backgroundTint","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.022,0.03,0.078,1]}
  ],
  "PASSES":[{"TARGET":"pointerMotion","WIDTH":1,"HEIGHT":1,"FLOAT":true,"PERSISTENT":true},{}]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec2 rotatePoint(vec2 p, float angle) {
    float c = cos(angle);
    float s = sin(angle);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

void main() {
    if (PASSINDEX == 0) {
        float pull = float(pointerState & 1);
        float push = float(pointerState & 4) * 0.25;
        float force = mix(pull, -1.0, push);
        float grip = float(pointerState & 2) * 0.5;
        // Keep the history texel nontransparent even when the grip is released.
        vec4 target = vec4(clamp(pointerPosition, vec2(0.0), vec2(1.0)), 0.5 + 0.5 * vec2(force, grip));
        vec4 previous = FRAMEINDEX > 0 ? IMG_NORM_PIXEL(pointerMotion, vec2(0.5)) : target;
        // Follow a held gesture quickly, then ease the field back after release.
        float dt = clamp(TIMEDELTA, 0.001, 0.1);
        float forceRate = force == 0.0 ? 5.0 : 20.0;
        float gripRate = grip == 0.0 ? 5.0 : 16.0;
        gl_FragColor = mix(previous, target, 1.0 - exp(-dt * vec4(24.0, 24.0, forceRate, gripRate)));
        return;
    }

    vec4 motion = IMG_NORM_PIXEL(pointerMotion, vec2(0.5));
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 center = vec2(0.48, 0.54);
    vec2 p = (isf_FragNormCoord - center) * aspect;
    vec2 cursor = (motion.xy - center) * aspect;
    vec2 fromCursor = p - cursor;
    float reach = 0.23 + 0.12 * scale;
    float fieldRadius = length(fromCursor) / reach;
    float influence = exp(-2.2 * fieldRadius * fieldRadius);
    float force = 2.0 * motion.z - 1.0;
    float grip = 2.0 * motion.w - 1.0;
    // Sample farther from a pull to draw tracks inward. Reverse the lens for a push.
    float lens = 1.0 + force * influence * (force >= 0.0 ? 1.65 : 0.76);
    vec2 bend = cursor + rotatePoint(fromCursor, 1.15 * force * influence) * lens;
    vec2 dial = 2.0 * (motion.xy - center);
    float tilt = (0.25 + 2.3 * grip) * dial.x;
    float spread = max(0.0, fan + dial.y * (0.25 + 1.55 * grip));
    float eccentricity = clamp(stretch + 0.37 * grip * dial.y, 0.0, 0.84);
    float pixel = 0.9 / RENDERSIZE.y;
    float t = TIME * speed + phase;
    vec3 emission = vec3(0.0);
    for (int i = 0; i < 48; ++i) {
        if (i >= rings) break;
        float k = float(i);
        float outer = (k + 0.6) / float(rings);
        float radius = scale * mix(0.10, 0.79, outer);
        float compression = 1.0 - eccentricity * (0.86 + 0.14 * sin(1.7 * k));
        float angle = spread * k * 0.29 + 0.23 * t + tilt;
        vec2 q = rotatePoint(bend, angle);
        vec2 oval = q / vec2(1.0, compression);
        float runway = abs(length(oval) - radius) * compression;
        float path = 1.0 - smoothstep(0.0012 - pixel, 0.0012 + pixel, runway);
        float bearing = atan(oval.y, oval.x + 0.000001);
        float player = (0.82 + 0.87 * (1.0 - outer)) * t + 2.399963 * k;
        vec2 satellite = radius * vec2(cos(player), compression * sin(player));
        float d = length(q - satellite);
        float dotSize = pointSize * mix(1.0, 0.68, outer);
        float point = 1.0 - smoothstep(dotSize - pixel, dotSize + pixel, d);
        float glow = exp(-d / (dotSize * 2.1));
        float ticks = pow(0.5 + 0.5 * cos(bearing * 32.0), 7.0);
        float arc = pow(0.5 + 0.5 * cos(bearing - player + 0.43), 9.0);
        vec3 tint = mix(innerTint.rgb, outerTint.rgb, outer);
        float flare = abs(force) * influence;
        float echo = pow(0.5 + 0.5 * cos(13.0 * bearing - 5.0 * t + 0.5 * k), 6.0);
        float track = path * (0.13 + 0.24 * ticks + (0.30 + 0.38 * flare) * arc + 0.36 * flare * echo);
        emission += tint * (track + 0.73 * point + (0.31 + 0.35 * flare) * glow);
    }
    vec3 rgb = backgroundTint.rgb * (0.65 + 0.40 * exp(-2.2 * dot(p,p)));
    vec3 fieldTint = force >= 0.0 ? innerTint.rgb : outerTint.rgb;
    float ripple = pow(0.5 + 0.5 * cos(23.0 * fieldRadius + sign(force) * 2.6 * t), 10.0);
    float brush = 1.0 - smoothstep(1.2 * pixel, 3.2 * pixel, abs(length(fromCursor) - 0.014));
    float brushLight = max(abs(force), 0.55 * grip);
    rgb += emission + 0.69 * innerTint.rgb * exp(-2400.0 * dot(p,p));
    rgb += fieldTint * abs(force) * influence * (0.026 + 0.095 * ripple);
    rgb += mix(fieldTint, outerTint.rgb, grip) * brushLight * 0.62 * brush;
    gl_FragColor = vec4(clamp(rgb,0.0,1.0),1.0);
}
