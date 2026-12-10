shader_type canvas_item;

// Fades rolling text out at the top and bottom of its window, so no band has to be drawn over the picture behind it.
uniform float top = 0.0;
uniform float bottom = 10000.0;
uniform float soft = 24.0;

varying float canvas_y;

void vertex() {
	canvas_y = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).y;
}

void fragment() {
	COLOR.a *= smoothstep(top, top + soft, canvas_y) * (1.0 - smoothstep(bottom - soft, bottom, canvas_y));
}
