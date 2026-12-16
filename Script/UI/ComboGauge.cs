using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ComboGauge : TextureProgressBar
{
	[Export] public EconomyTuning Tuning { get; private set; }
	[Export] public float FillDuration { get; private set; } = 0.15f;

	private Tween _tween;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged += OnComboChanged;
		}
		else
		{
			GD.PushError("ComboGauge: GameEvents.Instance is null, ComboChanged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged -= OnComboChanged;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null || Tuning.ComboTiers.Count == 0)
		{
			GD.PushError("ComboGauge: Tuning is null or has no combo tier");
			return;
		}

		MaxValue = Tuning.ComboTiers[Tuning.ComboTiers.Count - 1].Threshold;
		Value = 0;
	}

	private void OnComboChanged(int streak, ComboTier tier, ComboTier nextTier)
	{
		_tween?.Kill();
		_tween = CreateTween().SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
		_tween.TweenProperty(this, "value", Mathf.Min(streak, MaxValue), FillDuration);
	}
}
