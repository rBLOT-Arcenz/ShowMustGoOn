using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class MultiplierText : Node2D
{
	[Export] public UpgradeStat Stat { get; private set; }
	[Export] public Label AmountLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.MultiplierApplied += OnMultiplierApplied;
		}
		else
		{
			GD.PushError("MultiplierText: GameEvents.Instance is null, MultiplierApplied not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.MultiplierApplied -= OnMultiplierApplied;
		}
	}

	private void OnMultiplierApplied(UpgradeStat stat, float multiplier)
	{
		if (stat != Stat)
		{
			return;
		}

		AmountLabel.Text = NumberFormat.FormatMultiplier(multiplier);
		Animations.Stop();
		Animations.Play("pop");
	}
}
