using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

public partial class NotePainter : Node
{
	[Export] public BandLook Look { get; private set; }
	[Export] public Node2D NotesParent { get; private set; }
	[Export] public Instruments StartingInstrument { get; private set; } = Instruments.Guitar;

	private MusicianLook _musician;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		}
		else
		{
			GD.PushError("NotePainter: GameEvents.Instance is null, InstrumentChanged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
		}
	}

	public override void _Ready()
	{
		if (Look == null || NotesParent == null)
		{
			GD.PushError("NotePainter: Look or NotesParent is null");
			return;
		}

		_musician = Look.Get(StartingInstrument);
		NotesParent.ChildEnteredTree += OnNoteSpawned;
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		if (Look != null)
		{
			_musician = Look.Get(instrument);
		}
	}

	private void OnNoteSpawned(Node note)
	{
		if (_musician == null)
		{
			return;
		}

		NoteSkin skin = note.GetNodeOrNull<NoteSkin>("Skin");
		skin?.Apply(_musician);
	}
}
