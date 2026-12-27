/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Liquid Alloy",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Merging metallic metaballs with an iridescent skin, reflected light strips, and a transparent background option.",
  "INPUTS": [
    {"NAME":"dropCount","LABEL":"Drops/Count","TYPE":"long","DEFAULT":9,"MIN":2,"MAX":16},
    {"NAME":"radius","LABEL":"Drops/Size","TYPE":"float","DEFAULT":0.25,"MIN":0.045,"MAX":0.36},
    {"NAME":"spread","LABEL":"Drops/Spread","TYPE":"float","DEFAULT":0.74,"MIN":0.05,"MAX":1},
    {"NAME":"fusion","LABEL":"Drops/Fusion","TYPE":"float","DEFAULT":1.19,"MIN":0.65,"MAX":2.5},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.68,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.35,"MIN":0,"MAX":6.283185},
    {"NAME":"iridescence","LABEL":"Surface/Iridescence","TYPE":"float","DEFAULT":0.70,"MIN":0,"MAX":1},
    {"NAME":"polish","LABEL":"Surface/Polish","TYPE":"float","DEFAULT":0.76,"MIN":0,"MAX":1},
    {"NAME":"metalTint","LABEL":"Colors/Metal","TYPE":"color","DEFAULT":[0.40,0.67,0.93,1]},
    {"NAME":"rimTint","LABEL":"Colors/Rim","TYPE":"color","DEFAULT":[1,0.54,0.25,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.035,0.024,0.073,1]},
    {"NAME":"clearBackdrop","LABEL":"Colors/Transparent Backdrop","TYPE":"bool","DEFAULT":false}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    float aspect = RENDERSIZE.x / RENDERSIZE.y;
    vec2 p = (isf_FragNormCoord - 0.5) * vec2(aspect, 1.0);
    float t = TIME * speed + phase;
    float field = 0.0;
    vec2 gradient = vec2(0.0);
    for (int i = 0; i < 16; ++i) {
        if (i >= dropCount) break;
        float k = float(i);
        float angle = 2.399963 * k;
        float orbit = mix(0.14, 0.48, sqrt((k + 0.5) / float(dropCount)));
        float spin = angle + t * (0.46 + 0.17 * cos(k * 3.8));
        vec2 center = orbit * vec2(cos(spin), 0.72 * sin(spin));
        center += 0.14 * vec2(sin(1.07 * t + angle), cos(0.81 * t - 2.0 * angle));
        center *= spread * vec2(aspect, 1.0);
        vec2 delta = p - center;
        float size = radius * (0.72 + 0.28 * cos(2.2 * k + 0.4 * t));
        float falloff = 1.65 / (size * size);
        float weight = exp(-dot(delta, delta) * falloff);
        field += weight;
        gradient -= 2.0 * falloff * weight * delta;
    }

    float edge = 0.78 / fusion;
    float aa = clamp(fwidth(field) * 0.68, 0.0004, 0.16);
    float body = smoothstep(edge - aa, edge + aa, field);
    float thickness = sqrt(max(field - edge, 0.0));
    vec3 normal = normalize(vec3(-gradient * radius, 6.0 * thickness + 0.01));
    vec3 reflected = reflect(vec3(0.0, 0.0, -1.0), normal);
    float horizon = smoothstep(-0.2, 0.07, reflected.y);
    float strip = exp(-abs(dot(reflected.xy, normalize(vec2(-0.42, 0.91))) - 0.37)
                      * mix(6.0, 25.0, polish));
    float softbox = pow(max(dot(reflected, normalize(vec3(0.56, 0.37, 0.74))), 0.0),
                       mix(5.0, 58.0, polish));
    float rim = pow(1.0 - normal.z, 3.0);
    float filmPhase = 8.0 * normal.z + 3.2 * reflected.x + 2.4 * thickness;
    vec3 film = 0.56 + 0.44 * cos(filmPhase + vec3(0.0, 2.0944, 4.1888));
    vec3 metal = mix(metalTint.rgb, film, iridescence * (0.45 + 0.40 * rim));
    vec3 lit = metal * (0.16 + 0.68 * horizon)
               + rimTint.rgb * (0.22 * rim + 0.52 * strip)
               + vec3(0.81, 0.94, 1.0) * softbox;
    vec3 ground = backdrop.rgb * (0.58 + 0.42 * exp(-2.2 * dot(p, p)));
    ground += rimTint.rgb * 0.085 * smoothstep(0.05, edge, field);
    gl_FragColor = clearBackdrop
        ? vec4(clamp(lit, 0.0, 1.0), body)
        : vec4(clamp(mix(ground, lit, body), 0.0, 1.0), 1.0);
}
