using Godot;

public partial class HorrorManager : Node
{
    [Signal] public delegate void DarkAngelTriggeredEventHandler();

    [Export]public RadioManager RadioManager { get; set; }
    [Export] public Godot.Collections.Array<Light3D> RoomLights { get; set; } = new();
    [Export] public float MaxIgnoreSeconds { get; set; } = 30f;

    private float[] _baseEnergies = System.Array.Empty<float>();
    private  int _activeRadios;
    private double _ignoreTimer, _flickerTimer;
    private bool _lightsOn = true, _darkAngelFired;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Pausable;
        _baseEnergies = new float[RoomLights.Count];
        for (int i = 0; i < RoomLights.Count; i++)
            _baseEnergies[i] = RoomLights[i]?.LightEnergy ?? 0f;
        if (RadioManager == null) return;
        RadioManager.RadioActivated += _ => _activeRadios++;
        RadioManager.RadioDeactivated += OnRadioDeactivated;
    }

    private void ApplyLights(bool on)
    {
        _lightsOn = on;
        for (int i = 0; i < RoomLights.Count; i++)
            if (RoomLights[i] !=null) RoomLights[i].LightEnergy = on ? _baseEnergies[i] : 0f;
    }

    private void OnRadioDeactivated(string radioId)
    {
        _activeRadios = Mathf.Max(0, _activeRadios -1);
        if (_activeRadios > 0 || _darkAngelFired) return;
        _ignoreTimer = 0.0;
        _flickerTimer = 0.0;
        ApplyLights(true);
    }

    public override void _Process(double delta)
    {
        if (_darkAngelFired || _activeRadios <= 0 || MaxIgnoreSeconds <= 0f) return;
        _ignoreTimer += delta;
        if (_ignoreTimer >= MaxIgnoreSeconds)
        {
            _darkAngelFired = true; ApplyLights(false);
            EmitSignal(SignalName.DarkAngelTriggered); return;
        }
        float ratio = Mathf.Clamp((float)(_ignoreTimer / MaxIgnoreSeconds), 0f, 1f);
        if ((_flickerTimer += delta) < Mathf.Lerp(0.6f, 0.06f, ratio)) return;
        _flickerTimer = 0.0;
        ApplyLights(!_lightsOn);
    }
}