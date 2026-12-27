/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Motion Matte",
  "CATEGORIES": ["Feedback Effects"],
  "DESCRIPTION": "Turn webcam footage into a white silhouette with transparent surroundings. Learn an empty scene or supply a clean reference frame.",
  "INPUTS": [
    {"NAME":"cameraImage","LABEL":"Camera Image","TYPE":"image"},
    {"NAME":"cleanPlate","LABEL":"Optional Clean Plate","TYPE":"image"},
    {"NAME":"threshold","LABEL":"Matte/Threshold","TYPE":"float","DEFAULT":0.095,"MIN":0.01,"MAX":0.70},
    {"NAME":"softness","LABEL":"Matte/Softness","TYPE":"float","DEFAULT":0.065,"MIN":0.005,"MAX":0.3},
    {"NAME":"despeckle","LABEL":"Matte/Despeckle","TYPE":"float","DEFAULT":0.54,"MIN":0,"MAX":1},
    {"NAME":"mirrorX","LABEL":"Matte/Mirror Output","TYPE":"bool","DEFAULT":false},
    {"NAME":"settle","LABEL":"Background/Adaptation Half Life (s)","TYPE":"float","DEFAULT":2.4,"MIN":0.25,"MAX":15},
    {"NAME":"protect","LABEL":"Background/Foreground Hold","TYPE":"float","DEFAULT":0.79,"MIN":0,"MAX":1},
    {"NAME":"captureBackground","LABEL":"Background/Capture Background","TYPE":"bool","DEFAULT":false},
    {"NAME":"lockBackground","LABEL":"Background/Lock Background","TYPE":"bool","DEFAULT":false}
  ],
  "PASSES": [{"TARGET":"learnedScene", "PERSISTENT":true, "FLOAT":true},{}]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float colorDistance(vec3 a, vec3 b) {
    // Measure contrast in shadows without making the matte depend on hue.
    vec3 d = abs(sqrt(max(a, 0.0)) - sqrt(max(b, 0.0)));
    return max(0.94 * d.g, max(0.84 * d.r, 0.78 * d.b));
}

float foregroundAt(vec2 uv) {
    vec4 live = IMG_NORM_PIXEL(cameraImage, uv);
    vec4 learned = IMG_NORM_PIXEL(learnedScene, uv);
    vec4 plate = IMG_NORM_PIXEL(cleanPlate, uv);
    vec3 background = mix(learned.rgb, plate.rgb, plate.a);
    return colorDistance(live.rgb, background) * live.a;
}

void main() {
    vec2 uv = isf_FragNormCoord;
    if (PASSINDEX == 0) {
        vec4 live = IMG_NORM_PIXEL(cameraImage, uv);
        vec4 previous = IMG_NORM_PIXEL(learnedScene, uv);
        bool reset = captureBackground || FRAMEINDEX == 0 || previous.a < 0.5;
        float dt = clamp(TIMEDELTA, 0.001, 0.1);
        float distanceFromScene = colorDistance(live.rgb, previous.rgb);
        float detected = smoothstep(threshold, threshold + softness, distanceFromScene);
        float continuity = exp2(-dt / settle * (1.0 - protect * detected));
        float follow = lockBackground ? 0.0 : 1.0 - continuity;
        gl_FragColor = reset ? live : vec4(mix(previous.rgb, live.rgb, follow * live.a), previous.a);
    } else {
        if (mirrorX) uv.x = 1.0 - uv.x;
        vec2 tap = vec2(1.0 / RENDERSIZE.x, 1.0 / RENDERSIZE.y) * 2.0;
        float center = foregroundAt(uv);
        float around = 0.25 * (foregroundAt(uv + vec2(tap.x, 0.0))
                              + foregroundAt(uv - vec2(tap.x, 0.0))
                              + foregroundAt(uv + vec2(0.0, tap.y))
                              + foregroundAt(uv - vec2(0.0, tap.y)));
        float matte = smoothstep(threshold, threshold + softness, mix(center, around, despeckle));
        gl_FragColor = vec4(vec3(1.0), matte);
    }
}
