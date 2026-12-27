/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Mycelium Run",
  "CATEGORIES":["Organic"],
  "DESCRIPTION":"An organic worm tunnel with bending walls, fleshy folds, and luminous veins. Drag to steer through its center.",
  "INPUTS":[
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.48,0.54],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"steering","LABEL":"Interaction/Steering Amount","TYPE":"float","DEFAULT":0.53,"MIN":0,"MAX":0.85},
    {"NAME":"bend","LABEL":"Tunnel/Bend","TYPE":"float","DEFAULT":0.43,"MIN":0,"MAX":0.72},
    {"NAME":"throat","LABEL":"Tunnel/Throat Size","TYPE":"float","DEFAULT":0.78,"MIN":0.35,"MAX":1.55},
    {"NAME":"folds","LABEL":"Tunnel/Fold Density","TYPE":"float","DEFAULT":1.32,"MIN":0.4,"MAX":3.5},
    {"NAME":"wetness","LABEL":"Surface/Wetness","TYPE":"float","DEFAULT":0.67,"MIN":0,"MAX":1},
    {"NAME":"veins","LABEL":"Surface/Veins","TYPE":"float","DEFAULT":0.68,"MIN":0,"MAX":1},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.47,"MIN":-2.5,"MAX":2.5},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.28,"MIN":0,"MAX":6.283185},
    {"NAME":"tissue","LABEL":"Colors/Wall","TYPE":"color","DEFAULT":[0.44,0.095,0.12,1]},
    {"NAME":"lightTint","LABEL":"Colors/Light","TYPE":"color","DEFAULT":[1,0.39,0.21,1]},
    {"NAME":"veinTint","LABEL":"Colors/Veins","TYPE":"color","DEFAULT":[0.21,0.82,0.63,1]},
    {"NAME":"shadow","LABEL":"Colors/Depth","TYPE":"color","DEFAULT":[0.031,0.011,0.057,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec2 spine(float z, float t) {
    float s = 0.9 * z + 1.2 * t;
    return bend * vec2(sin(s) + 0.35 * sin(1.63 * s + 0.65),
                       0.68 * cos(0.86 * s + 0.37) + 0.22 * sin(1.27 * s));
}

void main() {
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 p = (isf_FragNormCoord - mix(vec2(0.5), pointerPosition, steering)) * aspect;
    float t = TIME * speed + phase;
    float z = throat / max(length(p), 0.038);
    vec2 wall = p;
    // Reproject the bending cross-section a fixed number of times.
    for (int i = 0; i < 5; ++i) {
        wall = p - spine(z, t) / (z + 1.35);
        float pinch = 1.0 + 0.19 * sin(1.53 * z - 1.87 * t) + 0.08 * cos(2.94 * z - t);
        z = mix(z, clamp(throat * pinch / max(length(wall), 0.038), 0.2, 28.0), 0.42);
    }

    float a = atan(wall.y, wall.x + 0.000001);
    float travel = z - 2.45 * t;
    float ridges = folds * travel * 3.2 + 0.71 * sin(4.0 * a + 0.84 * travel)
                   + 0.61 * sin(7.0 * a - 0.97 * travel) + 0.39 * cos(2.0 * a + 2.35 * travel);
    float filterRidge = 1.0 - smoothstep(0.42, 2.5, fwidth(ridges));
    float cosine = cos(ridges);
    float fiber = 0.64 + 0.36 * sin(10.0 * a - travel * 2.2 + 1.2 * sin(4.0 * a + travel));
    float wrinkle = 0.5 + 0.5 * cos(2.1 * ridges + 1.9 * sin(9.0 * a + travel * 0.82));
    float flank = 0.41 + 0.59 * pow(0.5 + 0.5 * cos(a - 0.71 + 0.18 * cos(travel)), 2.1);
    float glint = pow(max(cosine, 0.0), mix(4.0, 20.0, wetness)) * fiber * flank * filterRidge;
    float veinPhase = 6.0 * a + 1.05 * travel + 1.2 * sin(3.0 * a + travel * 0.69);
    float vein = pow(0.5 + 0.5 * sin(veinPhase), 18.0) * (0.25 + 0.75 * wrinkle);
    float attenuation = exp(-0.15 * z) * smoothstep(0.045, 0.15, length(wall));
    float relief = mix(0.51, 0.20 + 0.80 * pow(0.5 + 0.5 * cosine, 0.73), filterRidge);
    vec3 surface = tissue.rgb * (0.21 + 0.71 * relief) * (0.44 + 0.65 * flank);
    surface += lightTint.rgb * (glint * wetness * 0.87 + 0.11 * wrinkle * fiber * filterRidge);
    surface += veinTint.rgb * vein * veins * filterRidge * (0.18 + 0.43 * flank);
    vec3 rgb = shadow.rgb * (0.72 + 0.28 * exp(-4.3 * dot(p, p))) + surface * attenuation;
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), 1.0);
}
