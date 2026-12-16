using System;
using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class Combo : Node
{
	[Export] public EconomyTuning Tuning { get; private set; }

	private Stat _streak;

	public IReadOnlyStat Streak { get { return _streak; } }
	public int Tier { get; private set; }
	public float Multiplier { get; private set; } = 1f;
	public string Label { get; private set; } = "";

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged += OnNoteJudged;
		}
		else
		{
			GD.PushError("Combo: GameEvents.Instance is null, NoteJudged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged -= OnNoteJudged;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Combo: Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}

		_streak = new Stat();
		ValidateTiers();
	}

	private void ValidateTiers()
	{
		for (int i = 0; i < Tuning.ComboTiers.Count; i++)
		{
			if (Tuning.ComboTiers[i] == null)
			{
				GD.PushError($"Combo: tier {i} is empty");
				return;
			}

			if (i > 0 && Tuning.ComboTiers[i].Threshold <= Tuning.ComboTiers[i - 1].Threshold)
			{
				GD.PushWarning($"Combo: tier {i} threshold must be greater than tier {i - 1} threshold");
			}
		}
	}

	private void OnNoteJudged(Judgement judgement, Instruments musician)
	{
		int previousTier = Tier;

		switch (judgement)
		{
			case Judgement.Perfect:
			case Judgement.Good:
				_streak.Add(1);
				break;
			case Judgement.Miss:
				DropTiers(Tuning.TiersLostOnMiss);
				break;
		}
		UpdateTier();
		GameEvents.Instance?.EmitNoteScored(judgement, musician, Multiplier);
		GameEvents.Instance?.EmitComboChanged((int)_streak.Value, GetTier(Tier), GetTier(Tier + 1));

		if (Tier > previousTier)
		{
			GameEvents.Instance?.EmitComboTierReached(GetTier(Tier));
		}
	}

	private ComboTier GetTier(int index)
	{
		if (index < 0 || index >= Tuning.ComboTiers.Count)
		{
			return null;
		}

		return Tuning.ComboTiers[index];
	}

	private void DropTiers(int count)
	{
		if (Tuning.ComboTiers.Count == 0)
		{
			_streak.Set(0);
			return;
		}

		Tier = Math.Max(Tier - count, 0);
		_streak.Set(Tuning.ComboTiers[Tier].Threshold);
	}

	private void UpdateTier()
	{
		for (int i = Tuning.ComboTiers.Count - 1; i >= 0; i--)
		{
			if (_streak.Value >= Tuning.ComboTiers[i].Threshold)
			{
				Tier = i;
				Multiplier = Tuning.ComboTiers[i].Multiplier;
				Label = Tuning.ComboTiers[i].Label;
				return;
			}
		}
	}
}
