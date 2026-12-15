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
		}
		else
		{
			GD.PushError("MusicianHint: GameEvents.Instance is null, InstrumentUnlocked not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentUnlocked -= OnInstrumentUnlocked;
		}
	}

	public override void _Ready()
	{
		Musician.MouseEntered += Prompt.Leave;
	}

	private void OnInstrumentUnlocked(Instruments instrument)
	{
		if (instrument == Musician.Instrument)
		{
			Prompt.Appear();
		}
	}
}
