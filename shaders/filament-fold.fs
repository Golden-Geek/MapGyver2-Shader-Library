/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Filament Fold",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Braided sets of fine light filaments twist into pleats and glowing creases. Use a single ribbon or layer up to four at different angles.",
  "INPUTS":[
    {"NAME":"ribbons","LABEL":"Filaments/Ribbons","TYPE":"long","DEFAULT":2,"MIN":1,"MAX":4},
    {"NAME":"strands","LABEL":"Filaments/Strands","TYPE":"long","DEFAULT":38,"MIN":6,"MAX":100},
    {"NAME":"lineSize","LABEL":"Filaments/Line Weight","TYPE":"float","DEFAULT":0.14,"MIN":0.035,"MAX":0.42},
    {"NAME":"ribbonWidth","LABEL":"Form/Ribbon Width","TYPE":"float","DEFAULT":0.59,"MIN":0.13,"MAX":1.55},
    {"NAME":"twist","LABEL":"Form/Twist","TYPE":"float","DEFAULT":2.65,"MIN":0,"MAX":7},
    {"NAME":"bend","LABEL":"Form/Bend","TYPE":"float","DEFAULT":0.63,"MIN":0,"MAX":1.2},
    {"NAME":"angle","LABEL":"Form/Angle (deg)","TYPE":"float","DEFAULT":-31,"MIN":-180,"MAX":180},
    {"NAME":"spread","LABEL":"Form/Angle Spread (deg)","TYPE":"float","DEFAULT":35,"MIN":0,"MAX":90},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.54,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.2,"MIN":0,"MAX":6.283185},
    {"NAME":"coolTint","LABEL":"Colors/Shadow","TYPE":"color","DEFAULT":[0.19,0.12,0.83,1]},
    {"NAME":"hotTint","LABEL":"Colors/Crest","TYPE":"color","DEFAULT":[1,0.34,0.075,1]},
    {"NAME":"edgeTint","LABEL":"Colors/Highlight","TYPE":"color","DEFAULT":[1,0.81,0.53,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.003,0.002,0.011,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec2 turn(vec2 p, float a) {
    float c = cos(a), s = sin(a);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

vec4 filaments(vec2 p, float layer, float t, float weight) {
    vec2 q = turn(p, radians(angle + spread * layer) + 0.14 * sin(0.43 * t + layer));
    float along = q.y;
    float sweep = 2.05 * along + 0.72 * sin(1.67 * along - t * 0.39 + 0.65 * layer);
    float center = bend * (0.79 * sin(sweep + 0.5 * t + 1.87 * layer) +
                           0.23 * cos(3.8 * along - 0.49 * t + layer)) + 0.14 * layer;
    float roll = along * twist + 0.88 * t + layer * 1.9 +
                 0.44 * sin(2.6 * along - 0.55 * t);
    float cosRoll = cos(roll);
    float projectedWidth = ribbonWidth * sqrt(0.026 + 0.974 * cosRoll * cosRoll);
    float across = (q.x - center) / projectedWidth;
    float warp = across + 0.16 * sin(roll) * (1.0 - exp(-1.9 * across * across));
    float fiber = 0.5 * float(strands) * (warp + 1.0);
    float distanceToFiber = abs(fract(fiber) - 0.5);
    float footprint = max(fwidth(fiber), 0.001);
    float aa = clamp(0.58 * footprint, 0.008, 0.3);
    float core = 1.0 - smoothstep(max(0.0, lineSize - aa), lineSize + aa, distanceToFiber);
    core = mix(core, 2.0 * lineSize, smoothstep(0.55, 1.20, footprint));
    float halo = exp(-8.0 * distanceToFiber) * (1.0 - smoothstep(0.52, 1.20, footprint));
    float envelope = 1.0 - smoothstep(0.75, 1.0, abs(warp));
    float crease = pow(abs(sin(roll)), 6.0);
    float light = 0.5 + 0.5 * sin(4.4 * along + 2.6 * warp - t + 1.9 * layer);
    vec4 ink = mix(coolTint, hotTint, smoothstep(0.20, 0.89, light));
    ink = mix(ink, edgeTint, 0.70 * crease * pow(light, 1.6));
    ink.rgb *= (0.46 + 0.47 * light + 0.24 * crease);
    ink.a *= clamp((core + halo * (0.13 + 0.19 * crease)) * envelope * weight, 0.0, 1.0);
    return ink;
}

void main() {
    float t = TIME * speed + phase;
    vec2 p = (2.0 * gl_FragCoord.xy - RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 rgb = backdrop.rgb * backdrop.a;
    float alpha = backdrop.a;
    for (int i = 3; i >= 0; --i) {
        // Uniform weight keeps derivatives defined for every strand across the image.
        float weight = i < ribbons ? (i == 0 ? 1.0 : 0.55 / sqrt(float(i))) : 0.0;
        if (weight > 0.0) {
            vec4 ink = filaments(p, float(i), t, weight);
            rgb = mix(rgb, ink.rgb, ink.a);
            alpha = mix(alpha, 1.0, ink.a);
        }
    }
    gl_FragColor = vec4(rgb / max(alpha, 0.0001), alpha);
}
