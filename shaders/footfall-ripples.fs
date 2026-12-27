/*{
  "ISFVSN": "2",
  "CREDIT": "Golden Geek",
  "LABEL": "Footfall Ripples",
  "CATEGORIES": ["Feedback Effects"],
  "DESCRIPTION": "Every movement in a body matte disturbs a water surface. Ripples propagate and fade as the performer stands still.",
  "INPUTS": [
    {"NAME":"subjectImage","LABEL":"Silhouette Input","TYPE":"image"},
    {"NAME":"threshold","LABEL":"Input/Threshold","TYPE":"float","DEFAULT":0.28,"MIN":0,"MAX":0.96},
    {"NAME":"feather","LABEL":"Input/Feather","TYPE":"float","DEFAULT":0.10,"MIN":0.005,"MAX":0.35},
    {"NAME":"alphaOnly","LABEL":"Input/Use Alpha Only","TYPE":"bool","DEFAULT":false},
    {"NAME":"invertLuma","LABEL":"Input/Invert Luma","TYPE":"bool","DEFAULT":false},
    {"NAME":"impact","LABEL":"Water/Impact","TYPE":"float","DEFAULT":0.93,"MIN":0,"MAX":2},
    {"NAME":"spread","LABEL":"Water/Wave Spread","TYPE":"float","DEFAULT":0.39,"MIN":0,"MAX":1},
    {"NAME":"damping","LABEL":"Water/Damping Half Life (s)","TYPE":"float","DEFAULT":0.42,"MIN":0.06,"MAX":1.6},
    {"NAME":"calm","LABEL":"Water/Clear Ripples","TYPE":"bool","DEFAULT":false},
    {"NAME":"relief","LABEL":"Light/Surface Relief","TYPE":"float","DEFAULT":1.15,"MIN":0,"MAX":2},
    {"NAME":"showSubject","LABEL":"Light/Subject Glow","TYPE":"float","DEFAULT":0.27,"MIN":0,"MAX":1},
    {"NAME":"direction","LABEL":"Light/Direction (deg)","TYPE":"float","DEFAULT":-36,"MIN":-180,"MAX":180},
    {"NAME":"deep","LABEL":"Colors/Water","TYPE":"color","DEFAULT":[0.009,0.035,0.105,1]},
    {"NAME":"crest","LABEL":"Colors/Crests","TYPE":"color","DEFAULT":[0.11,0.73,0.87,1]},
    {"NAME":"warm","LABEL":"Colors/Glints","TYPE":"color","DEFAULT":[0.99,0.56,0.28,1]}
  ],
  "PASSES": [{"TARGET":"waveState","WIDTH":"$WIDTH / 2","HEIGHT":"$HEIGHT / 2","PERSISTENT":true,"FLOAT":true},{}]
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

float heightAt(vec2 uv) {
    vec4 state = IMG_NORM_PIXEL(waveState, uv);
    return (state.r * 2.0 - 1.0) * state.a;
}

void main() {
    vec2 uv = isf_FragNormCoord;
    float subject = maskAt(uv);
    if (PASSINDEX == 0) {
        if (calm) {
            gl_FragColor = vec4(0.5, 0.5, subject, 1.0);
            return;
        }
        float dt = clamp(TIMEDELTA, 0.001, 0.022);
        float stepSize = 60.0 * dt;
        vec2 delta = max(1.0 / RENDERSIZE, mix(0.0029, 0.012, spread) * vec2(RENDERSIZE.y / RENDERSIZE.x, 1.0));
        vec4 prior = IMG_NORM_PIXEL(waveState, uv);
        float h = (2.0 * prior.r - 1.0) * prior.a;
        float v = (2.0 * prior.g - 1.0) * prior.a;
        float neighbor = heightAt(uv + vec2(delta.x, 0.0)) + heightAt(uv - vec2(delta.x, 0.0))
                       + heightAt(uv + vec2(0.0, delta.y)) + heightAt(uv - vec2(0.0, delta.y));
        // The bounded step and coefficient keep the four-neighbor integration stable.
        float entered = subject - prior.b * prior.a;
        v = (v + 0.17 * stepSize * (neighbor - 4.0 * h)) * exp2(-dt / damping);
        v = clamp(v + 0.41 * impact * entered, -0.91, 0.91);
        vec2 border = min(uv, 1.0 - uv);
        float absorb = mix(0.57, 1.0, smoothstep(0.006, 0.062, min(border.x, border.y)));
        v *= absorb;
        h = clamp((h + v * stepSize) * exp2(-0.74 * dt) * absorb, -0.97, 0.97);
        gl_FragColor = vec4(vec2(h, v) * 0.5 + 0.5, subject, 1.0);
    } else {
        vec2 delta = max(1.0 / IMG_SIZE(waveState), 0.0058 * vec2(RENDERSIZE.y / RENDERSIZE.x, 1.0));
        float h = heightAt(uv);
        vec2 slope = vec2(heightAt(uv + vec2(delta.x, 0.0)) - heightAt(uv - vec2(delta.x, 0.0)),
                          heightAt(uv + vec2(0.0, delta.y)) - heightAt(uv - vec2(0.0, delta.y)));
        float angle = radians(direction);
        vec2 light = vec2(cos(angle), sin(angle));
        float gleam = dot(slope, light) * relief;
        float wave = clamp(0.29 * abs(h) + 1.12 * abs(gleam), 0.0, 1.0);
        float spark = pow(clamp(2.6 * max(gleam, 0.0), 0.0, 1.0), 2.4);
        float outline = abs(maskAt(uv + delta) - maskAt(uv - delta));
        vec2 p = (uv - 0.5) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
        vec3 surface = deep.rgb * (0.62 + 0.57 * exp(-2.5 * dot(p, p)) + 0.17 * h);
        surface += crest.rgb * (wave * 0.91 + showSubject * (0.20 * outline + 0.043 * subject));
        surface += warm.rgb * spark * 0.68;
        gl_FragColor = vec4(clamp(surface, 0.0, 1.0), 1.0);
    }
}
