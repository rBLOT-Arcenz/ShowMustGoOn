using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

public partial class MusicianOutline : Node
{
	[Export] public MusicianButton Musician { get; private set; }
	[Export] public BandLook Look { get; private set; }
	[Export] public float Width { get; private set; } = 20f;
	[Export] public float Duration { get; private set; } = 0.25f;

	private Tween _tween;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		}
		else
		{
			GD.PushError("MusicianOutline: GameEvents.Instance is null, InstrumentChanged not connected");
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
		MusicianLook look = Look.Get(Musician.Instrument);
		if (look != null && Musician.Material is ShaderMaterial material)
		{
			material.SetShaderParameter("outline_color", look.Color);
		}
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		GrowTo(instrument == Musician.Instrument ? Width : 0f);
	}

	private void GrowTo(float width)
	{
		_tween?.Kill();
		_tween = CreateTween().SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		_tween.TweenProperty(Musician.Material, "shader_parameter/outline_width", width, Duration);
	}
}
