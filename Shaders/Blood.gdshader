shader_type canvas_item;

// Blood creeping in from the edges of the screen. amount 0 is clear and 1 is a screen mostly covered.
uniform float amount : hint_range(0.0, 1.0) = 0.0;
// A slight red tint over the whole view when badly hurt. 0 is none and 1 is the full tint.
uniform float tint : hint_range(0.0, 1.0) = 0.0;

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
    vec4 result = vec4(0.0);
    if (amount > 0.001) {
        vec2 uv = UV;
        float edge_x = min(uv.x, 1.0 - uv.x) * 1.78;
        float edge_y = min(uv.y, 1.0 - uv.y);
        float edge = min(edge_x, edge_y);
        float blobs = fbm(uv * vec2(7.0 * 1.78, 7.0));
        float drips = fbm(vec2(uv.x * 22.0, uv.y * 1.5 + 3.0));
        float pulse = 1.0 + 0.04 * sin(TIME * 3.0) * amount;
        // The blood stays a frame round the picture: the middle, where the figures and prompts are, is never covered.
        float reach = pow(min(amount, 0.93), 1.2) * 0.095 * pulse;
        float field = edge + 0.02 + (blobs - 0.5) * 0.28 + (drips - 0.5) * 0.08 * step(edge_x, edge_y + 0.5);
        float blood = 1.0 - smoothstep(reach - 0.025, reach, field);
        float shade = fbm(uv * 30.0);
        vec3 dark = vec3(0.28, 0.0, 0.02);
        vec3 bright = vec3(0.62, 0.03, 0.05);
        vec3 color = mix(dark, bright, shade);
        float rim = smoothstep(reach - 0.06, reach, field) * blood;
        color = mix(color, dark * 0.7, rim * 0.5);
        float haze = (1.0 - smoothstep(0.0, reach + 0.08, edge)) * 0.08 * amount;
        // Thick at the rim of the screen and thin where it reaches in, so what stands under a tongue of it still shows.
        float cover = mix(0.88, 0.5, smoothstep(0.0, reach + 0.06, edge));
        result = vec4(color, max(blood * cover, haze));
    }

    // A flat red wash lifts the blacks and drowns the figures of a dark room, so it gathers toward the corners and leaves only a trace in the middle.
    float from_middle = length((UV - vec2(0.5)) * vec2(1.25, 1.0));
    float tint_alpha = (0.015 + 0.17 * smoothstep(0.22, 0.75, from_middle)) * tint;
    float alpha = result.a + tint_alpha * (1.0 - result.a);
    vec3 tint_color = vec3(0.75, 0.04, 0.06);
    vec3 color = alpha > 0.0 ? (result.rgb * result.a + tint_color * tint_alpha * (1.0 - result.a)) / alpha : vec3(0.0);
    COLOR = vec4(color, alpha);
}
