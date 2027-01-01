using Godot;

namespace Before6AM
{
	public partial class InteractableDrawer : Node3D, IInteractable
	{
		[Export] public float SlideDistance { get; set; } = 0.30f;
		[Export] public float DrawerWidth { get; set; } = 0.54f;
		[Export] public float DrawerHeight { get; set; } = 0.24f;
		[Export] public float OpenSpeed { get; set; } = 7.0f;

		private bool _isOpen = false;
		private float _currentSlide = 0f;
		private Vector3 _closedPos;

		public override void _Ready()
		{
			_closedPos = Position;

			var body = new StaticBody3D
			{
				Name = "DrawerBody",
				CollisionLayer = 3,
				CollisionMask = 1
			};
			var col = new CollisionShape3D
			{
				Shape = new BoxShape3D { Size = new Vector3(DrawerWidth, DrawerHeight, 0.10f) },
				Position = new Vector3(0, 0, 0.03f)
			};
			body.AddChild(col);
			AddChild(body);
		}

		public string GetPrompt(ToolType activeTool) =>
			_isOpen ? "[E] Tutup Laci" : "[E] Buka Laci";

		public bool CanInteract(ToolType activeTool) => true;

		public void Interact(ToolType activeTool)
		{
			_isOpen = !_isOpen;
		}

		public override void _Process(double delta)
		{
			float target = _isOpen ? SlideDistance : 0f;
			if (Mathf.IsEqualApprox(_currentSlide, target)) return;

			_currentSlide = Mathf.Lerp(_currentSlide, target, Mathf.Min(1f, OpenSpeed * (float)delta));
			Position = _closedPos + Basis.Z.Normalized() * _currentSlide;
		}
	}
}
