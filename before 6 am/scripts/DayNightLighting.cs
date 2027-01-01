using Godot;

namespace Before6AM
{
	public partial class DayNightLighting : Node
	{
		[Export] public DirectionalLight3D SunLight { get; set; }
		[Export] public WorldEnvironment WorldEnv { get; set; }
		[Export] public GameClock Clock { get; set; }

		// Untuk test manual di Inspector (0.0 = 18:00, 0.5 = 00:00, 1.0 = 06:00)
		[Export(PropertyHint.Range, "0,1,0.01")]
		public float DebugProgress { get; set; } = 0.0f;

		private ShaderMaterial _skyMat;

		public override void _Ready()
		{
			if (WorldEnv?.Environment?.Sky?.SkyMaterial is ShaderMaterial mat)
				_skyMat = mat;

			if (Clock != null)
				Clock.TimeChanged += OnTimeChanged;

			ApplyTimeProgress(DebugProgress);
		}

		private void OnTimeChanged(string formattedTime)
		{
			// Format "HH:MM" dari 18:00 (menit 0) sampai 06:00 (menit 720)
			string[] parts = formattedTime.Split(':');
			if (parts.Length != 2) return;
			if (!int.TryParse(parts[0], out int hour) || !int.TryParse(parts[1], out int minute)) return;

			int minutesSince18 = (hour >= 18) ? (hour - 18) * 60 + minute : (hour + 6) * 60 + minute;
			float t = Mathf.Clamp(minutesSince18 / 720.0f, 0.0f, 1.0f);
			ApplyTimeProgress(t);
		}

		public void ApplyTimeProgress(float t)
		{
			// t: 0.00 (18:00 Senja) -> 0.125 (19:30 Malam) -> 0.875 (04:30 Subuh) -> 1.00 (06:00 Pagi)
			float nightMix;
			if (t < 0.125f)
				nightMix = Mathf.SmoothStep(0.0f, 0.125f, t);
			else if (t <= 0.875f)
				nightMix = 1.0f;
			else
				nightMix = Mathf.Lerp(1.0f, 0.15f, Mathf.SmoothStep(0.875f, 1.0f, t));

			_skyMat?.SetShaderParameter("night_mix", nightMix);

			if (SunLight != null)
			{
				Color duskColor = new Color("ffbe88");
				Color nightColor = new Color("5872a8");
				Color dawnColor = new Color("ffd6a8");

				Color c = (t <= 0.5f)
					? duskColor.Lerp(nightColor, nightMix)
					: nightColor.Lerp(dawnColor, 1.0f - nightMix);

				float energy = (t <= 0.5f)
					? Mathf.Lerp(1.15f, 0.22f, nightMix)
					: Mathf.Lerp(0.22f, 0.75f, 1.0f - nightMix);

				SunLight.LightColor = c;
				SunLight.LightEnergy = energy;
			}
		}
	}
}