using System;
using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class Fame : Node
{
	[Export] public Combo Combo { get; set; }
	[Export] public float MissLoss { get; set; } = 0f;

	[Export] public float DecayRatePerSecond { get; set; } = 0.1f;

	public Stat Spectators { get; private set; }

	public override void _Ready()
	{
		Spectators = new Stat(0f, 0f, 1000f);
		if (Combo == null)
		{
			GD.PushError("Fame: Combo is null");
		}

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
			case Judgement.Good:
				Spectators.Add(GetComboMultiplier() * GetPubMultiplier());
				break;
			case Judgement.Miss:
				Spectators.Remove(MissLoss);
				break;
		}
	}

	private float GetComboMultiplier()
	{
		if (Combo == null)
		{
			return 1f;
		}

		return Combo.Multiplier;
	}

	//TODO : Pub (upgrade)
	private float GetPubMultiplier()
	{
		return 1f;
	}
}
