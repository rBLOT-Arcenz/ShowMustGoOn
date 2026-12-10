using System;
using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class Combo : Node
{
	[Export] public int[] Thresholds { get; set; } = { 0, 5, 15, 30 };
	[Export] public float[] Multipliers { get; set; } = { 1f, 2f, 3f, 5f };
	[Export] public string[] Labels { get; set; } = { "", "WOW !", "IT ROCKS !", "LOVE YOU !" };
	[Export] public int TiersLostOnMiss { get; set; } = 1;

	public Stat Streak { get; private set; }
	public int Tier { get; private set; }
	public float Multiplier { get; private set; } = 1f;
	public string Label { get; private set; } = "";

	public override void _Ready()
	{
		Streak = new Stat();
		GameEvents.Instance.NoteJudged += OnNoteJudged;

		if (Thresholds.Length != Multipliers.Length || Thresholds.Length != Labels.Length)
		{
			GD.PushError("Invalid number of thresholds, Multipliers and labels");
		}
	}

	private void OnNoteJudged(Judgement judgement)
	{
		switch (judgement)
		{
			case Judgement.Perfect:
				Streak.Add(1);
				break;
			case Judgement.Good:
				Streak.Add(1);
				break;
			case Judgement.Miss:
				DropTiers(TiersLostOnMiss);
				break;
		}
		UpdateTier();
		GameEvents.Instance.EmitNoteScored(judgement, Multiplier);
	}

	private void DropTiers(int count)
	{
		Tier = Math.Max(Tier-count, 0);
		Streak.Set(Thresholds[Tier]);
	}

	private void UpdateTier()
	{
		for (int i = Thresholds.Length - 1; i >= 0; i--)
		{
			if (Streak.Value >= Thresholds[i])
			{
				Tier = i;
				Multiplier = Multipliers[i];
				Label = Labels[i];
				return;
			}
		}
	}
	
	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
			GameEvents.Instance.NoteJudged -= OnNoteJudged;
	}
}
