shader_type canvas_item;

uniform float saturation : hint_range(0.0, 1.0) = 0.0;
uniform float brightness : hint_range(0.0, 1.0) = 0.6;

void fragment() {
	vec3 gray = vec3(dot(COLOR.rgb, vec3(0.299, 0.587, 0.114)));
	COLOR.rgb = mix(gray, COLOR.rgb, saturation) * brightness;
}
