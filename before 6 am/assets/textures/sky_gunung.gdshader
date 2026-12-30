shader_type sky;

uniform vec3 sky_top_color : source_color = vec3(0.10, 0.14, 0.28);
uniform vec3 sky_horizon_color : source_color = vec3(0.80, 0.44, 0.26);
uniform vec3 ground_color : source_color = vec3(0.05, 0.07, 0.05);
uniform float night_mix : hint_range(0.0, 1.0) = 0.0;

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

// Fungsi tinggi pegunungan periodik 360 derajat (tanpa garis sambungan)
float ridge(float a, float seed) {
	float n = 0.0;
	n += 0.50 * (1.0 - abs(sin(a * 3.0 + seed)));
	n += 0.28 * (1.0 - abs(sin(a * 7.0 + seed * 1.7 + 1.2)));
	n += 0.14 * sin(a * 13.0 + seed * 2.3) * 0.5 + 0.07;
	n += 0.08 * (1.0 - abs(sin(a * 23.0 + seed * 3.1)));
	return clamp(n, 0.0, 1.0);
}

void sky() {
	vec3 dir = normalize(EYEDIR);
	float y = dir.y;
	float angle = atan(dir.z, dir.x);

	// Warna langit dasar + transisi malam
	vec3 night_top = vec3(0.015, 0.02, 0.05);
	vec3 night_hor = vec3(0.04, 0.06, 0.12);
	vec3 top_col = mix(sky_top_color, night_top, night_mix);
	vec3 hor_col = mix(sky_horizon_color, night_hor, night_mix);

	float sky_grad = pow(clamp(y, 0.0, 1.0), 0.45);
	vec3 col = mix(hor_col, top_col, sky_grad);

	// Disk matahari / bulan dari DirectionalLight3D pertama
	if (LIGHT0_ENABLED) {
		float sun_dot = max(dot(dir, LIGHT0_DIRECTION), 0.0);
		float sun_glow = pow(sun_dot, 10.0) * 0.45 * (1.0 - night_mix * 0.8);
		float sun_disc = smoothstep(0.9975, 0.9993, sun_dot);
		col += LIGHT0_COLOR * (sun_glow + sun_disc * 1.8);
	}

	// Bintang halus saat malam
	if (y > 0.05 && night_mix > 0.05) {
		vec2 star_uv = floor(dir.xz / max(y, 0.15) * 90.0);
		float st = hash21(star_uv);
		if (st > 0.992) {
			col += vec3(0.85, 0.9, 1.0) * night_mix * smoothstep(0.05, 0.35, y) * 0.8;
		}
	}

	// 3 lapis siluet gunung 360 derajat di cakrawala
	float h_far = 0.025 + ridge(angle, 0.4) * 0.145;
	float h_mid = 0.010 + ridge(angle, 2.7) * 0.095;
	float h_near = -0.005 + ridge(angle, 5.1) * 0.055;

	vec3 m_far = mix(hor_col * 0.48 + vec3(0.04, 0.04, 0.08), vec3(0.03, 0.04, 0.08), night_mix);
	vec3 m_mid = mix(hor_col * 0.28 + vec3(0.03, 0.05, 0.05), vec3(0.02, 0.03, 0.05), night_mix);
	vec3 m_near = mix(vec3(0.04, 0.07, 0.04), vec3(0.012, 0.02, 0.018), night_mix);

	if (y < h_far) {
		float mist = smoothstep(0.0, h_far, y) * 0.25;
		col = mix(m_far, hor_col, mist);
	}
	if (y < h_mid) {
		col = m_mid;
	}
	if (y < h_near) {
		col = m_near;
	}
	if (y < -0.015) {
		col = mix(m_near, ground_color, smoothstep(-0.015, -0.08, y));
	}

	COLOR = col;
}
