using Godot;

public partial class RadioNode : Node3D
{
    [Signal] public delegate void TurnedOffEventHandler(string radioId);

    [Export] public string RadioId { get; set; } = "ruang_tamu";

    public bool IsActive { get; private set; }
    public string InteractionPrompt => IsActive ? "Tekan E untuk mematikan radio" : "";

    public void Activate()
    {
        if (IsActive) return;
        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive) return;
        IsActive = false;
        EmitSignal(SignalName.TurnedOff, RadioId);
    }

    public void Interact(string toolId) => Deactivate();
}