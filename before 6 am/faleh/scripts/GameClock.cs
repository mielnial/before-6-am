using Godot;

public partial class GameClock : Node
{
    [Signal] public delegate void TimeChangedEventHandler(string formattedTime);
    [Signal] public delegate void TimeExpiredEventHandler();

    [Export] public float RealDurationSeconds { get; set; } = 420f;

    private double _elapsedSeconds;
    private int _lastMinuteKey = -1;
    private bool _expired;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Pausable;
        _lastMinuteKey = 0;
        EmitSignal(SignalName.TimeChanged, "18:00");
    }

    private string FormatTime(int gameMinutes)
    {
        int totalMinutes = 18 * 60 + gameMinutes;
        int hour = (totalMinutes / 60) % 24;
        int minute = totalMinutes % 60;
        return $"{hour:D2}:{minute:D2}";
    }

    public override void _Process(double delta)
    {
        if (_expired || RealDurationSeconds <= 0f) return;
        _elapsedSeconds += delta;
        int currentMinute = Mathf.Clamp((int)((_elapsedSeconds / RealDurationSeconds) * 720.0), 0, 720);
        if (currentMinute == _lastMinuteKey) return;
        _lastMinuteKey = currentMinute;
        EmitSignal(SignalName.TimeChanged, FormatTime(currentMinute));
        if (currentMinute >= 720) { _expired = true; EmitSignal(SignalName.TimeExpired); }
    }

    public void ResetClock()
    {
        _elapsedSeconds = 0.0;
        _lastMinuteKey = 0;
        _expired = false;
        EmitSignal(SignalName.TimeChanged, FormatTime(0));
    }
}
