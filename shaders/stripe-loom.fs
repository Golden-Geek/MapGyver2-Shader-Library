/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Stripe Loom",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "Traveling stripes with adjustable angle, spacing and softness. Set the background alpha to zero to use it as a moving mask.",
  "INPUTS": [
    {"NAME":"density","LABEL":"Pattern/Density","TYPE":"float","DEFAULT":13,"MIN":1,"MAX":64},
    {"NAME":"duty","LABEL":"Pattern/Stripe Width","TYPE":"float","DEFAULT":0.32,"MIN":0.02,"MAX":0.98},
    {"NAME":"angle","LABEL":"Pattern/Angle","TYPE":"float","DEFAULT":-28,"MIN":-180,"MAX":180},
    {"NAME":"softness","LABEL":"Pattern/Softness","TYPE":"float","DEFAULT":0.035,"MIN":0,"MAX":0.4},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.6,"MIN":-3,"MAX":3},
    {"NAME":"foreground","LABEL":"Colors/Foreground","TYPE":"color","DEFAULT":[0.13,0.87,0.7,1]},
    {"NAME":"background","LABEL":"Colors/Background","TYPE":"color","DEFAULT":[0.013,0.022,0.05,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 p = (isf_FragNormCoord - pointerPosition) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float a = radians(angle + 50.0 * (pointerPosition.y - 0.5));
    float phase = density * dot(p, vec2(cos(a), sin(a))) - TIME * speed;
    float edge = max(fwidth(phase) * 0.5, softness);
    float distanceToStripe = abs(fract(phase) - 0.5);
    gl_FragColor = mix(background, foreground, 1.0 - smoothstep(duty * 0.5 - edge, duty * 0.5 + edge, distanceToStripe));
}
