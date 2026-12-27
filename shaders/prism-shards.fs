/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Prism Shards",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Drag a point of light through faceted glass. The bias of its light bends the tessellation and picks out the fractured edges.",
  "INPUTS":[
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.62,0.56],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"reach","LABEL":"Interaction/Light Radius","TYPE":"float","DEFAULT":0.41,"MIN":0.06,"MAX":0.85},
    {"NAME":"pull","LABEL":"Interaction/Refraction","TYPE":"float","DEFAULT":0.63,"MIN":0,"MAX":1.5},
    {"NAME":"density","LABEL":"Glass/Cell Density","TYPE":"float","DEFAULT":10,"MIN":3,"MAX":26},
    {"NAME":"bevel","LABEL":"Glass/Bevel","TYPE":"float","DEFAULT":0.066,"MIN":0.008,"MAX":0.22},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.48,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.88,"MIN":0,"MAX":6.283185},
    {"NAME":"coolTint","LABEL":"Colors/Glass","TYPE":"color","DEFAULT":[0.085,0.27,0.51,1]},
    {"NAME":"warmTint","LABEL":"Colors/Refraction","TYPE":"color","DEFAULT":[1,0.37,0.25,1]},
    {"NAME":"edgeTint","LABEL":"Colors/Edges","TYPE":"color","DEFAULT":[0.54,0.91,1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec3 hashCell(vec2 p) {
    vec3 n = fract(vec3(p.xyx) * vec3(0.1031, 0.11369, 0.13787));
    n += dot(n, n.yzx + 33.33);
    return fract((n.xxy + n.yzz) * n.zyx);
}

void main() {
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 uv = isf_FragNormCoord;
    vec2 p = (uv - 0.5) * aspect;
    vec2 offset = (uv - pointerPosition) * aspect;
    float falloff = exp(-dot(offset, offset) / (reach * reach));
    float t = TIME * speed + phase;
    p += pull * falloff * vec2(offset.y, -offset.x) * (0.8 - 0.32 * sin(length(offset) * 9.0 - t));
    vec2 tile = floor(p * density);
    vec2 local = fract(p * density);
    vec2 winner = vec2(0.0), second = vec2(0.0);
    vec3 id = vec3(0.0);
    float near = 8.0, runner = 8.0;
    for (int y = -1; y <= 1; ++y) {
        for (int x = -1; x <= 1; ++x) {
            vec2 quad = vec2(float(x), float(y));
            vec3 rnd = hashCell(tile + quad);
            vec2 seed = quad + 0.5 + 0.53 * (rnd.xy - 0.5)
                        + 0.092 * vec2(sin(t + 6.283185 * rnd.z), cos(0.8 * t + 6.283185 * rnd.x));
            vec2 v = seed - local;
            float dist = dot(v, v);
            if (dist < near) {
                runner = near;
                second = winner;
                near = dist;
                winner = v;
                id = rnd;
            } else if (dist < runner) {
                runner = dist;
                second = v;
            }
        }
    }

    float border = 0.5 * (runner - near) / max(length(second - winner), 0.02);
    float aa = clamp(density * 0.82 / RENDERSIZE.y, 0.002, 0.18);
    float edge = 1.0 - smoothstep(bevel - aa, bevel + aa, border);
    float crisp = 1.0 - smoothstep(0.012 - aa, 0.012 + aa, border);
    float gleam = pow(max(dot(normalize(vec3(winner, 0.13)), normalize(vec3(-0.49, 0.69, 0.42))), 0.0), 3.2);
    float panel = 0.47 + 0.31 * id.z + 0.25 * sin(18.0 * winner.y + id.x * 5.0) * (1.0 - border);
    vec3 tint = mix(coolTint.rgb, warmTint.rgb, clamp(falloff * (0.50 + 0.44 * id.z), 0.0, 1.0));
    vec3 rgb = tint * (0.39 + 0.61 * falloff) * panel
               + edgeTint.rgb * (0.12 * edge + 0.23 * crisp + falloff * gleam * 0.41);
    gl_FragColor = vec4(clamp(rgb,0.0,1.0),1.0);
}
