using Godot;

namespace Before6AM
{
	public partial class InteractionController : Node
	{
		[Export] public RayCast3D Ray { get; set; }
		[Export] public PlayerHotbar Hotbar { get; set; }
		[Export] public bool ShowWorldPromptE { get; set; } = true;

		[Signal] public delegate void PromptChangedEventHandler(string promptText);
		[Signal] public delegate void WrongToolMessageEventHandler(string message);

		private string _lastPrompt = "";
		private Sprite3D _badgeSprite;
		private Label3D _worldPrompt;

		public override void _Ready()
		{
			if (Ray != null)
				Ray.CollisionMask = 3;

			_badgeSprite = new Sprite3D
			{
				Name = "WorldPromptBadge",
				Texture = CreateCircleBadgeTexture(128),
				PixelSize = 0.00042f,
				Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
				FixedSize = true,
				NoDepthTest = true,
				RenderPriority = 10,
				TopLevel = true,
				Visible = false
			};
			AddChild(_badgeSprite);

			_worldPrompt = new Label3D
			{
				Name = "WorldPromptE",
				Text = "E",
				FontSize = 46,
				OutlineSize = 0,
				PixelSize = 0.00062f,
				Modulate = new Color(1f, 1f, 1f, 1f),
				Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
				FixedSize = true,
				NoDepthTest = true,
				RenderPriority = 11,
				TopLevel = true,
				Visible = false
			};
			AddChild(_worldPrompt);
		}

		private static ImageTexture CreateCircleBadgeTexture(int size)
		{
			var img = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
			float half = (size - 1) * 0.5f;
			float outerR = half - 2f;
			float innerR = outerR - 5f;
			var fill = new Color(0.08f, 0.08f, 0.10f, 0.85f);
			var border = new Color(1f, 1f, 1f, 0.92f);
			var clear = new Color(0f, 0f, 0f, 0f);

			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float d = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half));
					if (d > outerR + 1f)
						img.SetPixel(x, y, clear);
					else if (d > innerR)
					{
						float aa = Mathf.Clamp(outerR + 1f - d, 0f, 1f);
						img.SetPixel(x, y, new Color(border.R, border.G, border.B, border.A * aa));
					}
					else
						img.SetPixel(x, y, fill);
				}
			}
			return ImageTexture.CreateFromImage(img);
		}

		public override void _Process(double delta)
		{
			IInteractable target = FindTarget(out Vector3 anchorPos);
			string prompt = target != null && Hotbar != null
				? target.GetPrompt(Hotbar.ActiveTool)
				: "";

			bool show = ShowWorldPromptE && target != null;
			if (_badgeSprite != null)
			{
				_badgeSprite.Visible = show;
				if (show) _badgeSprite.GlobalPosition = anchorPos;
			}
			if (_worldPrompt != null)
			{
				_worldPrompt.Visible = show;
				if (show) _worldPrompt.GlobalPosition = anchorPos;
			}

			if (prompt != _lastPrompt)
			{
				_lastPrompt = prompt;
				EmitSignal(SignalName.PromptChanged, prompt);
			}
		}

		public override void _UnhandledInput(InputEvent @event)
		{
			if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.E)
			{
				IInteractable target = FindTarget(out _);
				if (target == null || Hotbar == null) return;

				if (target.CanInteract(Hotbar.ActiveTool))
				{
					target.Interact(Hotbar.ActiveTool);
				}
				else
				{
					string msg = "Alat tidak cocok! Tidak bisa menggunakan alat ini.";
					EmitSignal(SignalName.WrongToolMessage, msg);
					GD.Print(msg);
				}
			}
		}

		private IInteractable FindTarget(out Vector3 anchorPos)
		{
			anchorPos = Vector3.Zero;
			if (Ray == null || !Ray.IsColliding()) return null;

			Node current = Ray.GetCollider() as Node;
			var found = FindInteractableInParents(current);
			if (found != null)
			{
				anchorPos = ResolveAnchor(found, current, Ray.GetCollisionPoint());
				return found;
			}

			// Jika terhalang tipis oleh collider bodi furnitur (PropsCollision), cek Layer 2 tepat di belakangnya
			if (current != null && current.Name == "PropsCollision")
			{
				var world = Ray.GetWorld3D();
				if (world != null)
				{
					Vector3 from = Ray.GlobalPosition;
					Vector3 dir = (Ray.GlobalTransform.Basis * Ray.TargetPosition).Normalized();
					float maxDist = from.DistanceTo(Ray.GetCollisionPoint()) + 0.25f;
					var query = PhysicsRayQueryParameters3D.Create(from, from + dir * maxDist, 2);
					var hit = world.DirectSpaceState.IntersectRay(query);
					if (hit.Count > 0 && hit.TryGetValue("collider", out Variant colVar))
					{
						Node subCol = colVar.As<GodotObject>() as Node;
						var subFound = FindInteractableInParents(subCol);
						if (subFound != null)
						{
							Vector3 fallback = hit.TryGetValue("position", out Variant posVar) ? posVar.AsVector3() : Ray.GetCollisionPoint();
							anchorPos = ResolveAnchor(subFound, subCol, fallback);
						}
						return subFound;
					}
				}
			}
			return null;
		}

		private static Vector3 ResolveAnchor(IInteractable target, Node collider, Vector3 fallback)
		{
			if (target is InteractableDoor door)
				return door.GetPromptAnchorPosition();
			if (target is InteractableCurtain curtain)
				return curtain.GetPromptAnchorPosition();
			if (collider is Node3D n3d)
				return n3d.GlobalPosition;
			if (target is Node3D t3d)
				return t3d.GlobalPosition;
			return fallback;
		}

		private static IInteractable FindInteractableInParents(Node node)
		{
			while (node != null)
			{
				if (node is IInteractable interactable)
					return interactable;
				node = node.GetParent();
			}
			return null;
		}
	}
}