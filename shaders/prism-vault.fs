/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Prism Vault",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Fly through a luminous polygon tunnel with beveled ribs, twisting light rails, and a movable vanishing point.",
  "INPUTS": [
    {"NAME":"sides","LABEL":"Vault/Sides","TYPE":"long","DEFAULT":8,"MIN":3},
    {"NAME":"roundness","LABEL":"Vault/Roundness","TYPE":"float","DEFAULT":0.16,"MIN":0,"MAX":1},
    {"NAME":"depth","LABEL":"Vault/Depth","TYPE":"float","DEFAULT":0.89,"MIN":0.25,"MAX":2},
    {"NAME":"spacing","LABEL":"Vault/Rib Spacing","TYPE":"float","DEFAULT":0.68,"MIN":0.25,"MAX":1.8},
    {"NAME":"ribWidth","LABEL":"Vault/Rib Width","TYPE":"float","DEFAULT":0.13,"MIN":0.025,"MAX":0.38},
    {"NAME":"twist","LABEL":"Vault/Rail Twist","TYPE":"float","DEFAULT":0.34,"MIN":-2,"MAX":2},
    {"NAME":"vanish","LABEL":"Camera/Vanishing Point","TYPE":"point2D","DEFAULT":[0.48,0.54],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"roll","LABEL":"Camera/Roll","TYPE":"float","DEFAULT":0.19,"MIN":-3.141593,"MAX":3.141593},
    {"NAME":"sway","LABEL":"Camera/Sway","TYPE":"float","DEFAULT":0.034,"MIN":0,"MAX":0.22},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.62,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.53,"MIN":0,"MAX":6.283185},
    {"NAME":"railColor","LABEL":"Colors/Rails","TYPE":"color","DEFAULT":[0.09,0.77,0.9,1]},
    {"NAME":"ribColor","LABEL":"Colors/Ribs","TYPE":"color","DEFAULT":[1,0.36,0.15,1]},
    {"NAME":"shadow","LABEL":"Colors/Shadow","TYPE":"color","DEFAULT":[0.018,0.027,0.073,1]},
    {"NAME":"bloom","LABEL":"Colors/Glow","TYPE":"float","DEFAULT":0.83,"MIN":0,"MAX":1.5},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

const float TAU = 6.28318530718;

float repeatingBand(float position, float width, float pixelWidth) {
    float d = abs(fract(position + 0.5) - 0.5);
    return 1.0 - smoothstep(max(0.0, width - pixelWidth), width + pixelWidth, d);
}

void main() {
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float t = TIME * speed + phase;
    vec2 center = vanish + (pointerPosition - 0.5) + sway * vec2(sin(t * 0.71), cos(t * 0.54));
    vec2 p = (isf_FragNormCoord - center) * aspect;
    float radius = length(p);
    float theta = atan(p.y, p.x + 0.000001) + roll;
    float facets = float(sides);
    float face = theta * facets / TAU;
    float local = fract(face + 0.5) - 0.5;
    float polygon = mix(cos(TAU * local / facets), 1.0, roundness);
    float z = depth / max(radius * polygon, 0.005);
    float ribPhase = z / spacing - t;
    float pixelWidth = clamp(fwidth(ribPhase) * 0.65, 0.001, 0.42);
    float visible = 1.0 - smoothstep(0.15, 0.42, pixelWidth);
    float rib = repeatingBand(ribPhase, ribWidth * 0.5, pixelWidth) * visible;
    float rim = repeatingBand(ribPhase - 0.92 * ribWidth, 0.019, pixelWidth) * visible;
    float ribGlow = exp(-12.0 * abs(fract(ribPhase + 0.5) - 0.5)) * visible;

    float railPhase = face + z * twist;
    // Differentiate the continuous direction so the polar seam cannot widen the rails.
    float railDensity = 0.72 * fwidth(z * twist) + facets / (TAU * max(radius, 0.007) * RENDERSIZE.y);
    float railAA = clamp(railDensity, 0.001, 0.35);
    float rail = repeatingBand(railPhase, 0.042, railAA);
    float inlay = repeatingBand(railPhase - 0.13, 0.014, railAA);
    float railGlow = exp(-11.0 * abs(fract(railPhase + 0.5) - 0.5));
    float railsResolved = 1.0 - smoothstep(0.18, 0.64, railDensity);
    float panel = (0.32 + 0.68 * pow(max(1.0 - 4.0 * local * local, 0.0), 2.0))
                  * (0.48 + 0.52 * cos(TAU * ribPhase) * visible);
    float breath = 0.64 + 0.36 * cos(theta * 2.0 - 1.2 * t + 0.55 * z);
    float mist = exp(-0.15 * z) * smoothstep(0.04, 0.15, radius);
    vec3 surface = shadow.rgb * (0.55 + 1.5 * panel) + railColor.rgb * (0.055 * panel);
    vec3 lines = railColor.rgb * mix(0.055, 0.57 * rail + 0.12 * inlay + 0.13 * bloom * railGlow, railsResolved);
    lines += ribColor.rgb * (0.72 * rib + 0.50 * rim + 0.27 * bloom * ribGlow);
    vec3 core = mix(shadow.rgb * 0.19, railColor.rgb * 0.08, exp(-7.0 * radius));
    vec3 rgb = core + mist * (surface + lines * breath);
    gl_FragColor = vec4(clamp(rgb, 0.0, 1.0), 1.0);
}
