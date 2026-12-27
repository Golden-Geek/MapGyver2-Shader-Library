/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Silhouette Scanner",
  "CATEGORIES": ["Texture Effects"],
  "DESCRIPTION": "Turn a moving silhouette into a luminous projection of scan lines, a traveling light sheet, and colored outlines.",
  "INPUTS": [
    {"NAME":"subjectImage","LABEL":"Silhouette Input","TYPE":"image"},
    {"NAME":"threshold","LABEL":"Input/Threshold","TYPE":"float","DEFAULT":0.28,"MIN":0,"MAX":0.96},
    {"NAME":"feather","LABEL":"Input/Feather","TYPE":"float","DEFAULT":0.10,"MIN":0.005,"MAX":0.35},
    {"NAME":"alphaOnly","LABEL":"Input/Use Alpha Only","TYPE":"bool","DEFAULT":false},
    {"NAME":"invertLuma","LABEL":"Input/Invert Luma","TYPE":"bool","DEFAULT":false},
    {"NAME":"density","LABEL":"Scan/Line Density","TYPE":"float","DEFAULT":53,"MIN":8,"MAX":145},
    {"NAME":"bandWidth","LABEL":"Scan/Line Width","TYPE":"float","DEFAULT":0.29,"MIN":0.07,"MAX":0.8},
    {"NAME":"angle","LABEL":"Scan/Tilt (deg)","TYPE":"float","DEFAULT":-13,"MIN":-180,"MAX":180},
    {"NAME":"rate","LABEL":"Scan/Sweep Speed","TYPE":"float","DEFAULT":0.29,"MIN":-2,"MAX":2},
    {"NAME":"phase","LABEL":"Scan/Phase","TYPE":"float","DEFAULT":0.24,"MIN":0,"MAX":1},
    {"NAME":"rimWidth","LABEL":"Outline/Radius","TYPE":"float","DEFAULT":0.008,"MIN":0.002,"MAX":0.045},
    {"NAME":"glow","LABEL":"Outline/Glow","TYPE":"float","DEFAULT":0.73,"MIN":0,"MAX":1.5},
    {"NAME":"ghost","LABEL":"Outline/Color Offset","TYPE":"float","DEFAULT":0.014,"MIN":0,"MAX":0.075},
    {"NAME":"ink","LABEL":"Colors/Scan Lines","TYPE":"color","DEFAULT":[0.045,0.84,0.82,1]},
    {"NAME":"accent","LABEL":"Colors/Outline","TYPE":"color","DEFAULT":[1,0.23,0.52,1]},
    {"NAME":"backdrop","LABEL":"Colors/Backdrop","TYPE":"color","DEFAULT":[0.012,0.022,0.061,1]},
    {"NAME":"transparentBackground","LABEL":"Colors/Transparent Backdrop","TYPE":"bool","DEFAULT":false}
  ]
}*/

// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Golden Geek

float maskAt(vec2 uv) {
    vec4 texel = IMG_NORM_PIXEL(subjectImage, uv);
    float luminance = dot(texel.rgb, vec3(0.2126, 0.7152, 0.0722));
    if (invertLuma) luminance = 1.0 - luminance;
    float inputValue = alphaOnly ? texel.a : luminance * texel.a;
    return smoothstep(threshold, threshold + feather, inputValue);
}

void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 aspect = vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    vec2 p = (uv - 0.5) * aspect;
    float alpha = maskAt(uv);
    vec2 delta = rimWidth / aspect;
    float left = maskAt(uv - vec2(delta.x, 0.0));
    float right = maskAt(uv + vec2(delta.x, 0.0));
    float down = maskAt(uv - vec2(0.0, delta.y));
    float up = maskAt(uv + vec2(0.0, delta.y));
    float edge = max(max(max(left, right), max(down, up)), alpha)
                 - min(min(min(left, right), min(down, up)), alpha);
    float blur = 0.25 * (maskAt(uv + 2.5 * delta) + maskAt(uv - 2.5 * delta)
                        + maskAt(uv + 2.5 * vec2(delta.x, -delta.y))
                        + maskAt(uv + 2.5 * vec2(-delta.x, delta.y)));
    float separation = max(maskAt(uv - vec2(ghost / aspect.x, -0.3 * ghost)) - alpha, 0.0);

    float a = radians(angle);
    float sweepY = dot(p, vec2(sin(a), cos(a)));
    float t = TIME * rate + phase;
    float mag = abs(fract(sweepY - t + 0.5) - 0.5);
    float sweep = exp(-17.0 * mag);
    float stripe = density * sweepY - 0.19 * sin(16.0 * p.x) + 1.25 * t;
    float aa = clamp(fwidth(stripe) * 0.62, 0.001, 0.45);
    float scan = 1.0 - smoothstep(bandWidth * 0.5 - aa, bandWidth * 0.5 + aa, abs(fract(stripe) - 0.5));
    scan = mix(scan, bandWidth, smoothstep(0.15, 0.45, aa));
    float dash = 0.69 + 0.31 * sin(47.0 * p.x + 0.88 * cos(stripe * 0.3));
    float face = alpha * (0.11 + 0.62 * scan * dash + 0.63 * sweep);
    vec3 surface = ink.rgb * face + vec3(0.52, 0.78, 0.89) * (sweep * scan * alpha * 0.28);
    vec3 emission = surface + accent.rgb * (0.63 * edge + 0.38 * separation)
                    + ink.rgb * (0.19 * glow * max(blur - alpha, 0.0)) + ink.rgb * 0.13 * glow * edge;
    float coverage = clamp(max(max(0.88 * face, 0.76 * edge), 0.37 * separation)
                           + 0.24 * glow * max(blur - alpha, 0.0), 0.0, 1.0);
    if (transparentBackground) {
        gl_FragColor = vec4(clamp(emission / max(coverage, 0.00001), 0.0, 1.0), coverage);
    } else {
        vec3 ground = backdrop.rgb * (0.55 + 0.45 * exp(-2.2 * dot(p, p)));
        gl_FragColor = vec4(clamp(emission + ground * (1.0 - coverage), 0.0, 1.0), 1.0);
    }
}
