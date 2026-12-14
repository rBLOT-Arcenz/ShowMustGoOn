shader_type canvas_item;
render_mode blend_add;

uniform vec3 glow_color : source_color = vec3(0.55, 0.93, 0.95);
uniform float strength = 0.5;
uniform float glow_pixels = 22.0;

const int SAMPLES = 40;
const float GOLDEN_ANGLE = 2.399963;

float neon(vec3 color) {
	return smoothstep(0.08, 0.35, min(color.g, color.b) - color.r);
}

void fragment() {
	float glow = 0.0;
	float total = 0.0;
	for (int i = 0; i < SAMPLES; i++) {
		float distance_ratio = sqrt(float(i) / float(SAMPLES));
		float angle = float(i) * GOLDEN_ANGLE;
		float weight = 1.0 - distance_ratio;
		vec2 offset = vec2(cos(angle), sin(angle)) * distance_ratio * glow_pixels * TEXTURE_PIXEL_SIZE;
		glow += neon(texture(TEXTURE, UV + offset).rgb) * weight;
		total += weight;
	}
	float core = neon(texture(TEXTURE, UV).rgb);
	COLOR = vec4(glow_color * (glow / total * 1.6 + core * 0.4) * strength, 1.0);
}
