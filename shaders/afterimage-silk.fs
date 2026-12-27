/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Afterimage Silk",
  "CATEGORIES": ["Feedback Effects"],
  "DESCRIPTION": "Moving silhouettes leave long-exposure ribbons that curl, drift, and change color as they fade. Accepts a Motion Matte or silhouette/depth texture.",
  "INPUTS": [
    {"NAME":"subjectImage","LABEL":"Silhouette Input","TYPE":"image"},
    {"NAME":"threshold","LABEL":"Input/Threshold","TYPE":"float","DEFAULT":0.28,"MIN":0,"MAX":0.96},
    {"NAME":"feather","LABEL":"Input/Feather","TYPE":"float","DEFAULT":0.10,"MIN":0.005,"MAX":0.35},
    {"NAME":"alphaOnly","LABEL":"Input/Use Alpha Only","TYPE":"bool","DEFAULT":false},
    {"NAME":"invertLuma","LABEL":"Input/Invert Luma","TYPE":"bool","DEFAULT":false},
    {"NAME":"halfLife","LABEL":"Trail/Half Life (s)","TYPE":"float","DEFAULT":1.12,"MIN":0.08,"MAX":5},
    {"NAME":"amount","LABEL":"Trail/Intensity","TYPE":"float","DEFAULT":0.95,"MIN":0,"MAX":1.5},
    {"NAME":"drift","LABEL":"Trail/Drift per Second","TYPE":"point2D","DEFAULT":[0.045,0.065],"MIN":[-0.4,-0.4],"MAX":[0.4,0.4]},
    {"NAME":"curl","LABEL":"Trail/Curl","TYPE":"float","DEFAULT":0.68,"MIN":-2,"MAX":2},
    {"NAME":"clearTrail","LABEL":"Trail/Clear Trails","TYPE":"bool","DEFAULT":false},
    {"NAME":"subjectColor","LABEL":"Colors/Subject","TYPE":"color","DEFAULT":[0.26,0.76,1,1]},
    {"NAME":"freshColor","LABEL":"Colors/Fresh Trail","TYPE":"color","DEFAULT":[1,0.31,0.16,1]},
    {"NAME":"oldColor","LABEL":"Colors/Fading Trail","TYPE":"color","DEFAULT":[0.25,0.075,0.58,1]},
    {"NAME":"backgroundColor","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.009,0.015,0.041,1]},
    {"NAME":"transparentBackground","LABEL":"Colors/Transparent Backdrop","TYPE":"bool","DEFAULT":false}
  ],
  "PASSES": [{"TARGET":"silkHistory","PERSISTENT":true,"FLOAT":true},{}]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float maskAt(vec2 uv) {
    vec4 texel = IMG_NORM_PIXEL(subjectImage, uv);
    float luminance = dot(texel.rgb, vec3(0.2126, 0.7152, 0.0722));
    if (invertLuma) luminance = 1.0 - luminance;
    float inputValue = alphaOnly ? texel.a : luminance * texel.a;
    return smoothstep(threshold, threshold + feather, inputValue);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 pixel = 2.25 / RENDERSIZE;
    float body = maskAt(uv);
    vec2 slope = vec2(maskAt(uv + vec2(pixel.x, 0.0)) - maskAt(uv - vec2(pixel.x, 0.0)),
                      maskAt(uv + vec2(0.0, pixel.y)) - maskAt(uv - vec2(0.0, pixel.y)));
    float outline = clamp(length(slope), 0.0, 1.0);
    if (PASSINDEX == 0) {
        float dt = clamp(TIMEDELTA, 0.001, 0.1);
        vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
        vec2 p = (uv - 0.5) * aspect;
        vec2 flow = vec2(sin(9.0 * p.y + TIME * 0.71), cos(7.5 * p.x - TIME * 0.53));
        vec2 priorUV = uv - dt * (drift + 0.052 * curl * flow / aspect);
        bool inside = all(greaterThanEqual(priorUV, vec2(0.0))) && all(lessThanEqual(priorUV, vec2(1.0)));
        vec2 old = vec2(0.0);
        if (inside && FRAMEINDEX > 0 && !clearTrail) old = IMG_NORM_PIXEL(silkHistory, priorUV).rg;
        vec2 strength = max(vec2(body, outline), old * exp2(-dt / halfLife * vec2(1.0, 1.32)));
        gl_FragColor = vec4(strength, 0.0, 1.0);
    } else {
        vec2 memory = IMG_NORM_PIXEL(silkHistory, uv).rg;
        float wake = clamp(amount * memory.x * (1.0 - body), 0.0, 1.0);
        float filament = clamp(amount * memory.y * (1.0 - body), 0.0, 1.0);
        float tint = smoothstep(0.14, 0.82, memory.x);
        float shimmer = 0.80 + 0.20 * sin(1.1 * TIME + 35.0 * uv.y + 2.5 * sin(18.0 * uv.x));
        vec3 tail = mix(oldColor.rgb, freshColor.rgb, tint);
        float trailOpacity = wake * 0.77;
        float bodyOpacity = max(0.86 * body, outline * 0.87);
        vec3 light = subjectColor.rgb * (0.50 * shimmer + 0.50 * outline);
        vec3 emission = light * bodyOpacity + tail * (trailOpacity + 0.38 * filament) * (1.0 - bodyOpacity);
        float alpha = bodyOpacity + (1.0 - bodyOpacity) * max(trailOpacity, filament * 0.43);
        if (transparentBackground) {
            gl_FragColor = vec4(clamp(emission / max(alpha, 0.00001), 0.0, 1.0), alpha);
        } else {
            vec3 backdrop = backgroundColor.rgb * (0.58 + 0.42 * exp(-3.2 * dot(uv - 0.5, uv - 0.5)));
            gl_FragColor = vec4(clamp(emission + backdrop * (1.0 - alpha), 0.0, 1.0), 1.0);
        }
    }
}
