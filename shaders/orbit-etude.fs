/*{
  "ISFVSN":"2","CREDIT":"Golden Geek","LABEL":"Orbit Etude",
  "CATEGORIES":["Patterns"],
  "DESCRIPTION":"Steer the point that holds a constellation of elliptical orbits, traveling satellites, and etched tracks.",
  "INPUTS":[
    {"NAME":"pointerPosition","LABEL":"Interaction/Pointer Position","TYPE":"point2D","DEFAULT":[0.48,0.54],"MIN":[0,0],"MAX":[1,1]},
    {"NAME":"rings","LABEL":"Orbits/Count","TYPE":"long","DEFAULT":8,"MIN":2,"MAX":16},
    {"NAME":"scale","LABEL":"Orbits/Scale","TYPE":"float","DEFAULT":0.77,"MIN":0.25,"MAX":1.65},
    {"NAME":"stretch","LABEL":"Orbits/Eccentricity","TYPE":"float","DEFAULT":0.46,"MIN":0,"MAX":0.73},
    {"NAME":"fan","LABEL":"Orbits/Fan","TYPE":"float","DEFAULT":1.17,"MIN":0,"MAX":2.4},
    {"NAME":"pointSize","LABEL":"Orbits/Satellite Size","TYPE":"float","DEFAULT":0.014,"MIN":0.004,"MAX":0.044},
    {"NAME":"speed","LABEL":"Motion/Speed","TYPE":"float","DEFAULT":0.64,"MIN":-3,"MAX":3},
    {"NAME":"phase","LABEL":"Motion/Phase","TYPE":"float","DEFAULT":0.74,"MIN":0,"MAX":6.283185},
    {"NAME":"innerTint","LABEL":"Colors/Inner Orbit","TYPE":"color","DEFAULT":[1,0.40,0.17,1]},
    {"NAME":"outerTint","LABEL":"Colors/Outer Orbit","TYPE":"color","DEFAULT":[0.14,0.82,0.87,1]},
    {"NAME":"backgroundTint","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.022,0.03,0.078,1]}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

vec2 rotatePoint(vec2 p, float angle) {
    float c = cos(angle);
    float s = sin(angle);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

void main() {
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 p = (isf_FragNormCoord - pointerPosition) * aspect;
    float pixel = 0.9 / RENDERSIZE.y;
    float t = TIME * speed + phase;
    vec3 emission = vec3(0.0);
    for (int i = 0; i < 16; ++i) {
        if (i >= rings) break;
        float k = float(i);
        float outer = (k + 0.6) / float(rings);
        float radius = scale * mix(0.10, 0.79, outer);
        float compression = 1.0 - stretch * (0.86 + 0.14 * sin(1.7 * k));
        float angle = fan * k * 0.29 + 0.23 * t;
        vec2 q = rotatePoint(p, angle);
        vec2 oval = q / vec2(1.0, compression);
        float runway = abs(length(oval) - radius) * compression;
        float path = 1.0 - smoothstep(0.0012 - pixel, 0.0012 + pixel, runway);
        float bearing = atan(oval.y, oval.x + 0.000001);
        float player = (0.82 + 0.87 * (1.0 - outer)) * t + 2.399963 * k;
        vec2 satellite = radius * vec2(cos(player), compression * sin(player));
        float d = length(q - satellite);
        float dotSize = pointSize * mix(1.0, 0.68, outer);
        float point = 1.0 - smoothstep(dotSize - pixel, dotSize + pixel, d);
        float glow = exp(-d / (dotSize * 2.1));
        float ticks = pow(0.5 + 0.5 * cos(bearing * 32.0), 7.0);
        float arc = pow(0.5 + 0.5 * cos(bearing - player + 0.43), 9.0);
        vec3 tint = mix(innerTint.rgb, outerTint.rgb, outer);
        emission += tint * (path * (0.13 + 0.24 * ticks + 0.30 * arc) + 0.73 * point + 0.31 * glow);
    }
    vec3 rgb = backgroundTint.rgb * (0.65 + 0.40 * exp(-2.2 * dot(p,p)));
    rgb += emission + 0.69 * innerTint.rgb * exp(-2400.0 * dot(p,p));
    gl_FragColor = vec4(clamp(rgb,0.0,1.0),1.0);
}
