using Godot;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ComboNotches : Node2D
{
	[Export] public EconomyTuning Tuning { get; private set; }
	[Export] public float InnerRadius { get; private set; } = 68f;
	[Export] public float OuterRadius { get; private set; } = 94f;
	[Export] public float Width { get; private set; } = 6f;
	[Export] public Color Color { get; private set; } = Colors.Black;

	public override void _Ready()
	{
		if (Tuning == null || Tuning.ComboTiers.Count == 0)
		{
			GD.PushError("ComboNotches: Tuning is null or has no combo tier");
		}
	}

	public override void _Draw()
	{
		if (Tuning == null || Tuning.ComboTiers.Count == 0)
		{
			return;
		}

		float maxThreshold = Tuning.ComboTiers[Tuning.ComboTiers.Count - 1].Threshold;
		foreach (ComboTier tier in Tuning.ComboTiers)
		{
			Vector2 direction = Vector2.Up.Rotated(Mathf.Tau * tier.Threshold / maxThreshold);
			DrawLine(direction * InnerRadius, direction * OuterRadius, Color, Width, true);
		}
	}
}
