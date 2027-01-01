using Godot;
using System.Collections.Generic;

namespace Before6AM
{
	public partial class InteractableSwitch : Node3D, IInteractable
	{
		[Export] public NodePath[] TargetLights { get; set; }

		private readonly List<OmniLight3D> _lights = new();
		private MeshInstance3D _tombolMesh;
		private bool _isOn = true;
		private string _roomLabel = "Lampu";

		public override void _Ready()
		{
			var body = new StaticBody3D
			{
				Name = "SwitchBody",
				CollisionLayer = 3,
				CollisionMask = 1
			};
			var col = new CollisionShape3D
			{
				Shape = new BoxShape3D { Size = new Vector3(0.115f, 0.14f, 0.06f) },
				Position = new Vector3(0f, 0f, 0.03f)
			};
			body.AddChild(col);
			AddChild(body);

			CallDeferred(nameof(SetupTargets));
		}

		private void SetupTargets()
		{
			Node3D switchRoot = GetParent<Node3D>() ?? this;
			_tombolMesh = switchRoot.GetNodeOrNull<MeshInstance3D>("Tombol_Lampu");

			if (TargetLights != null && TargetLights.Length > 0)
			{
				foreach (var path in TargetLights)
				{
					var light = GetNodeOrNull<OmniLight3D>(path);
					if (light != null) _lights.Add(light);
				}
			}
			else
			{
				ResolveLightsByName(switchRoot);
			}

			if (_lights.Count > 0)
				_isOn = _lights[0].Visible;

			UpdateSwitchVisual();
		}

		private void ResolveLightsByName(Node3D switchRoot)
		{
			string switchName = switchRoot.Name;
			string[] lightNames;

			switch (switchName)
			{
				case "Saklar_Depan":
					_roomLabel = "Lampu Depan";
					lightNames = new[] { "Lampu_Kanopi_1", "Lampu_Kanopi_2", "Lampu_Kanopi_3", "Lampu_Kanopi_4" };
					break;
				case "Saklar_RuangTamu":
					_roomLabel = "Lampu Ruang Tamu";
					lightNames = new[] { "Lampu_RuangTamu", "Lampu_Lorong" };
					break;
				case "Saklar_RuangMakan":
					_roomLabel = "Lampu Ruang Makan";
					lightNames = new[] { "Lampu_RuangMakan" };
					break;
				case "Saklar_Dapur":
					_roomLabel = "Lampu Dapur";
					lightNames = new[] { "Lampu_Dapur" };
					break;
				case "Saklar_Teras":
					_roomLabel = "Lampu Teras";
					lightNames = new[] { "Lampu_Teras" };
					break;
				case "Saklar_KamarTidur":
					_roomLabel = "Lampu Kamar Tidur";
					lightNames = new[] { "Lampu_KamarTidur" };
					break;
				case "Saklar_KamarMandi":
					_roomLabel = "Lampu Kamar Mandi";
					lightNames = new[] { "Lampu_KamarMandi" };
					break;
				case "Saklar_Gudang":
					_roomLabel = "Lampu Gudang";
					lightNames = new[] { "Lampu_Gudang" };
					break;
				default:
					_roomLabel = "Lampu";
					lightNames = System.Array.Empty<string>();
					break;
			}

			Node propsRoot = switchRoot.GetParent()?.GetParent();
			if (propsRoot == null) return;

			foreach (string lightName in lightNames)
			{
				Node found = propsRoot.FindChild(lightName, true, false);
				if (found is OmniLight3D omni)
					_lights.Add(omni);
			}
		}

		public string GetPrompt(ToolType activeTool) =>
			_isOn ? $"[E] Matikan {_roomLabel}" : $"[E] Nyalakan {_roomLabel}";

		public bool CanInteract(ToolType activeTool) => true;

		public void Interact(ToolType activeTool)
		{
			_isOn = !_isOn;
			foreach (var light in _lights)
			{
				if (IsInstanceValid(light))
					light.Visible = _isOn;
			}
			UpdateSwitchVisual();
		}

		private void UpdateSwitchVisual()
		{
			if (_tombolMesh != null)
				_tombolMesh.RotationDegrees = new Vector3(_isOn ? -10f : 10f, 0f, 0f);
		}
	}
}