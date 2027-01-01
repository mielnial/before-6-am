using Godot;

namespace Before6AM
{
	public partial class GrandfatherClock : Node3D
	{
		[Export] public GameClock Clock { get; set; }
		[Export] public AudioStream ChimeSound { get; set; }
		[Export] public float PendulumAngleDeg { get; set; } = 8.0f;

		private Node3D _jarumJam;
		private Node3D _jarumMenit;
		private Node3D _jarumDetik;
		private Node3D _pendulum;
		private AudioStreamPlayer3D _chimePlayer;

		private int _lastChimeHour = -1;
		private float _timeSec = 0f;
		private int _currentHour = 18;
		private int _currentMinute = 0;

		public override void _Ready()
		{
			_jarumJam = FindChild("JarumJam", true, false) as Node3D;
			_jarumMenit = FindChild("JarumMenit", true, false) as Node3D;
			_jarumDetik = FindChild("JarumDetik", true, false) as Node3D;
			_pendulum = FindChild("Pendulum", true, false) as Node3D;

			_chimePlayer = new AudioStreamPlayer3D
			{
				Name = "ChimePlayer",
				MaxDistance = 24f,
				Stream = ChimeSound
			};
			AddChild(_chimePlayer);

			if (Clock != null)
				Clock.TimeChanged += OnTimeChanged;

			UpdateHands(_currentHour, _currentMinute, 0f);
		}

		private void OnTimeChanged(string formattedTime)
		{
			string[] parts = formattedTime.Split(':');
			if (parts.Length != 2) return;
			if (!int.TryParse(parts[0], out int hour) || !int.TryParse(parts[1], out int minute)) return;

			_currentHour = hour;
			_currentMinute = minute;

			// Bunyikan ding-dong tiap tepat pergantian jam (menit == 0) dari 17:00 s/d 06:00
			if (minute == 0 && hour != _lastChimeHour)
			{
				_lastChimeHour = hour;
				PlayChime();
			}
		}

		public void PlayChime()
		{
			if (_chimePlayer != null && _chimePlayer.Stream != null)
				_chimePlayer.Play();
		}

		public override void _Process(double delta)
		{
			_timeSec += (float)delta;
			float simSeconds = (_timeSec * 12f) % 60f;
			UpdateHands(_currentHour, _currentMinute, simSeconds);

			if (_pendulum != null)
			{
				float swing = Mathf.Sin(_timeSec * Mathf.Pi) * Mathf.DegToRad(PendulumAngleDeg);
				_pendulum.Rotation = new Vector3(0f, 0f, swing);
			}
		}

		private void UpdateHands(int hour, int minute, float second)
		{
			// Putar searah jarum jam (negatif terhadap sumbu +Z jika menghadap +Z)
			if (_jarumDetik != null)
				_jarumDetik.Rotation = new Vector3(0f, 0f, -Mathf.DegToRad(second * 6f));

			if (_jarumMenit != null)
				_jarumMenit.Rotation = new Vector3(0f, 0f, -Mathf.DegToRad(minute * 6f));

			if (_jarumJam != null)
			{
				float h12 = (hour % 12) + (minute / 60f);
				_jarumJam.Rotation = new Vector3(0f, 0f, -Mathf.DegToRad(h12 * 30f));
			}
		}
	}
}
