/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Liquid Alloy",
  "CATEGORIES": ["Organic"],
  "DESCRIPTION": "Steer a swarm of merging metallic droplets. Sculpt the fields, turbulently stretch the orbit, and layer iridescent film, ripples, and studio reflections.",
  "INPUTS": [
    {"NAME":"dropCount","LABEL":"Drops/Count","TYPE":"long","DEFAULT":9,"MIN":1,"MAX":48},
    {"NAME":"radius","LABEL":"Drops/Size","TYPE":"float","DEFAULT":0.25,"MIN":0.028,"MAX":0.58},
    {"NAME":"spread","LABEL":"Drops/Spread","TYPE":"float","DEFAULT":0.74,"MIN":0,"MAX":1.55},
    {"NAME":"fusion","LABEL":"Drops/Fusion","TYPE":"float","DEFAULT":1.19,"MIN":0.30,"MAX":3.8},
    {"NAME":"sizeVariation","LABEL":"Drops/Size Variation","TYPE":"float","DEFAULT":0.52,"MIN":0,"MAX":1},
    {"NAME":"elongation","LABEL":"Drops/Stretch","TYPE":"float","DEFAULT":0.23,"MIN":0,"MAX":0.86},
    {"NAME":"seed","LABEL":"Drops/Seed","TYPE":"float","DEFAULT":0,"MIN":0,"MAX":100},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.68,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.35,"MIN":0,"MAX":6.283185},
    {"NAME":"curl","LABEL":"Motion/Orbit Curl","TYPE":"float","DEFAULT":0.52,"MIN":-3,"MAX":3},
    {"NAME":"turbulence","LABEL":"Motion/Turbulence","TYPE":"float","DEFAULT":0.43,"MIN":0,"MAX":2},
    {"NAME":"breathing","LABEL":"Motion/Size Pulse","TYPE":"float","DEFAULT":0.17,"MIN":0,"MAX":0.7},
    {"NAME":"lensHeight","LABEL":"Surface/Depth","TYPE":"float","DEFAULT":1,"MIN":0.06,"MAX":3.5},
    {"NAME":"iridescence","LABEL":"Surface/Iridescence","TYPE":"float","DEFAULT":0.70,"MIN":0,"MAX":1},
    {"NAME":"polish","LABEL":"Surface/Polish","TYPE":"float","DEFAULT":0.76,"MIN":0,"MAX":1},
    {"NAME":"ripples","LABEL":"Surface/Micro Ripples","TYPE":"float","DEFAULT":0.17,"MIN":0,"MAX":1.65},
    {"NAME":"rippleFrequency","LABEL":"Surface/Ripple Frequency","TYPE":"float","DEFAULT":30,"MIN":2,"MAX":160},
    {"NAME":"filmBands","LABEL":"Film/Bands","TYPE":"long","DEFAULT":3,"MIN":1},
    {"NAME":"filmThickness","LABEL":"Film/Thickness","TYPE":"float","DEFAULT":0.46,"MIN":0,"MAX":3},
    {"NAME":"filmDrift","LABEL":"Film/Color Drift","TYPE":"float","DEFAULT":0.25,"MIN":-3,"MAX":3},
    {"NAME":"lightPosition","LABEL":"Lighting/Key Position","TYPE":"point2D","DEFAULT":[0.72,0.68],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"mirrorBands","LABEL":"Lighting/Reflected Strips","TYPE":"long","DEFAULT":1,"MIN":0},
    {"NAME":"mirrorAngle","LABEL":"Lighting/Strip Angle (deg)","TYPE":"float","DEFAULT":-25,"MIN":-180,"MAX":180},
    {"NAME":"highlights","LABEL":"Lighting/Highlights","TYPE":"float","DEFAULT":0.86,"MIN":0,"MAX":2},
    {"NAME":"rimStrength","LABEL":"Lighting/Rim Strength","TYPE":"float","DEFAULT":0.63,"MIN":0,"MAX":2},
    {"NAME":"keyTint","LABEL":"Colors/Key Light","TYPE":"color","DEFAULT":[0.74,0.92,1,1]},
    {"NAME":"filmTint","LABEL":"Colors/Film","TYPE":"color","DEFAULT":[0.92,0.61,1,1]},
    {"NAME":"metalTint","LABEL":"Colors/Metal","TYPE":"color","DEFAULT":[0.40,0.67,0.93,1]},
    {"NAME":"rimTint","LABEL":"Colors/Rim","TYPE":"color","DEFAULT":[1,0.54,0.25,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.035,0.024,0.073,1]},
    {"NAME":"clearBackdrop","LABEL":"Colors/Transparent Backdrop","TYPE":"bool","DEFAULT":false},
    {"NAME":"aura","LABEL":"Colors/Backdrop Glow","TYPE":"float","DEFAULT":0.27,"MIN":0,"MAX":1.5},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"attraction","LABEL":"Interaction/Droplet Pull","TYPE":"float","DEFAULT":0.99,"MIN":-2,"MAX":3},
    {"NAME":"lightFollow","LABEL":"Interaction/Light Follow","TYPE":"float","DEFAULT":0.46,"MIN":0,"MAX":1}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 p = (isf_FragNormCoord - 0.5) * aspect;
    vec2 cursor = (pointerPosition - 0.5) * aspect;
    float t = TIME * speed + phase;
    float field = 0.0;
    vec2 gradient = vec2(0.0);
    for (int i = 0; i < 48; ++i) {
        if (i >= dropCount) break;
        float k = float(i);
        float angle = 2.399963 * k + seed * 1.13;
        float orbit = mix(0.14, 0.48, sqrt((k + 0.5) / float(dropCount)));
        float spin = angle + t * (0.21 + 0.48 * curl + 0.17 * cos(k * 3.8));
        float orbitRadius = orbit * (1.0 + breathing * sin(1.7 * t + 0.92 * k));
        vec2 center = orbitRadius * vec2(cos(spin), 0.72 * sin(spin));
        center += 0.32 * turbulence * vec2(sin(1.07 * t + angle), cos(0.81 * t - 2.0 * angle));
        center *= spread * aspect;
        vec2 toCursor = cursor - center;
        center += cursor * attraction * (0.27 + 0.53 * exp(-2.2 * dot(toCursor, toCursor)));
        vec2 delta = p - center;
        vec2 axis = vec2(cos(spin), sin(spin));
        vec2 across = vec2(-axis.y, axis.x);
        float stretchWave = sin(angle + 1.7 * t);
        float scale = 1.0 + elongation * (1.0 + 1.15 * stretchWave * stretchWave);
        float longitudinal = dot(delta, axis);
        float transverse = dot(delta, across);
        vec2 derivative = (longitudinal / (scale * scale)) * axis + (transverse * scale) * across;
        float size = radius * (1.0 - sizeVariation * (0.5 - 0.5 * cos(2.2 * k + 0.4 * t + seed)));
        size *= 1.0 + 0.61 * breathing * cos(2.13 * t - angle);
        float falloff = 1.65 / (size * size);
        float weight = exp(-dot(delta, derivative) * falloff);
        field += weight;
        gradient -= 2.0 * falloff * weight * derivative;
    }

    float edge = 0.78 / fusion;
    float aa = clamp(fwidth(field) * 0.68, 0.0004, 0.16);
    float body = smoothstep(edge - aa, edge + aa, field);
    float thickness = sqrt(max(field - edge, 0.0));
    vec2 rippleAxis = vec2(0.74, 0.54);
    float ripplePhase = rippleFrequency * dot(p, rippleAxis) + 2.6 * thickness - 1.1 * t;
    float rippleFilter = 1.0 - smoothstep(0.55, 2.7, fwidth(ripplePhase));
    vec2 micro = ripples * rippleFilter * cos(ripplePhase) * rippleAxis;
    vec3 normal = normalize(vec3(-gradient * radius + micro, 6.0 * lensHeight * thickness + 0.01));
    vec3 reflected = reflect(vec3(0.0, 0.0, -1.0), normal);
    float horizon = smoothstep(-0.2, 0.07, reflected.y);
    float tilt = radians(mirrorAngle);
    float strip = 0.0;
    if (mirrorBands > 0) {
        vec2 across = vec2(sin(tilt), cos(tilt));
        float stripPhase = float(mirrorBands) * dot(reflected.xy, across) - 0.37;
        float d = abs(fract(stripPhase + 0.5) - 0.5);
        float tightness = mix(6.0, 25.0, polish);
        strip = mix(exp(-d * tightness), 2.0 / tightness,
                    smoothstep(0.18, 0.95, fwidth(stripPhase)));
    }
    vec2 key = (lightPosition - 0.5) * 2.25 + 2.15 * lightFollow * cursor / aspect;
    vec3 light = normalize(vec3(key, 0.74));
    float softbox = pow(max(dot(reflected, light), 0.0), mix(5.0, 58.0, polish));
    float rim = pow(1.0 - normal.z, 3.0);
    float filmPhase = float(filmBands) * (2.65 * normal.z + filmThickness * thickness)
                      + 2.1 * reflected.x + t * filmDrift;
    vec3 film = 0.56 + 0.44 * cos(filmPhase + vec3(0.0, 2.0944, 4.1888));
    film = mix(film, vec3(0.56), smoothstep(0.9, 3.5, fwidth(filmPhase))) * filmTint.rgb;
    vec3 metal = mix(metalTint.rgb, film, iridescence * (0.45 + 0.40 * rim));
    vec3 lit = metal * (0.16 + 0.68 * horizon)
               + rimTint.rgb * (rimStrength * rim * 0.43 + highlights * 0.56 * strip)
               + keyTint.rgb * softbox * highlights;
    vec3 ground = backdrop.rgb * (0.58 + 0.42 * exp(-2.2 * dot(p, p)));
    ground += rimTint.rgb * (aura * 0.34) * smoothstep(0.05, edge, field);
    gl_FragColor = clearBackdrop
        ? vec4(clamp(lit, 0.0, 1.0), body)
        : vec4(clamp(mix(ground, lit, body), 0.0, 1.0), 1.0);
}
