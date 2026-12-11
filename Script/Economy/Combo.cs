using System;
using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class Combo : Node
{
	[Export] public EconomyTuning Tuning { get; set; }
	
	public Stat Streak { get; private set; }
	public int Tier { get; private set; }
	public float Multiplier { get; private set; } = 1f;
	public string Label { get; private set; } = "";

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}
		
		Streak = new Stat();
		GameEvents.Instance.NoteJudged += OnNoteJudged;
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
				DropTiers(Tuning.TiersLostOnMiss);
				break;
		}
		UpdateTier();
		GameEvents.Instance.EmitNoteScored(judgement, Multiplier);
	}

	private void DropTiers(int count)
	{
		if (Tuning.ComboTiers.Count == 0)
		{
			Streak.Set(0);
			return;
		} 
		Tier = Math.Max(Tier-count, 0);
		Streak.Set(Tuning.ComboTiers[Tier].Threshold);
	}

	private void UpdateTier()
	{
		for (int i = Tuning.ComboTiers.Count - 1; i >= 0; i--)
		{
			if (Streak.Value >= Tuning.ComboTiers[i].Threshold)
			{
				Tier = i;
				Multiplier = Tuning.ComboTiers[i].Multiplier;
				Label = Tuning.ComboTiers[i].Label;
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
