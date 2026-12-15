using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

public partial class MusicianSpotlight : Node2D
{
	[Export] public Node2D BeamPivot { get; private set; }
	[Export] public Godot.Collections.Array<MusicianButton> Musicians { get; private set; } = new();
	[Export] public Vector2 BeamEnd { get; private set; } = new(-247f, 569f);
	[Export] public float BeamWidth { get; private set; } = 0.5f;
	[Export] public float BeamOvershoot { get; private set; } = 1.3f;
	[Export] public float MoveDuration { get; private set; } = 0.35f;

	private Tween _tween;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		}
		else
		{
			GD.PushError("MusicianSpotlight: GameEvents.Instance is null, InstrumentChanged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
		}
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		foreach (MusicianButton musician in Musicians)
		{
			if (musician.Instrument == instrument)
			{
				AimAt(GetCenter(musician));
				return;
			}
		}
	}

	private Vector2 GetCenter(MusicianButton musician)
	{
		return musician.GlobalPosition + musician.Size * 0.5f;
	}

	private void AimAt(Vector2 target)
	{
		Vector2 direction = target - GlobalPosition;
		float rotation = Mathf.Wrap(direction.Angle() - BeamEnd.Angle(), -Mathf.Pi, Mathf.Pi);
		float length = direction.Length() / BeamEnd.Length() * BeamOvershoot;

		_tween?.Kill();
		_tween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		_tween.TweenProperty(this, "rotation", rotation, MoveDuration);

		if (BeamPivot != null)
		{
			_tween.TweenProperty(BeamPivot, "scale", new Vector2(BeamWidth, length), MoveDuration);
		}
	}
}
