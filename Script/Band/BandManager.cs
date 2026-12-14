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

	[Export] public Upgrade MusicianUpgrade { get; private set; }
	[Export] public Instruments StartingInstrument { get; private set; } = Instruments.Guitar;
	[Export] public Godot.Collections.Array<Instruments> StartingUnlocked { get; private set; } = new() { Instruments.Guitar };

	private readonly Dictionary<Instruments, MusicianProgress> _progresses = new();
	private readonly List<Instruments> _unlocked = new();

	public Instruments Current { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased += OnUpgradePurchased;
			GameEvents.Instance.InstrumentSelected += OnInstrumentSelected;
			GameEvents.Instance.NoteJudged += OnNoteJudged;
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
			GameEvents.Instance.NoteJudged -= OnNoteJudged;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Tuning is null, creating one...");
			Tuning = new BandTuning();
		}

		foreach (Instruments instrument in Enum.GetValues<Instruments>())
		{
			CreateProgress(instrument);
			EmitXpChanged(instrument);
		}

		foreach (Instruments instrument in StartingUnlocked)
		{
			Unlock(instrument);
		}
		Unlock(StartingInstrument);

		Current = StartingInstrument;
		GameEvents.Instance?.EmitInstrumentChanged(Current);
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

	private void CreateProgress(Instruments instrument)
	{
		if (!Tuning.StartingLevelPerMusician.TryGetValue(instrument, out int startingLevel))
		{
			startingLevel = 1;
		}

		_progresses[instrument] = new MusicianProgress(Tuning.XpPerLevel, startingLevel);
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
		if (!IsUnlocked(instrument) || instrument == Current)
		{
			return;
		}

		Current = instrument;
		GameEvents.Instance.EmitInstrumentChanged(Current);
	}

	private void OnNoteJudged(Judgement judgement)
	{
		if (!_progresses.TryGetValue(Current, out MusicianProgress progress))
		{
			return;
		}

		int lastLevel = progress.Level;

		switch (judgement)
		{
			case Judgement.Perfect:
				progress.AddXp(Tuning.XpPerPerfect);
				break;
			case Judgement.Good:
				progress.AddXp(Tuning.XpPerGood);
				break;
			default:
				return;
		}

		EmitXpChanged(Current);

		if (progress.Level != lastLevel)
		{
			GameEvents.Instance.EmitMusicianLevelChanged(Current, progress.Level);
			GD.Print("Leveling : ", Current, " ", progress.Level);
		}
	}

	private void OnUpgradePurchased(Upgrade upgrade, int level)
	{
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
