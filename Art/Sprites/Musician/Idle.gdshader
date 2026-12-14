shader_type canvas_item;

uniform bool is_playing = false;
uniform float sway_pixels = 6.0;
uniform float bob_pixels = 5.0;
uniform float speed = 1.7;

void vertex() {
	if (is_playing) {
		float phase = MODEL_MATRIX[3].x * 0.011;
		float height = 1.0 - UV.y;
		VERTEX.x += sin(TIME * speed + phase) * sway_pixels * height;
		VERTEX.y -= (0.5 + 0.5 * sin(TIME * speed * 2.0 + phase)) * bob_pixels * height;
	}
}
