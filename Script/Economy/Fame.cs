using System;
using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class Fame : Node
{
    [Export] public float PerfectGain { get; set; } = 3f;
    [Export] public float GoodGain { get; set; } = 1f;
    [Export] public float MissLoss { get; set; } = 0f;

    [Export] public float DecayRatePerSecond { get; set; } = 0.1f;

    public Stat Spectators { get; private set; }

    public override void _Ready()
    {
        Spectators = new Stat();
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.NoteJudged += OnNoteJudged;
        }
        else
        {
            GD.PushError("Fame: GameEvents.Instance is null, NoteJudged not connected");
        }
    }

    public override void _ExitTree()
    {
        if (GameEvents.Instance != null)
        {
            GameEvents.Instance.NoteJudged -= OnNoteJudged;
        }
    }

    public override void _Process(double delta)
    {
        float deltaFloat = (float)delta;
        Spectators.Remove(Spectators.Value * DecayRatePerSecond * deltaFloat);
        if (Spectators.Value < 1)
        {
            Spectators.Set(0);
        }
    }

    private void OnNoteJudged(Judgement judgement)
    {
        switch (judgement)
        {
            case Judgement.Perfect:
                Spectators.Add(PerfectGain);
                break;
            case Judgement.Good:
                Spectators.Add(GoodGain);
                break;
            case Judgement.Miss:
                Spectators.Remove(MissLoss);
                break;
        }
    }
}
