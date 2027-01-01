using Godot;

namespace Before6AM
{
	public partial class PlayerController : CharacterBody3D
	{
		[Export] public float WalkSpeed { get; set; } = 4.2f;
		[Export] public float SprintSpeed { get; set; } = 6.5f;
		[Export] public float JumpVelocity { get; set; } = 4.5f;
		[Export] public float MouseSensitivity { get; set; } = 0.0022f;

		private Node3D _head;
		private float _pitchRad = 0f;
		private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

		public override void _Ready()
		{
			_head = GetNode<Node3D>("Head");
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}

		public override void _UnhandledInput(InputEvent @event)
		{
			if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
			{
				Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
					? Input.MouseModeEnum.Visible
					: Input.MouseModeEnum.Captured;
			}

			if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
			{
				RotateY(-motion.Relative.X * MouseSensitivity);
				_pitchRad = Mathf.Clamp(
					_pitchRad - motion.Relative.Y * MouseSensitivity,
					Mathf.DegToRad(-85f),
					Mathf.DegToRad(85f)
				);
				_head.Rotation = new Vector3(_pitchRad, 0f, 0f);
			}
		}

		public override void _PhysicsProcess(double delta)
		{
			Vector3 vel = Velocity;
			if (!IsOnFloor())
				vel.Y -= _gravity * (float)delta;

			if (Input.IsKeyPressed(Key.Space) && IsOnFloor())
				vel.Y = JumpVelocity;

			float x = 0f, z = 0f;
			if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) x -= 1f;
			if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) x += 1f;
			if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up)) z -= 1f;
			if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down)) z += 1f;

			Vector3 dir = (Transform.Basis * new Vector3(x, 0f, z)).Normalized();
			float speed = Input.IsKeyPressed(Key.Shift) ? SprintSpeed : WalkSpeed;

			if (dir != Vector3.Zero)
			{
				vel.X = dir.X * speed;
				vel.Z = dir.Z * speed;
			}
			else
			{
				vel.X = Mathf.MoveToward(vel.X, 0f, speed);
				vel.Z = Mathf.MoveToward(vel.Z, 0f, speed);
			}

			Velocity = vel;
			MoveAndSlide();
		}
	}
}