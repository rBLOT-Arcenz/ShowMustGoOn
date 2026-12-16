using System;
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
	private bool _isLossPaused;
	private bool _isMusicTransition;
	private bool _hasHitSincePause;
	private bool _isShowEnded;

	public IReadOnlyStat Spectators { get { return _spectators; } }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteScored += OnNoteScored;
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
			GameEvents.Instance.MusicTransitionStarted += OnMusicTransitionStarted;
			GameEvents.Instance.ShowEnded += OnShowEnded;
		}
		else
		{
			GD.PushError("Fame: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteScored -= OnNoteScored;
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
			GameEvents.Instance.MusicTransitionStarted -= OnMusicTransitionStarted;
			GameEvents.Instance.ShowEnded -= OnShowEnded;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Fame: Tuning is null, creating one...");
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
		if (_isLossPaused || _isShowEnded)
		{
			return;
		}

		_spectators.Set(_spectators.Value * Mathf.Pow(Tuning.RetentionPerSecond, (float)delta));
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		if (_isMusicTransition)
		{
			return;
		}

		_isLossPaused = _hasHitSincePause;
		_hasHitSincePause = false;
	}

	private void OnMusicTransitionStarted()
	{
		_isMusicTransition = true;
		_isLossPaused = true;
	}

	private void OnShowEnded()
	{
		_isShowEnded = true;
	}

	private void OnNoteScored(Judgement judgement, Instruments musician, float comboMultiplier)
	{
		_isMusicTransition = false;
		_isLossPaused = false;

		if (judgement != Judgement.Miss)
		{
			_hasHitSincePause = true;
		}

		switch (judgement)
		{
			case Judgement.Perfect:
			case Judgement.Good:
				float multiplier = comboMultiplier;
				multiplier *= ApplyMultiplier(UpgradeStat.SpectatorGain);
				multiplier *= ApplyMultiplier(UpgradeStat.MusicGain);
				if (judgement == Judgement.Perfect)
				{
					multiplier *= ApplyMultiplier(UpgradeStat.PerfectGain);
				}

				AnnounceMusicians(multiplier);
				_spectators.Add(GetBaseGain() * multiplier);
				break;
			case Judgement.Miss:
				if (!_isShowEnded)
				{
					_spectators.Remove(Tuning.SpectatorsLostOnMiss);
				}

				break;
		}
	}

	private void OnSpectatorsChanged(float oldValue, float newValue)
	{
		GameEvents.Instance?.EmitSpectatorsChanged(newValue);
	}

	private float GetBaseGain()
	{
		if (BandManager == null)
		{
			return 1f;
		}

		return BandManager.GetTotalLevel();
	}

	private void AnnounceMusicians(float multiplier)
	{
		if (BandManager == null)
		{
			return;
		}

		foreach (Instruments instrument in Enum.GetValues<Instruments>())
		{
			if (BandManager.IsUnlocked(instrument))
			{
				GameEvents.Instance?.EmitSpectatorsGained(instrument, BandManager.GetLevel(instrument) * multiplier);
			}
		}
	}

	private float ApplyMultiplier(UpgradeStat stat)
	{
		float multiplier = GetMultiplier(stat);
		if (multiplier > 1f)
		{
			GameEvents.Instance?.EmitMultiplierApplied(stat, multiplier);
		}

		return multiplier;
	}

	private float GetMultiplier(UpgradeStat stat)
	{
		if (Inventory == null)
		{
			return 1f;
		}

		return Inventory.GetStat(stat);
	}
}
