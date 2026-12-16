using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class MusicianHint : Node
{
	[Export] public MusicianButton Musician { get; private set; }
	[Export] public InputPrompt Prompt { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentUnlocked += OnInstrumentUnlocked;
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		}
		else
		{
			GD.PushError("MusicianHint: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentUnlocked -= OnInstrumentUnlocked;
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
		}
	}

	private void OnInstrumentUnlocked(Instruments instrument)
	{
		if (instrument == Musician.Instrument)
		{
			Prompt.Appear();
		}
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		if (instrument == Musician.Instrument)
		{
			Prompt.Leave();
		}
	}
}
