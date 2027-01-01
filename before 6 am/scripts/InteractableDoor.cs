using Godot;

namespace Before6AM
{
	public partial class InteractableDoor : Node3D, IInteractable
	{
		[Export] public float OpenAngleDeg { get; set; } = 90f;
		[Export] public float HingeOffsetX { get; set; } = -0.45f;
		[Export] public float DoorWidth { get; set; } = 0.90f;
		[Export] public float DoorHeight { get; set; } = 2.05f;
		[Export] public float BodyCenterX { get; set; } = 0f;
		[Export] public float BodyCenterY { get; set; } = -1f; // < 0 berarti otomatis DoorHeight * 0.5f
		[Export] public float OpenSpeed { get; set; } = 6.0f;
		[Export] public bool TargetParent { get; set; } = false;

		private Node3D _target;
		private bool _isOpen = false;
		private float _currentAngleRad = 0f;
		private Vector3 _closedPos;
		private Basis _closedBasis;
		private StaticBody3D _body;

		public override void _Ready()
		{
			_target = TargetParent ? GetParent<Node3D>() : this;
			if (_target == null) return;

			_closedPos = _target.Position;
			_closedBasis = _target.Basis;

			float cy = BodyCenterY < -0.5f ? DoorHeight * 0.5f : BodyCenterY;

			// Buat collision yang menempel pada daun pintu agar tertutup = tidak bisa ditembus
			_body = new StaticBody3D
			{
				Name = "DoorBody",
				CollisionLayer = 3,
				CollisionMask = 1
			};
			var col = new CollisionShape3D
			{
				Shape = new BoxShape3D { Size = new Vector3(DoorWidth, DoorHeight, 0.08f) },
				Position = new Vector3(BodyCenterX, cy, 0f)
			};
			_body.AddChild(col);
			AddChild(_body);
		}

		public string GetPrompt(ToolType activeTool) =>
			_isOpen ? "[E] Tutup Pintu" : "[E] Buka Pintu";

		public Vector3 GetPromptAnchorPosition()
		{
			if (_body == null) return GlobalPosition;
			float handleX = Mathf.Abs(BodyCenterX) > 0.05f ? BodyCenterX * 1.70f : -HingeOffsetX * 0.72f;
			float handleY = DoorHeight > 1.5f ? 1.0f : (BodyCenterY < -0.5f ? DoorHeight * 0.5f : BodyCenterY);
			return ToGlobal(new Vector3(handleX, handleY, 0f));
		}

		public bool CanInteract(ToolType activeTool) => true;

		public void Interact(ToolType activeTool)
		{
			_isOpen = !_isOpen;
		}

		public override void _Process(double delta)
		{
			if (_target == null) return;
			float targetRad = _isOpen ? Mathf.DegToRad(OpenAngleDeg) : 0f;
			if (Mathf.IsEqualApprox(_currentAngleRad, targetRad)) return;

			_currentAngleRad = Mathf.Lerp(_currentAngleRad, targetRad, Mathf.Min(1f, OpenSpeed * (float)delta));

			Vector3 localHinge = new Vector3(HingeOffsetX, 0f, 0f);
			Vector3 worldHinge = _closedPos + _closedBasis * localHinge;

			Basis rotY = new Basis(Vector3.Up, _currentAngleRad);
			_target.Basis = _closedBasis * rotY;
			_target.Position = worldHinge - _target.Basis * localHinge;
		}
	}
}
