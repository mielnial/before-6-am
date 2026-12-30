using Godot;
using System.Collections.Generic;

public partial class RadioManager : Node
{
    [Signal] public delegate void RadioActivatedEventHandler(string radioId);
    [Signal] public delegate void RadioDeactivatedEventHandler(string radioId);

    [Export] public Godot.Collections.Array<RadioNode> Radios { get; set; } = new();
    [Export] public float IntervalSeconds { get; set; } = 35f;

    private readonly RandomNumberGenerator _rng = new();
    private double _timer;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Pausable;
        _rng.Randomize();
        foreach (RadioNode radio in Radios)
        {
            if (radio == null) continue;
            radio.TurnedOff += OnRadioTurnedOff;
        }
    }

    private void OnRadioTurnedOff(string radioId)
     => EmitSignal(SignalName.RadioDeactivated, radioId);

    public override void _Process(double delta)
    {
        if (IntervalSeconds <= 0f || Radios.Count == 0) return;
        _timer +=delta;
        if (_timer < IntervalSeconds) return;
        _timer = 0.0;
        var inactive = new List<RadioNode>();
        foreach (RadioNode r in Radios)
            if (r != null && !r.IsActive) inactive.Add(r);
        if (inactive.Count == 0) return;
        RadioNode picked = inactive[_rng.RandiRange(0, inactive.Count - 1)];
        picked.Activate();
        EmitSignal(SignalName.RadioActivated, picked.RadioId);
    }
}