using Godot;

namespace ShowMustGoOn.UI;

public partial class HoverScale : Node
{
	[Export] public Control Target { get; private set; }
	[Export] public float HoveredScale { get; private set; } = 1.07f;
	[Export] public float Duration { get; private set; } = 0.15f;

	private Tween _tween;

	public override void _Ready()
	{
		if (Target == null)
		{
			GD.PushError("HoverScale: Target is null");
			return;
		}

		Target.MouseEntered += OnMouseEntered;
		Target.MouseExited += OnMouseExited;
	}

	private void OnMouseEntered()
	{
		ScaleTo(HoveredScale);
	}

	private void OnMouseExited()
	{
		ScaleTo(1f);
	}

	private void ScaleTo(float scale)
	{
		_tween?.Kill();
		_tween = CreateTween().SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		_tween.TweenProperty(Target, "scale", Vector2.One * scale, Duration);
	}
}
