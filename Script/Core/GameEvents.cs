using Godot;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Core;

public partial class GameEvents : Node
{
	public static GameEvents Instance { get; private set; }

	[Signal]
	public delegate void NoteJudgedEventHandler(Judgement judgement);
	
	[Signal] 
	public delegate void NoteScoredEventHandler(Judgement judgement, float comboMultiplier);

	[Signal]
	public delegate void UpgradePurchasedEventHandler(Upgrade upgrade, int level);

	[Signal]
	public delegate void SpectatorsChangedEventHandler(float spectators);

	[Signal]
	public delegate void InstrumentSelectedEventHandler(Instruments instrument);

	public override void _EnterTree()
	{
		Instance = this;
	}

	public override void _ExitTree()
	{
		if (Instance == this)
			Instance = null;
	}

	public void EmitNoteJudged(Judgement judgement)
	{
		EmitSignal(SignalName.NoteJudged, Variant.From(judgement));
	}

	public void EmitNoteScored(Judgement judgement, float comboMultiplier)
	{
		EmitSignal(SignalName.NoteScored, Variant.From(judgement), comboMultiplier);
	}

	public void EmitUpgradePurchased(Upgrade upgrade, int level)
	{
		EmitSignal(SignalName.UpgradePurchased, upgrade, level);
	}

	public void EmitSpectatorsChanged(float spectators)
	{
		EmitSignal(SignalName.SpectatorsChanged, spectators);
	}

	public void EmitInstrumentSelected(Instruments instrument)
	{
		EmitSignal(SignalName.InstrumentSelected, Variant.From(instrument));
	}
}
