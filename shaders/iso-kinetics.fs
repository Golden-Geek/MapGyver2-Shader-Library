/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Iso Kinetics",
  "CATEGORIES": ["Patterns"],
  "DESCRIPTION": "An isometric tessellation with traveling face insets and phased geometric light. Tune the gaps, pulse, orientation, and face colors.",
  "INPUTS": [
    {"NAME":"scale","LABEL":"Tiles/Density","TYPE":"float","DEFAULT":10.2,"MIN":3,"MAX":34},
    {"NAME":"rotation","LABEL":"Tiles/Rotation","TYPE":"float","DEFAULT":0,"MIN":-3.141593,"MAX":3.141593},
    {"NAME":"grout","LABEL":"Tiles/Gap","TYPE":"float","DEFAULT":0.051,"MIN":0,"MAX":0.24},
    {"NAME":"inset","LABEL":"Tiles/Face Inset","TYPE":"float","DEFAULT":0.18,"MIN":0,"MAX":0.56},
    {"NAME":"pulse","LABEL":"Wave/Depth","TYPE":"float","DEFAULT":0.76,"MIN":0,"MAX":1},
    {"NAME":"waveScale","LABEL":"Wave/Frequency","TYPE":"float","DEFAULT":0.81,"MIN":0.15,"MAX":2.5},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":1.15,"MIN":-4,"MAX":4},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":1.28,"MIN":0,"MAX":6.283185},
    {"NAME":"rightTint","LABEL":"Colors/Right Face","TYPE":"color","DEFAULT":[0.068,0.49,0.51,1]},
    {"NAME":"leftTint","LABEL":"Colors/Left Face","TYPE":"color","DEFAULT":[0.21,0.83,0.71,1]},
    {"NAME":"topTint","LABEL":"Colors/Top Face","TYPE":"color","DEFAULT":[1,0.56,0.28,1]},
    {"NAME":"ground","LABEL":"Colors/Grout","TYPE":"color","DEFAULT":[0.018,0.043,0.085,1]},
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.5,0.5],"MIN":[0,0],"MAX":[1,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

void main() {
    vec2 p = (isf_FragNormCoord - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * scale;
    float c = cos(rotation);
    float s = sin(rotation);
    p = vec2(c * p.x - s * p.y, s * p.x + c * p.y);
    vec2 period = vec2(1.732051, 3.0);
    vec2 centerA = floor(p / period + 0.5) * period;
    vec2 centerB = (floor(p / period) + 0.5) * period;
    vec2 a = p - centerA;
    vec2 b = p - centerB;
    vec2 local = dot(a, a) < dot(b, b) ? a : b;
    vec2 center = p - local;
    // Orient the seam rays down and the bright face up in ISF coordinates.
    local.y = -local.y;
    vec2 q = abs(local);
    float border = 0.866025 - max(q.x, dot(q, vec2(0.5, 0.866025)));
    float faceRight = dot(local, vec2(0.866025, 0.5));
    float faceLeft = dot(local, vec2(-0.866025, 0.5));
    float faceVertical = -local.y;
    float lead = max(max(faceRight, faceLeft), faceVertical);
    float runnerUp = max(min(faceRight, faceLeft), min(max(faceRight, faceLeft), faceVertical));
    float seam = (lead - runnerUp) / 1.732051;
    vec3 tint = faceVertical == lead ? topTint.rgb : (faceRight >= faceLeft ? rightTint.rgb : leftTint.rgb);
    float t = TIME * speed + phase;
    vec2 cursor = (pointerPosition - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0) * scale;
    vec2 centerOfWave = vec2(c * cursor.x - s * cursor.y, s * cursor.x + c * cursor.y);
    float travel = length((center - centerOfWave) * vec2(0.84, 1.1) - vec2(2.4 * cos(0.28 * t), 0.0));
    float wave = 0.5 + 0.5 * sin(waveScale * travel - 1.7 * t);
    float aa = max(0.001, 0.75 * scale / RENDERSIZE.y);
    float outer = smoothstep(grout - aa, grout + aa, min(border, seam));
    float insetDepth = inset * (0.15 + 0.85 * mix(0.45, wave, pulse));
    float inner = smoothstep(grout + insetDepth - aa, grout + insetDepth + aa, min(border, seam));
    float brightness = mix(0.7, 0.24 + 0.76 * wave, pulse);
    vec3 face = tint * brightness * mix(0.58, 1.0, inner);
    face += 0.16 * tint * outer * exp(-13.0 * abs(border - grout - insetDepth));
    gl_FragColor = vec4(mix(ground.rgb, clamp(face, 0.0, 1.0), outer), 1.0);
}
