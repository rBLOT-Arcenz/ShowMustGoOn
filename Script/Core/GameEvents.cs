using Godot;
using ShowMustGoOn.Economy;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Core;

public partial class GameEvents : Node
{
	public static GameEvents Instance { get; private set; }

	[Signal]
	public delegate void NoteJudgedEventHandler(Judgement judgement, Instruments musician);
	
	[Signal] 
	public delegate void NoteScoredEventHandler(Judgement judgement, Instruments musician, float comboMultiplier);

	[Signal]
	public delegate void ComboChangedEventHandler(int streak, ComboTier tier, ComboTier nextTier);

	[Signal]
	public delegate void ComboTierReachedEventHandler(ComboTier tier);

	[Signal]
	public delegate void ComboSplashShownEventHandler(Instruments instrument);

	[Signal]
	public delegate void UpgradePurchasedEventHandler(Upgrade upgrade, int level);

	[Signal]
	public delegate void UpgradeHoveredEventHandler(Upgrade upgrade);

	[Signal]
	public delegate void UpgradeAffordableEventHandler(Upgrade upgrade);

	[Signal]
	public delegate void SpectatorsChangedEventHandler(float spectators);

	[Signal]
	public delegate void SpectatorsGainedEventHandler(Instruments musician, float amount);

	[Signal]
	public delegate void MoneyEarnedEventHandler();

	[Signal]
	public delegate void MultiplierAppliedEventHandler(UpgradeStat stat, float multiplier);

	[Signal]
	public delegate void InstrumentHoveredEventHandler(Instruments instrument);

	[Signal]
	public delegate void InstrumentSelectedEventHandler(Instruments instrument);

	[Signal]
	public delegate void InstrumentChangedEventHandler(Instruments instrument);

	[Signal]
	public delegate void InstrumentUnlockedEventHandler(Instruments instrument);

	[Signal]
	public delegate void MusicianLevelChangedEventHandler(Instruments instrument, int level);

	[Signal]
	public delegate void MusicianXpChangedEventHandler(Instruments instrument, int level, int xpInLevel, int xpToNextLevel);

	[Signal]
	public delegate void MusicianXpGainedEventHandler(Instruments instrument, int amount);

	[Signal]
	public delegate void MusicChangedEventHandler(int music);

	[Signal]
	public delegate void ConcertStartedEventHandler();

	[Signal]
	public delegate void MusicTransitionStartedEventHandler();

	[Signal]
	public delegate void CrowdLevelChangedEventHandler(int level, int maxLevel);

	[Signal]
	public delegate void ShowEndedEventHandler();

	[Signal]
	public delegate void MenuButtonHoveredEventHandler();

	[Signal]
	public delegate void MenuButtonPressedEventHandler();

	public override void _EnterTree()
	{
		Instance = this;
	}

	public override void _ExitTree()
	{
		if (Instance == this)
			Instance = null;
	}

	public void EmitNoteJudged(Judgement judgement, Instruments musician)
	{
		EmitSignal(SignalName.NoteJudged, Variant.From(judgement), Variant.From(musician));
	}

	public void EmitNoteScored(Judgement judgement, Instruments musician, float comboMultiplier)
	{
		EmitSignal(SignalName.NoteScored, Variant.From(judgement), Variant.From(musician), comboMultiplier);
	}

	public void EmitComboChanged(int streak, ComboTier tier, ComboTier nextTier)
	{
		EmitSignal(SignalName.ComboChanged, streak, tier, nextTier);
	}

	public void EmitComboTierReached(ComboTier tier)
	{
		EmitSignal(SignalName.ComboTierReached, tier);
	}

	public void EmitComboSplashShown(Instruments instrument)
	{
		EmitSignal(SignalName.ComboSplashShown, Variant.From(instrument));
	}

	public void EmitUpgradePurchased(Upgrade upgrade, int level)
	{
		EmitSignal(SignalName.UpgradePurchased, upgrade, level);
	}

	public void EmitUpgradeHovered(Upgrade upgrade)
	{
		EmitSignal(SignalName.UpgradeHovered, upgrade);
	}

	public void EmitUpgradeAffordable(Upgrade upgrade)
	{
		EmitSignal(SignalName.UpgradeAffordable, upgrade);
	}

	public void EmitSpectatorsChanged(float spectators)
	{
		EmitSignal(SignalName.SpectatorsChanged, spectators);
	}

	public void EmitSpectatorsGained(Instruments musician, float amount)
	{
		EmitSignal(SignalName.SpectatorsGained, Variant.From(musician), amount);
	}

	public void EmitMoneyEarned()
	{
		EmitSignal(SignalName.MoneyEarned);
	}

	public void EmitMultiplierApplied(UpgradeStat stat, float multiplier)
	{
		EmitSignal(SignalName.MultiplierApplied, Variant.From(stat), multiplier);
	}

	public void EmitInstrumentHovered(Instruments instrument)
	{
		EmitSignal(SignalName.InstrumentHovered, Variant.From(instrument));
	}

	public void EmitInstrumentSelected(Instruments instrument)
	{
		EmitSignal(SignalName.InstrumentSelected, Variant.From(instrument));
	}

	public void EmitInstrumentChanged(Instruments instrument)
	{
		EmitSignal(SignalName.InstrumentChanged, Variant.From(instrument));
	}

	public void EmitInstrumentUnlocked(Instruments instrument)
	{
		EmitSignal(SignalName.InstrumentUnlocked, Variant.From(instrument));
	}

	public void EmitMusicianLevelChanged(Instruments instrument, int level)
	{
		EmitSignal(SignalName.MusicianLevelChanged, Variant.From(instrument), level);
	}

	public void EmitMusicianXpChanged(Instruments instrument, int level, int xpInLevel, int xpToNextLevel)
	{
		EmitSignal(SignalName.MusicianXpChanged, Variant.From(instrument), level, xpInLevel, xpToNextLevel);
	}

	public void EmitMusicianXpGained(Instruments instrument, int amount)
	{
		EmitSignal(SignalName.MusicianXpGained, Variant.From(instrument), amount);
	}

	public void EmitMusicChanged(int music)
	{
		EmitSignal(SignalName.MusicChanged, music);
	}

	public void EmitConcertStarted()
	{
		EmitSignal(SignalName.ConcertStarted);
	}

	public void EmitMusicTransitionStarted()
	{
		EmitSignal(SignalName.MusicTransitionStarted);
	}

	public void EmitCrowdLevelChanged(int level, int maxLevel)
	{
		EmitSignal(SignalName.CrowdLevelChanged, level, maxLevel);
	}

	public void EmitMenuButtonHovered()
	{
		EmitSignal(SignalName.MenuButtonHovered);
	}

	public void EmitMenuButtonPressed()
	{
		EmitSignal(SignalName.MenuButtonPressed);
	}

	public void EmitShowEnded()
	{
		EmitSignal(SignalName.ShowEnded);
	}
}
