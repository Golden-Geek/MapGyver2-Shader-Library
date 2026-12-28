/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Spectral Lacquer",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"A sheet of flowing, dark chrome catches white strip lights and rainbows along its curved rims. Tune the reflection, iridescence, and swell independently.",
  "INPUTS":[
    {"NAME":"frequency","LABEL":"Surface/Scale","TYPE":"float","DEFAULT":1.52,"MIN":0.45,"MAX":5},
    {"NAME":"swell","LABEL":"Surface/Relief","TYPE":"float","DEFAULT":0.82,"MIN":0.1,"MAX":1.6},
    {"NAME":"curl","LABEL":"Surface/Curl","TYPE":"float","DEFAULT":0.63,"MIN":0,"MAX":1.4},
    {"NAME":"iridescence","LABEL":"Reflection/Iridescence","TYPE":"float","DEFAULT":0.88,"MIN":0,"MAX":1.5},
    {"NAME":"film","LABEL":"Reflection/Film Thickness","TYPE":"float","DEFAULT":1.13,"MIN":0.25,"MAX":4},
    {"NAME":"polish","LABEL":"Reflection/Polish","TYPE":"float","DEFAULT":0.82,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.57,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.65,"MIN":0,"MAX":6.283185},
    {"NAME":"metalTint","LABEL":"Colors/Metal","TYPE":"color","DEFAULT":[0.019,0.039,0.077,1]},
    {"NAME":"lightTint","LABEL":"Colors/Light","TYPE":"color","DEFAULT":[1,0.91,0.79,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;

float surface(vec2 p, float t) {
    p *= frequency;
    p += curl * vec2(sin(p.y * 0.62 + t + cos(p.x * 0.71)),
                     cos(p.x * 0.72 - t * 0.63 + 0.45 * sin(p.y)));
    float a = cos(1.43 * p.x + 0.52 * sin(p.y * 0.92 + 0.41 * t));
    float b = cos(dot(p, vec2(-0.74, 1.24)) - 0.51 * t);
    float c = cos(dot(p, vec2(0.69, 1.30)) + 0.34 * t);
    float basin = clamp(0.52 + 0.165 * (a + b + c), 0.0, 1.0);
    float rim = pow(basin, 3.2);
    return swell * (0.34 * rim + 0.105 * basin + 0.009 * sin(7.5 * (a + b + c) - t));
}

float stripLight(vec3 reflection, vec3 axis, vec3 normal, float width, float lengthFalloff) {
    float across = dot(reflection, normal) / width;
    return exp(-across * across) * pow(max(dot(reflection, axis), 0.0), lengthFalloff);
}

void main() {
    float t = TIME * speed + phase;
    vec2 p = (2.0 * gl_FragCoord.xy - RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
    // Sample a receding plane and use the displaced slopes as a continuous mirror.
    vec3 eyeRay = normalize(vec3(0.79 * p.x, -1.02 + 0.39 * p.y, 1.02 + 0.55 * p.y));
    vec2 world = 2.45 * eyeRay.xz / max(-eyeRay.y, 0.15);
    world += vec2(0.44 * sin(t * 0.6), 0.62 * cos(t * 0.45));
    float h = surface(world, t);
    float epsilon = max(0.008, 0.42 * max(length(dFdx(world)), length(dFdy(world))));
    vec2 gradient = (vec2(surface(world + vec2(epsilon, 0.0), t),
                          surface(world + vec2(0.0, epsilon), t)) - h) / epsilon;
    vec3 n = normalize(vec3(-2.6 * gradient.x, 1.0, -2.6 * gradient.y));
    vec3 reflection = reflect(eyeRay, n);
    float fresnel = pow(1.0 - clamp(dot(n, -eyeRay), 0.0, 1.0), 2.45);
    float rough = mix(0.24, 0.062, polish);
    float key = stripLight(reflection, normalize(vec3(-0.31, 0.78, -0.54)),
                           normalize(vec3(0.93, 0.365, -0.002)), rough, 4.0);
    float fill = stripLight(reflection, normalize(vec3(0.55, 0.76, 0.39)),
                            normalize(vec3(0.81, -0.58, -0.02)), rough * 1.73, 3.0);
    float rim = stripLight(reflection, normalize(vec3(-0.26, 0.15, 0.95)),
                           normalize(vec3(0.27, 0.96, -0.08)), rough * 1.36, 7.0);
    float speck = pow(max(dot(reflection, normalize(vec3(-0.66, 0.68, 0.26))), 0.0),
                      mix(23.0, 130.0, polish));
    float opticalPhase = film * (1.35 * fresnel + 0.57 * h / swell + 0.31 * reflection.x) + 0.42;
    float colorFilter = 1.0 - 0.81 * smoothstep(0.25, 0.92, fwidth(opticalPhase));
    vec3 spectrum = 0.48 + 0.48 * colorFilter *
                    cos(TAU * (opticalPhase + vec3(0.0, 0.33, 0.67)));
    float sky = 0.18 + 0.82 * smoothstep(-0.28, 0.80, reflection.y);
    float sheen = clamp(0.035 + 0.56 * fresnel + 0.79 * rim + 0.24 * fill, 0.0, 1.0);
    vec3 rgb = metalTint.rgb * (0.18 + 1.08 * sky + 0.37 * fresnel);
    rgb += iridescence * sheen * (0.22 + 0.78 * sky) * spectrum;
    float whiteLight = 1.68 * key + 0.66 * fill + 0.57 * rim + 1.85 * speck;
    rgb += whiteLight * lightTint.rgb * lightTint.a;
    rgb = rgb * (1.0 + 0.29 * rgb) / (1.0 + 0.78 * rgb);
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), metalTint.a);
}
