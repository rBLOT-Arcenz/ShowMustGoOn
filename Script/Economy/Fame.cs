using System;
using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Economy;

public partial class Fame : Node
{
	[Export] public UpgradeInventory Inventory { get; set; }
	[Export] public float MissLoss { get; set; } = 0f;

	[Export] public float DecayRatePerSecond { get; set; } = 0.1f;

	public Stat Spectators { get; private set; }

	public override void _Ready()
	{
		Spectators = new Stat(0f, 0f, 1000f);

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
		Spectators.Remove(Spectators.Value * DecayRatePerSecond * deltaFloat);
	}

	private void OnNoteScored(Judgement judgement, float comboMultiplier)
	{
		switch (judgement)
		{
			case Judgement.Perfect:
			case Judgement.Good:
				Spectators.Add(comboMultiplier * GetSpectatorMultiplier());
				break;
			case Judgement.Miss:
				Spectators.Remove(MissLoss);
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
}
