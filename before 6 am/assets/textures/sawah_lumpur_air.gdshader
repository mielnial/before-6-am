shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

uniform vec3 warna_tanah_puncak : source_color = vec3(0.29, 0.19, 0.12);
uniform vec3 warna_tanah_basah : source_color = vec3(0.16, 0.10, 0.06);
uniform vec3 warna_air_sawah : source_color = vec3(0.07, 0.10, 0.09);
uniform float frekuensi_gundukan = 2.1;
uniform float tinggi_air = 0.05;

varying vec3 v_world_pos;

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

float noise2d(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	float a = hash21(i);
	float b = hash21(i + vec2(1.0, 0.0));
	float c = hash21(i + vec2(0.0, 1.0));
	float d = hash21(i + vec2(1.0, 1.0));
	return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float tinggi_tanah(vec2 xz) {
	float n_besar = noise2d(xz * 0.28) * 0.45;
	float n_kecil = noise2d(xz * 3.2) * 0.22 + noise2d(xz * 8.5) * 0.08;
	// Alur gundukan bajakan sawah
	float alur = sin(xz.y * frekuensi_gundukan + n_besar * 3.0) * 0.5 + 0.5;
	return alur * 0.72 + n_kecil - 0.35;
}

void vertex() {
	v_world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec2 xz = v_world_pos.xz;
	float h = tinggi_tanah(xz);

	// Mask air vs tanah basah vs puncak gundukan
	float air_mask = 1.0 - smoothstep(tinggi_air - 0.06, tinggi_air + 0.05, h);
	float puncak_mask = smoothstep(tinggi_air + 0.04, 0.58, h);

	// Warna tanah bergelombang & air sawah
	vec3 col_tanah = mix(warna_tanah_basah, warna_tanah_puncak, puncak_mask);
	ALBEDO = mix(col_tanah, warna_air_sawah, air_mask);

	// Roughness: tanah lembab/kering agak matte (0.82), pinggiran basah (0.35), air licin mengilap (0.05)
	float r_tanah = mix(0.35, 0.85, puncak_mask);
	ROUGHNESS = mix(r_tanah, 0.05, air_mask);
	SPECULAR = mix(0.38, 0.90, air_mask);

	// Normal map prosedural untuk kesan gundukan 3D + riak air tipis
	float eps = 0.04;
	float hx = tinggi_tanah(xz + vec2(eps, 0.0));
	float hz = tinggi_tanah(xz + vec2(0.0, eps));
	vec3 n_tanah = normalize(vec3((h - hx) * 2.2, 1.0, (h - hz) * 2.2));

	float riak_x = sin(xz.x * 7.0 + TIME * 1.4) * 0.015;
	float riak_z = cos(xz.y * 6.5 - TIME * 1.1) * 0.015;
	vec3 n_air = normalize(vec3(riak_x, 1.0, riak_z));

	vec3 n_world = normalize(mix(n_tanah, n_air, air_mask));
	NORMAL = normalize((VIEW_MATRIX * vec4(n_world, 0.0)).xyz);
}
