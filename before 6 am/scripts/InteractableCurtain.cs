using Godot;

namespace Before6AM
{
	public partial class InteractableCurtain : Node3D, IInteractable
	{
		[Export] public float OpenScaleX { get; set; } = 0.25f;
		[Export] public float Speed { get; set; } = 6.0f;

		private Node3D _panelKiri;
		private Node3D _panelKanan;
		private bool _isOpen = false;
		private float _currentScaleX = 1.0f;

		public override void _Ready()
		{
			CallDeferred(MethodName.InitCurtain);
		}

		private void InitCurtain()
		{
			Node3D target = GetParent<Node3D>() ?? this;
			_panelKiri = target.GetNodeOrNull<Node3D>("PanelKiri");
			_panelKanan = target.GetNodeOrNull<Node3D>("PanelKanan");

			// Pakai Area3D agar bisa dideteksi InteractRay (Collide With Areas = On) tanpa menghalangi badan player
			var area = new Area3D { Name = "CurtainHitbox" };
			var col = new CollisionShape3D
			{
				Shape = new BoxShape3D { Size = new Vector3(1.05f, 1.0f, 0.14f) },
				Position = new Vector3(0f, -0.5f, 0f)
			};
			area.AddChild(col);
			AddChild(area);
		}

		public string GetPrompt(ToolType activeTool) =>
			_isOpen ? "[E] Tutup Gorden" : "[E] Buka Gorden";

		public Vector3 GetPromptAnchorPosition() => ToGlobal(new Vector3(0f, -0.5f, 0f));

		public bool CanInteract(ToolType activeTool) => true;

		public void Interact(ToolType activeTool) => _isOpen = !_isOpen;

		public override void _Process(double delta)
		{
			float target = _isOpen ? OpenScaleX : 1.0f;
			if (Mathf.IsEqualApprox(_currentScaleX, target)) return;

			_currentScaleX = Mathf.Lerp(_currentScaleX, target, Mathf.Min(1f, Speed * (float)delta));
			if (_panelKiri != null) _panelKiri.Scale = new Vector3(_currentScaleX, 1f, 1f);
			if (_panelKanan != null) _panelKanan.Scale = new Vector3(_currentScaleX, 1f, 1f);
		}
	}
}
