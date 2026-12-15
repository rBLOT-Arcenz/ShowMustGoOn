using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class StageLights : Node2D
{
	[Export] public AnimationPlayer Animations { get; private set; }
	[Export] public MusicianSpotlight MainLight { get; private set; }
	[Export] public float AimDuration { get; private set; } = 1f;

	private Instruments _firstMusician;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentUnlocked += OnInstrumentUnlocked;
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
			GameEvents.Instance.ConcertStarted += OnConcertStarted;
		}
		else
		{
			GD.PushError("StageLights: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentUnlocked -= OnInstrumentUnlocked;
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
			GameEvents.Instance.ConcertStarted -= OnConcertStarted;
		}
	}

	public override void _Ready()
	{
		Animations.Play("off");
		Animations.Advance(0);
	}

	public void StartMainLight(Instruments musician)
	{
		_firstMusician = musician;
		Animations.Play("main_on");
	}

	public void AimMainLight()
	{
		MainLight.PointAt(_firstMusician, AimDuration);
	}

	public void StartOtherLights()
	{
		Animations.Queue("others_on");
		Animations.Queue("idle");
	}

	private void OnInstrumentUnlocked(Instruments instrument)
	{
		GameEvents.Instance.InstrumentUnlocked -= OnInstrumentUnlocked;
		StartMainLight(instrument);
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		MainLight.PointAt(instrument, MainLight.MoveDuration);
	}

	private void OnConcertStarted()
	{
		StartOtherLights();
	}
}
