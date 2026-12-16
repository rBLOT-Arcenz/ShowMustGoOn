using System.Collections.Generic;
using System;
using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Band;

[GlobalClass]
public partial class BandManager : Node
{
	[Export] public BandTuning Tuning { get; private set; }

	[Export] public Upgrade OpeningUpgrade { get; private set; }
	[Export] public Upgrade MusicianUpgrade { get; private set; }
	[Export] public UpgradeInventory Inventory { get; private set; }
	[Export] public Instruments StartingInstrument { get; private set; } = Instruments.Guitar;
	[Export] public Godot.Collections.Array<Instruments> StartingUnlocked { get; private set; } = new() { Instruments.Guitar };

	private readonly Dictionary<Instruments, MusicianProgress> _progresses = new();
	private readonly List<Instruments> _unlocked = new();
	private bool _hasSelection;

	public Instruments Current { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased += OnUpgradePurchased;
			GameEvents.Instance.InstrumentSelected += OnInstrumentSelected;
			GameEvents.Instance.NoteScored += OnNoteScored;
		}
		else
		{
			GD.PushError("BandManager: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased -= OnUpgradePurchased;
			GameEvents.Instance.InstrumentSelected -= OnInstrumentSelected;
			GameEvents.Instance.NoteScored -= OnNoteScored;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Tuning is null, creating one...");
			Tuning = new BandTuning();
		}

		if (Inventory == null)
		{
			GD.PushError("BandManager: Inventory is null, xp will ignore the shop bonuses");
		}

		foreach (Instruments instrument in Enum.GetValues<Instruments>())
		{
			CreateProgress(instrument);
			EmitXpChanged(instrument);
		}

		if (OpeningUpgrade == null)
		{
			UnlockStartingMusicians();
			Select(StartingInstrument);
		}
	}

	public bool IsUnlocked(Instruments instrument)
	{
		return _unlocked.Contains(instrument);
	}

	public int GetLevel(Instruments instrument)
	{
		if (!_progresses.TryGetValue(instrument, out MusicianProgress progress))
		{
			return 0;
		}

		return progress.Level;
	}

	public int GetTotalLevel()
	{
		int total = 0;
		foreach (Instruments instrument in _unlocked)
		{
			total += GetLevel(instrument);
		}

		return total;
	}

	public int CountMusiciansAtLevel(int level)
	{
		int count = 0;
		foreach (Instruments instrument in _unlocked)
		{
			if (GetLevel(instrument) >= level)
			{
				count++;
			}
		}

		return count;
	}

	private void CreateProgress(Instruments instrument)
	{
		if (!Tuning.StartingLevelPerMusician.TryGetValue(instrument, out int startingLevel))
		{
			startingLevel = 1;
		}

		_progresses[instrument] = new MusicianProgress(Tuning.GetXpPerLevel(), startingLevel);
	}

	private void EmitXpChanged(Instruments instrument)
	{
		if (GameEvents.Instance == null)
		{
			return;
		}

		if (!_progresses.TryGetValue(instrument, out MusicianProgress progress))
		{
			return;
		}

		GameEvents.Instance.EmitMusicianXpChanged(instrument, progress.Level, progress.XpInLevel, progress.XpToNextLevel);
	}

	private void UnlockStartingMusicians()
	{
		foreach (Instruments instrument in StartingUnlocked)
		{
			Unlock(instrument);
		}
		Unlock(StartingInstrument);
	}

	private void Unlock(Instruments instrument)
	{
		if (_unlocked.Contains(instrument))
		{
			return;
		}

		_unlocked.Add(instrument);
		GameEvents.Instance?.EmitInstrumentUnlocked(instrument);
	}

	private void OnInstrumentSelected(Instruments instrument)
	{
		if (!IsUnlocked(instrument))
		{
			return;
		}

		if (_hasSelection && instrument == Current)
		{
			return;
		}

		Select(instrument);
	}

	private void Select(Instruments instrument)
	{
		bool isFirstSelection = !_hasSelection;
		_hasSelection = true;
		Current = instrument;
		GameEvents.Instance?.EmitInstrumentChanged(Current);

		if (isFirstSelection)
		{
			GameEvents.Instance?.EmitConcertStarted();
		}
	}

	private void OnNoteScored(Judgement judgement, Instruments musician, float comboMultiplier)
	{
		if (judgement == Judgement.Miss)
		{
			return;
		}

		if (!_progresses.TryGetValue(musician, out MusicianProgress progress))
		{
			return;
		}

		if (progress.Level == progress.MaxLevel)
		{
			return;
		}

		int lastLevel = progress.Level;
		int gain = GetXpGain(judgement, comboMultiplier);

		progress.AddXp(gain);

		EmitXpChanged(musician);
		GameEvents.Instance?.EmitMusicianXpGained(musician, gain);

		if (progress.Level != lastLevel)
		{
			GameEvents.Instance.EmitMusicianLevelChanged(musician, progress.Level);
		}
	}

	private int GetXpGain(Judgement judgement, float comboMultiplier)
	{
		return Mathf.RoundToInt(comboMultiplier * GetMusicMultiplier() * GetPerfectMultiplier(judgement));
	}

	private float GetMusicMultiplier()
	{
		if (Inventory == null)
		{
			return 1f;
		}

		return Inventory.GetStat(UpgradeStat.MusicGain);
	}

	private float GetPerfectMultiplier(Judgement judgement)
	{
		if (Inventory == null || judgement != Judgement.Perfect)
		{
			return 1f;
		}

		return Inventory.GetStat(UpgradeStat.PerfectGain);
	}

	private void OnUpgradePurchased(Upgrade upgrade, int level)
	{
		if (upgrade == OpeningUpgrade)
		{
			UnlockStartingMusicians();
		}

		if (upgrade == MusicianUpgrade)
		{
			switch (level)
			{
				case 1:
					Unlock(Instruments.Drums);
					break;
				case 2:
					Unlock(Instruments.Bass);
					break;
				case 3:
					Unlock(Instruments.Synth);
					break;
			}
		}
	}
}
