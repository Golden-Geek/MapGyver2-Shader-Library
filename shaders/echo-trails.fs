/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Echo Trails",
  "CATEGORIES": ["Feedback Effects"],
  "DESCRIPTION": "One texture. Keep a fading history of moving bright details. Raise the luma gate to clear dark backdrops.",
  "INPUTS": [
    {"NAME":"sourceImage","LABEL":"Source Image","TYPE":"image"},
    {"NAME":"lifetime","LABEL":"Feedback/Half Life (s)","TYPE":"float","DEFAULT":0.65,"MIN":0.03,"MAX":3},
    {"NAME":"gate","LABEL":"Feedback/Luma Gate","TYPE":"float","DEFAULT":0.08,"MIN":0,"MAX":0.95},
    {"NAME":"zoom","LABEL":"Feedback/Zoom per Second","TYPE":"float","DEFAULT":0.12,"MIN":-0.9,"MAX":0.9},
    {"NAME":"drift","LABEL":"Feedback/Vertical Drift","TYPE":"float","DEFAULT":0.06,"MIN":-0.6,"MAX":0.6},
    {"NAME":"wet","LABEL":"Mix/Effect","TYPE":"float","DEFAULT":1,"MIN":0,"MAX":1},
    {"NAME":"clearHistory","LABEL":"Feedback/Clear History","TYPE":"bool","DEFAULT":false}
  ],
  "PASSES": [{"TARGET":"history","PERSISTENT":true},{}]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 uv = isf_FragNormCoord;
    vec4 dry = IMG_NORM_PIXEL(sourceImage, uv);
    if (PASSINDEX == 0) {
        float seconds = clamp(TIMEDELTA, 0.001, 0.2);
        vec2 pastUV = (uv - 0.5 - vec2(0.0, drift * seconds)) * exp(-zoom * seconds) + 0.5;
        bool inside = all(greaterThanEqual(pastUV, vec2(0.0))) && all(lessThanEqual(pastUV, vec2(1.0)));
        vec4 past = inside && !clearHistory && FRAMEINDEX > 0 ? IMG_NORM_PIXEL(history, pastUV) : vec4(0.0);
        float envelope = smoothstep(gate, gate + 0.05, dot(dry.rgb, vec3(0.2126, 0.7152, 0.0722)));
        float fresh = dry.a * envelope;
        float old = past.a * exp2(-seconds / lifetime);
        float alpha = max(fresh, old);
        vec3 rgb = max(dry.rgb * fresh, past.rgb * old) / max(alpha, 0.00001);
        gl_FragColor = vec4(rgb, alpha);
    } else {
        vec4 effect = IMG_NORM_PIXEL(history, uv);
        float alpha = mix(dry.a, effect.a, wet);
        vec3 rgb = mix(dry.rgb * dry.a, effect.rgb * effect.a, wet) / max(alpha, 0.00001);
        gl_FragColor = vec4(rgb, alpha);
    }
}
