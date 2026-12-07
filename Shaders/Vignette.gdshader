shader_type canvas_item;

uniform float darkness : hint_range(0.0, 1.0) = 0.35;
uniform float tint_strength : hint_range(0.0, 1.0) = 0.0;
uniform vec4 tint : source_color = vec4(0.7, 0.05, 0.05, 1.0);

void fragment() {
    vec2 centered = UV - vec2(0.5);
    centered.x *= 1.25;
    float distance_from_center = length(centered);
    float vignette = smoothstep(0.3, 0.85, distance_from_center);
    vec3 color = mix(vec3(0.0), tint.rgb, tint_strength * vignette);
    COLOR = vec4(color, vignette * darkness + tint_strength * vignette * 0.25);
}
