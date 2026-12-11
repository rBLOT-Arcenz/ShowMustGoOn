using System;
using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Economy;

public partial class Fame : Node
{
	[Export] public EconomyTuning Tuning { get; set; }
	[Export] public UpgradeInventory Inventory { get; set; }
	public Stat Spectators { get; private set; }

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}
		
		Spectators = new Stat(0f, 0f, Tuning.MaxSpectators);

		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteScored += OnNoteScored;
		}
		else
		{
			GD.PushError("Fame: GameEvents.Instance is null, NoteScored not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteScored -= OnNoteScored;
		}
	}

	public override void _Process(double delta)
	{
		float deltaFloat = (float)delta;
		Spectators.Set(Spectators.Value * Mathf.Pow(Tuning.RetentionPerSecond, (float)delta));
	}

	private void OnNoteScored(Judgement judgement, float comboMultiplier)
	{
		switch (judgement)
		{
			case Judgement.Perfect:
			case Judgement.Good:
				Spectators.Add(comboMultiplier * GetSpectatorMultiplier() * GetPerfectMultiplier(judgement));
				break;
			case Judgement.Miss:
				Spectators.Remove(Tuning.SpectatorsLostOnMiss);
				break;
		}
	}

	private float GetSpectatorMultiplier()
	{
		if (Inventory == null)
		{
			return 1f;
		}

		return Inventory.GetStat(UpgradeStat.SpectatorGain);
	}

	private float GetPerfectMultiplier(Judgement judgement)
	{
		if (Inventory == null || judgement != Judgement.Perfect)
		{
			return 1f;
		}
		
		return Inventory.GetStat(UpgradeStat.PerfectGain);
	}
}
