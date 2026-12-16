using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ComboMultiplier : Label
{
	[Export] public AnimationPlayer Animations { get; private set; }

	private ComboTier _tier;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged += OnComboChanged;
			GameEvents.Instance.ComboTierReached += OnComboTierReached;
		}
		else
		{
			GD.PushError("ComboMultiplier: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged -= OnComboChanged;
			GameEvents.Instance.ComboTierReached -= OnComboTierReached;
		}
	}

	public override void _Ready()
	{
		Visible = false;
	}

	private void OnComboChanged(int streak, ComboTier tier, ComboTier nextTier)
	{
		if (tier == null || tier == _tier)
		{
			return;
		}

		_tier = tier;
		Visible = tier.Multiplier > 1f;
		Text = NumberFormat.FormatMultiplier(tier.Multiplier);
	}

	private void OnComboTierReached(ComboTier tier)
	{
		Animations.Stop();
		Animations.Play("pop");
	}
}
