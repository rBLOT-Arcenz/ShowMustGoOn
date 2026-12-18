using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;
using System.Drawing;

namespace ShowMustGoOn.UI;

public partial class XpBarHighlight : Node
{
	[Export] public MusicianButton Musician { get; private set; }
	[Export] public XpBar Bar { get; private set; }
	[Export] public BandLook Look { get; private set; }
	[Export] public float NormalScale { get; private set; } = 0.85f;
	[Export] public float SelectedScale { get; private set; } = 1f;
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
			GD.PushError("XpBarHighlight: GameEvents.Instance is null, InstrumentChanged not connected");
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
		Bar.Scale = Vector2.One * NormalScale;

		MusicianLook look = Look.Get(Musician.Instrument);
		if (look != null)
        {
            GD.Print("color = " + look.Color);
            Bar.SetColor(look.Color);
		}
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		bool isSelected = instrument == Musician.Instrument;
		Bar.SetOutlined(isSelected);
		ScaleTo(isSelected ? SelectedScale : NormalScale);
	}

	private void ScaleTo(float scale)
	{
		_tween?.Kill();
		_tween = CreateTween().SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		_tween.TweenProperty(Bar, "scale", Vector2.One * scale, Duration);
	}
}
