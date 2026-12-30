using Godot;

public partial class HUD : CanvasLayer
{
    [Export] public GameClock Clock { get; set; }
    [Export] public Label ClockLabel { get; set; }
    [Export] public Label MissionLabel { get; set; }
    [Export] public Label PromptLabel { get; set; }
    [Export] public Label WarningLabel { get; set; }
    [Export] public Label BagWeightLabel { get; set; }
    [Export] public HBoxContainer HotbarContainer { get; set; }
    [Export] public float WarningDuration { get; set; } = 2.0f;

    private double _warningTimer;

    public override void _Ready()
    {
        if (PromptLabel != null) PromptLabel.Text = "";
        if (WarningLabel != null) WarningLabel.Text = "";
        if (Clock != null) Clock.TimeChanged += SetClockTime;
        SetSelectedSlot(0);
    }

    public override void _Process(double delta)
    {
        if (_warningTimer <= 0.0) return;
        _warningTimer -= delta;
        if (_warningTimer <= 0.0 && WarningLabel != null) WarningLabel.Text = "";
    }

    public void SetClockTime(string t) { if (ClockLabel != null) ClockLabel.Text = t;}
    public void SetPrompt(string t) { if (PromptLabel !=null) PromptLabel.Text = t; }
    public void SetMissionProgress(string t) { if (MissionLabel != null) MissionLabel.Text = t; }
    public void SetBagWeight(float current, float max)
    { if (BagWeightLabel != null) BagWeightLabel.Text = $"Kresek: {current:0.#}/{max:0.#} kg";}
    public void ShowWrongToolWarning(string msg = "Alat tidak cocok! Tidak bisa menggunakan alat ini.")
    { if (WarningLabel != null) { WarningLabel.Text = msg; _warningTimer = WarningDuration; } }
    public void SetSelectedSlot(int index)
    {
        if (HotbarContainer == null) return;
        for (int i = 0; i < HotbarContainer.GetChildCount(); i++)
            if (HotbarContainer.GetChild(i) is CanvasItem slot)
                slot.Modulate = i == index ? Colors.White : new Color(0.6f, 0.6f, 0.6f, 0.65f);
    }
}
   