using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Economy;

public partial class Fame : Node
{
	[Export] public EconomyTuning Tuning { get; private set; }
	[Export] public UpgradeInventory Inventory { get; private set; }
	[Export] public BandManager BandManager { get; private set; }

	private Stat _spectators;

	public IReadOnlyStat Spectators { get { return _spectators; } }

	public override void _EnterTree()
	{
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

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}

		if (BandManager == null)
		{
			GD.PushError("Fame: BandManager is null, base gain will be 1");
		}

		_spectators = new Stat(0f, 0f, Tuning.MaxSpectators);
		_spectators.ValueChanged += OnSpectatorsChanged;
	}

	public override void _Process(double delta)
	{
		_spectators.Set(_spectators.Value * Mathf.Pow(Tuning.RetentionPerSecond, (float)delta));
	}

	private void OnNoteScored(Judgement judgement, float comboMultiplier)
	{
		switch (judgement)
		{
			case Judgement.Perfect:
			case Judgement.Good:
				_spectators.Add(GetBaseGain() * comboMultiplier * GetSpectatorMultiplier() * GetPerfectMultiplier(judgement));
				break;
			case Judgement.Miss:
				_spectators.Remove(Tuning.SpectatorsLostOnMiss);
				break;
		}
	}

	private void OnSpectatorsChanged(float oldValue, float newValue)
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.EmitSpectatorsChanged(newValue);
		}
	}

	private float GetBaseGain()
	{
		if (BandManager == null)
		{
			return 1f;
		}

		return BandManager.GetTotalLevel();
	}

	private float GetSpectatorMultiplier()
	{
		if (Inventory == null)
		{
			return 1f;
		}

		return Inventory.GetStat(UpgradeStat.SpectatorGain) * Inventory.GetStat(UpgradeStat.MusicGain);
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
