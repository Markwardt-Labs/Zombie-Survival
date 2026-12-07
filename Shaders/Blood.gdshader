shader_type canvas_item;

// Blood creeping in from the edges of the screen. amount 0 is clear and 1 is a screen mostly covered.
uniform float amount : hint_range(0.0, 1.0) = 0.0;

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float value_noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p) {
    float total = 0.0;
    float weight = 0.5;
    for (int i = 0; i < 4; i++) {
        total += value_noise(p) * weight;
        p = p * 2.03 + vec2(7.3, 1.9);
        weight *= 0.5;
    }
    return total;
}

void fragment() {
    if (amount <= 0.001) {
        COLOR = vec4(0.0);
    } else {
        vec2 uv = UV;
        float edge_x = min(uv.x, 1.0 - uv.x) * 1.78;
        float edge_y = min(uv.y, 1.0 - uv.y);
        float edge = min(edge_x, edge_y);
        float blobs = fbm(uv * vec2(7.0 * 1.78, 7.0));
        float drips = fbm(vec2(uv.x * 22.0, uv.y * 1.5 + 3.0));
        float pulse = 1.0 + 0.04 * sin(TIME * 3.0) * amount;
        float reach = amount * 0.18 * pulse;
        float field = edge + (blobs - 0.5) * 0.4 + (drips - 0.5) * 0.12 * step(edge_x, edge_y + 0.5);
        float blood = 1.0 - smoothstep(reach - 0.025, reach, field);
        float shade = fbm(uv * 30.0);
        vec3 dark = vec3(0.28, 0.0, 0.02);
        vec3 bright = vec3(0.62, 0.03, 0.05);
        vec3 color = mix(dark, bright, shade);
        float rim = smoothstep(reach - 0.06, reach, field) * blood;
        color = mix(color, dark * 0.7, rim * 0.5);
        float haze = (1.0 - smoothstep(0.0, reach + 0.08, edge)) * 0.16 * amount;
        float alpha = max(blood * 0.88, haze);
        COLOR = vec4(color, alpha);
    }
}
