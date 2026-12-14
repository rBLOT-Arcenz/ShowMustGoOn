shader_type canvas_item;

uniform bool is_playing = false;
uniform float sway_pixels = 6.0;
uniform float bob_pixels = 5.0;
uniform float speed = 1.7;
uniform vec4 outline_color : source_color = vec4(1.0);
uniform float outline_width = 0.0;

void vertex() {
	if (is_playing) {
		float phase = MODEL_MATRIX[3].x * 0.011;
		float height = 1.0 - UV.y;
		VERTEX.x += sin(TIME * speed + phase) * sway_pixels * height;
		VERTEX.y -= (0.5 + 0.5 * sin(TIME * speed * 2.0 + phase)) * bob_pixels * height;
	}
}

void fragment() {
	if (outline_width > 0.0) {
		float silhouette = 0.0;
		for (int i = 0; i < 16; i++) {
			float angle = TAU * float(i) / 16.0;
			vec2 offset = vec2(cos(angle), sin(angle)) * outline_width * TEXTURE_PIXEL_SIZE;
			silhouette = max(silhouette, texture(TEXTURE, UV + offset).a);
		}

		vec4 outline = vec4(outline_color.rgb, silhouette);
		COLOR = mix(outline, COLOR, COLOR.a);
	}
}
