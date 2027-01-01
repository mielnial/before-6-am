using Godot;

namespace Before6AM
{
	public enum ToolType
	{
		Pel = 1,
		Sapu = 2,
		Obeng = 3,
		Palu = 4,
		Sekop = 5,
		Kresek = 6,
		Ubin = 7,
		Kosong1 = 8,
		Kosong2 = 9
	}

	public partial class PlayerHotbar : Node
	{
		[Signal] public delegate void SelectedSlotChangedEventHandler(int slotIndex);
		[Signal] public delegate void BagWeightChangedEventHandler(float currentWeight, float maxWeight);

		[Export] public float MaxBagWeight { get; set; } = 10f;

		public int SelectedIndex { get; private set; } = 0; // 0..8 (sesuai Slot 1..9)
		public ToolType ActiveTool => (ToolType)(SelectedIndex + 1);
		public float CurrentBagWeight { get; private set; } = 0f;
		public bool CarryingBodyPart { get; private set; } = false;

		public override void _Ready()
		{
			EmitSignal(SignalName.SelectedSlotChanged, SelectedIndex);
			EmitSignal(SignalName.BagWeightChanged, CurrentBagWeight, MaxBagWeight);
		}

		public override void _UnhandledInput(InputEvent @event)
		{
			if (@event is InputEventKey key && key.Pressed && !key.Echo)
			{
				if (key.Keycode >= Key.Key1 && key.Keycode <= Key.Key9)
				{
					SelectSlot((int)(key.Keycode - Key.Key1));
				}
			}
			else if (@event is InputEventMouseButton mb && mb.Pressed)
			{
				if (mb.ButtonIndex == MouseButton.WheelDown)
					SelectSlot((SelectedIndex + 1) % 9);
				else if (mb.ButtonIndex == MouseButton.WheelUp)
					SelectSlot((SelectedIndex + 8) % 9);
			}
		}

		public void SelectSlot(int index)
		{
			SelectedIndex = Mathf.Clamp(index, 0, 8);
			EmitSignal(SignalName.SelectedSlotChanged, SelectedIndex);
			GD.Print($"Slot aktif: {SelectedIndex + 1} ({ActiveTool})");
		}

		public bool TryAddBagWeight(float weight, bool isBodyPart = false)
		{
			if (CurrentBagWeight + weight > MaxBagWeight)
				return false;

			CurrentBagWeight += weight;
			if (isBodyPart) CarryingBodyPart = true;
			EmitSignal(SignalName.BagWeightChanged, CurrentBagWeight, MaxBagWeight);
			return true;
		}

		public void EmptyBag()
		{
			CurrentBagWeight = 0f;
			CarryingBodyPart = false;
			EmitSignal(SignalName.BagWeightChanged, CurrentBagWeight, MaxBagWeight);
		}
	}
}