/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Filament Fold",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Fine filaments bend into pleated ribbons. Shape their noise and motion independently, or build up a solid, shaded material between the strands.",
  "INPUTS":[
    {"NAME":"ribbons","LABEL":"Filaments/Ribbons","TYPE":"long","DEFAULT":2,"MIN":1,"MAX":8},
    {"NAME":"strands","LABEL":"Filaments/Strands","TYPE":"long","DEFAULT":38,"MIN":1,"MAX":512},
    {"NAME":"lineSize","LABEL":"Filaments/Line Weight","TYPE":"float","DEFAULT":0.14,"MIN":0,"MAX":0.5},
    {"NAME":"strandVariation","LABEL":"Filaments/Color Variation","TYPE":"float","DEFAULT":0.57,"MIN":0,"MAX":1},
    {"NAME":"ribbonWidth","LABEL":"Form/Ribbon Width","TYPE":"float","DEFAULT":0.59,"MIN":0.025,"MAX":4.5},
    {"NAME":"twist","LABEL":"Form/Twist","TYPE":"float","DEFAULT":2.65,"MIN":-24,"MAX":24},
    {"NAME":"bend","LABEL":"Form/Bend","TYPE":"float","DEFAULT":0.63,"MIN":0,"MAX":3.4},
    {"NAME":"fullness","LABEL":"Form/Fullness","TYPE":"float","DEFAULT":0.42,"MIN":0.07,"MAX":1},
    {"NAME":"angle","LABEL":"Form/Angle (deg)","TYPE":"float","DEFAULT":-31,"MIN":-180,"MAX":180},
    {"NAME":"spread","LABEL":"Form/Angle Spread (deg)","TYPE":"float","DEFAULT":35,"MIN":-180,"MAX":180},
    {"NAME":"noiseAmount","LABEL":"Noise/Amount","TYPE":"float","DEFAULT":0.31,"MIN":0,"MAX":2.4},
    {"NAME":"noiseScale","LABEL":"Noise/Scale","TYPE":"float","DEFAULT":1.4,"MIN":0.08,"MAX":21},
    {"NAME":"noiseRate","LABEL":"Noise/Evolution","TYPE":"float","DEFAULT":0.56,"MIN":-8,"MAX":8},
    {"NAME":"body","LABEL":"Surface/Solid Fill","TYPE":"float","DEFAULT":0.88,"MIN":0,"MAX":1},
    {"NAME":"shadowStrength","LABEL":"Surface/Shadows","TYPE":"float","DEFAULT":0.86,"MIN":0,"MAX":1},
    {"NAME":"lightAngle","LABEL":"Surface/Light Angle (deg)","TYPE":"float","DEFAULT":-37,"MIN":-180,"MAX":180},
    {"NAME":"sheen","LABEL":"Surface/Sheen","TYPE":"float","DEFAULT":0.57,"MIN":0,"MAX":1.8},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.54,"MIN":-16,"MAX":16},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.2,"MIN":-120,"MAX":120},
    {"NAME":"bendRate","LABEL":"Motion/Bend Rate","TYPE":"float","DEFAULT":0.83,"MIN":-8,"MAX":8},
    {"NAME":"twistRate","LABEL":"Motion/Twist Rate","TYPE":"float","DEFAULT":0.77,"MIN":-8,"MAX":8},
    {"NAME":"colorRate","LABEL":"Motion/Color Rate","TYPE":"float","DEFAULT":0.59,"MIN":-8,"MAX":8},
    {"NAME":"flow","LABEL":"Motion/Along Ribbon","TYPE":"float","DEFAULT":0,"MIN":-3.5,"MAX":3.5},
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

float hashFilament(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1099, 0.1379));
    q += dot(q, q.yzx + 31.32);
    return fract((q.x + q.y) * q.z);
}

float smoothNoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    return 2.0 * mix(mix(hashFilament(i), hashFilament(i + vec2(1,0)), f.x),
                     mix(hashFilament(i + vec2(0,1)), hashFilament(i + vec2(1,1)), f.x), f.y) - 1.0;
}

