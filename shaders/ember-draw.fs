/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Ember Draw",
  "CATEGORIES":["Feedback Effects"],
  "DESCRIPTION":"Drag to paint a continuous light stroke. The hot ink cools into colored embers as it drifts away.",
  "INPUTS":[
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"width","LABEL":"Brush/Radius","TYPE":"float","DEFAULT":0.026,"MIN":0.003,"MAX":0.12},
    {"NAME":"bloom","LABEL":"Brush/Glow","TYPE":"float","DEFAULT":0.74,"MIN":0,"MAX":1.5},
    {"NAME":"halfLife","LABEL":"Ink/Half Life (s)","TYPE":"float","DEFAULT":1.27,"MIN":0.1,"MAX":5},
    {"NAME":"drift","LABEL":"Ink/Rise","TYPE":"float","DEFAULT":0.051,"MIN":-0.32,"MAX":0.32},
    {"NAME":"curl","LABEL":"Ink/Curl","TYPE":"float","DEFAULT":0.46,"MIN":-1.6,"MAX":1.6},
    {"NAME":"clearInk","LABEL":"Ink/Clear Drawing","TYPE":"bool","DEFAULT":false},
    {"NAME":"hotTint","LABEL":"Colors/Fresh Ink","TYPE":"color","DEFAULT":[1,0.79,0.32,1]},
    {"NAME":"warmTint","LABEL":"Colors/Warm Ink","TYPE":"color","DEFAULT":[0.99,0.19,0.25,1]},
    {"NAME":"coldTint","LABEL":"Colors/Embers","TYPE":"color","DEFAULT":[0.35,0.11,0.7,1]},
    {"NAME":"ground","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.025,0.012,0.056,1]},
    {"NAME":"transparentBackground","LABEL":"Colors/Transparent Backdrop","TYPE":"bool","DEFAULT":false}
  ],
  "PASSES":[{"TARGET":"brushHistory","WIDTH":"1","HEIGHT":"1","FLOAT":true,"PERSISTENT":true},
            {"TARGET":"inkHistory","FLOAT":true,"PERSISTENT":true},{}]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float strokeDistance(vec2 p, vec2 a, vec2 b) {
    vec2 ab = b - a;
    return length(p - a - ab * clamp(dot(p - a, ab) / max(dot(ab, ab), 0.000001), 0.0, 1.0));
}

void main() {
    vec2 uv = isf_FragNormCoord;
    if (PASSINDEX == 0) {
        vec2 prior = FRAMEINDEX == 0 || clearInk
            ? pointerPosition : IMG_NORM_PIXEL(brushHistory, vec2(0.5)).xy;
        gl_FragColor = vec4(pointerPosition, prior);
    } else if (PASSINDEX == 1) {
        vec4 stroke = IMG_NORM_PIXEL(brushHistory, vec2(0.5));
        vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
        float d = strokeDistance(uv * aspect, stroke.xy * aspect, stroke.zw * aspect);
        float aa = max(0.001, 1.0 / RENDERSIZE.y);
        float fresh = 1.0 - smoothstep(width * 0.72 - aa, width * 0.72 + aa, d);
        float halo = exp(-d / (1.25 * width));
        float dt = clamp(TIMEDELTA,0.001,0.1);
        vec2 flow = vec2(sin(uv.y * 19.0 + TIME * 0.9), 0.45 * cos(uv.x * 17.0 - TIME));
        vec2 previousUV = uv - dt * (vec2(0.0, drift) + 0.078 * curl * flow / aspect);
        bool inside = all(greaterThanEqual(previousUV,vec2(0.0))) && all(lessThanEqual(previousUV,vec2(1.0)));
        vec2 old = inside && !clearInk && FRAMEINDEX > 0 ? IMG_NORM_PIXEL(inkHistory, previousUV).rg : vec2(0.0);
        vec2 energy = max(vec2(fresh, halo), old * exp2(-dt / halfLife * vec2(1.0, 0.76)));
        gl_FragColor = vec4(energy, 0.0, 1.0);
    } else {
        vec2 ink = IMG_NORM_PIXEL(inkHistory, uv).rg;
        float temperature = clamp(ink.x, 0.0, 1.0);
        vec3 pigment = mix(coldTint.rgb, warmTint.rgb, smoothstep(0.11,0.69,temperature));
        pigment = mix(pigment,hotTint.rgb,smoothstep(0.57,0.96,temperature));
        vec3 light = pigment * (0.78 * temperature + 0.22 * bloom * ink.y);
        float alpha = clamp(0.82 * temperature + 0.34 * bloom * ink.y, 0.0, 1.0);
        vec3 groundLight = ground.rgb * (0.66 + 0.34 * exp(-2.6 * dot(uv - 0.5, uv - 0.5)));
        gl_FragColor = transparentBackground
            ? vec4(clamp(light / max(alpha,0.00001),0.0,1.0), alpha)
            : vec4(clamp(groundLight * (1.0 - alpha) + light,0.0,1.0),1.0);
    }
}
