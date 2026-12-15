shader_type canvas_item;

uniform vec4 outline_color : source_color = vec4(1.0);
uniform float outline_width = 0.0;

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