vec4 filaments(vec2 p, float layer, float clock, vec3 lightDirection) {
    float bendTime = phase + clock * bendRate;
    float twistTime = phase + clock * twistRate;
    float noiseTime = phase + clock * noiseRate;
    vec2 q = turn(p, radians(angle + spread * layer) + 0.14 * sin(0.43 * bendTime + layer));
    float along = q.y + 0.44 * flow * clock;
    vec2 noisePoint = vec2(along * noiseScale + layer * 19.42, noiseTime + layer * 6.717);
    float flutter = smoothNoise(noisePoint) + 0.33 * smoothNoise(noisePoint * vec2(2.1, 0.81) + 9.1);
    float sweep = 2.05 * along + 0.72 * sin(1.67 * along - bendTime * 0.39 + 0.65 * layer);
    float center = bend * (0.79 * sin(sweep + 0.5 * bendTime + 1.87 * layer) +
                           0.23 * cos(3.8 * along - 0.49 * bendTime + layer)) + 0.14 * layer;
    center += 0.68 * noiseAmount * flutter;
    float roll = along * twist + 0.88 * twistTime + layer * 1.9 +
                 0.44 * sin(2.6 * along - 0.55 * twistTime) +
                 noiseAmount * smoothNoise(noisePoint + vec2(-3.92, 12.1));
    float cosRoll = cos(roll);
    float edgeWidth = fullness * fullness;
    float projectedWidth = ribbonWidth * sqrt(mix(cosRoll * cosRoll, 1.0, edgeWidth));
    float across = (q.x - center) / projectedWidth;
    float warp = across + 0.16 * sin(roll) * (1.0 - exp(-1.9 * across * across));
    float fiber = 0.5 * float(strands) * (warp + 1.0);
    float distanceToFiber = abs(fract(fiber) - 0.5);
    vec2 fiberGradient = vec2(dFdx(fiber), dFdy(fiber));
    float footprint = max(abs(fiberGradient.x) + abs(fiberGradient.y), 0.001);
    float aa = clamp(0.58 * footprint, 0.008, 0.3);
    float core = 1.0 - smoothstep(max(0.0, lineSize - aa), lineSize + aa, distanceToFiber);
    float resolved = 1.0 - smoothstep(0.55, 1.20, footprint);
    core = mix(2.0 * lineSize, core, resolved) * smoothstep(0.0, 0.06, lineSize);
    float halo = exp(-8.0 * distanceToFiber) * (1.0 - smoothstep(0.52, 1.20, footprint));
    float edgeAA = clamp(0.68 * fwidth(warp), 0.003, 0.28);
    float softEdge = 1.0 - smoothstep(0.77, 1.0 + edgeAA, abs(warp));
    float solidEdge = 1.0 - smoothstep(1.0 - edgeAA, 1.0 + edgeAA, abs(warp));
    float crease = pow(abs(sin(roll)), 6.0);
    float light = 0.5 + 0.5 * sin(4.4 * along + 2.6 * warp - phase - clock * colorRate + 1.9 * layer);
    float stripe = hashFilament(vec2(floor(fiber), layer + 10.0));
    float band = mix(light, stripe, 0.63 * strandVariation * resolved);
    vec4 ink = mix(coolTint, hotTint, smoothstep(0.10, 0.87, band));
    ink = mix(ink, edgeTint, 0.53 * crease * pow(band, 1.6) + 0.38 * strandVariation * pow(stripe, 8.0) * resolved);
    vec3 emission = ink.rgb * (0.46 + 0.47 * light + 0.24 * crease);

    // The projected ribbon has a curved cross section and a changing front-to-back slope.
    float acrossDepth = clamp(warp, -1.0, 1.0);
    float depth = ribbonWidth * (0.69 * sin(roll) * acrossDepth +
                                 0.39 * (1.0 - acrossDepth * acrossDepth)) +
                  0.43 * cos(1.82 * along - 0.31 * bendTime + layer) + 0.44 * noiseAmount * flutter;
    float pixel = 2.0 / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 normal = normalize(vec3(-dFdx(depth) / pixel, -dFdy(depth) / pixel, 1.0));
    vec2 slope = fiberGradient / max(length(fiberGradient), 0.001);
    float grooves = resolved * sin(6.283185 * fiber) * smoothstep(0.0, 0.1, lineSize);
    normal = normalize(normal + vec3(0.42 * grooves * slope, 0.0));
    float diffuse = max(dot(normal, lightDirection), 0.0);
    float specular = pow(max(dot(normal, normalize(lightDirection + vec3(0.0, 0.0, 1.0))), 0.0), 11.0);
    float shade = mix(1.0, (0.07 + 0.93 * pow(diffuse, 1.5)) * (0.44 + 0.56 * smoothstep(-0.56, 0.56, cosRoll)),
                      shadowStrength);
    vec3 base = mix(coolTint.rgb, hotTint.rgb, 0.23 + 0.35 * light) * (0.09 + 0.29 * core);
    vec3 material = (base + ink.rgb * core * (0.67 + 0.50 * light)) * shade;
    material += shade * sheen * specular * (0.035 + 0.55 * core) * edgeTint.rgb;
    vec3 rgb = mix(emission, material, body);
    float weight = 1.0 / sqrt(1.0 + 1.6 * layer * (1.0 - body));
    float alpha = ink.a * weight *
                  clamp(mix((core + halo * (0.13 + 0.19 * crease)) * softEdge, solidEdge, body), 0.0, 1.0);
    return vec4(clamp(rgb, 0.0, 1.0), alpha);
}

void main() {
    float clock = TIME * speed;
    vec2 p = (2.0 * gl_FragCoord.xy - RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 rgb = backdrop.rgb * backdrop.a;
    float alpha = backdrop.a;
    float key = radians(lightAngle);
    vec3 lightDirection = normalize(vec3(sin(key), -cos(key), 0.83));
    for (int i = ribbons - 1; i >= 0; --i) {
        vec4 ink = filaments(p, float(i), clock, lightDirection);
        rgb = mix(rgb, ink.rgb, ink.a);
        alpha = mix(alpha, 1.0, ink.a);
    }
    gl_FragColor = vec4(rgb / max(alpha, 0.0001), alpha);
}
