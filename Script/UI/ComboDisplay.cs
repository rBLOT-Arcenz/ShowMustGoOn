using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

public partial class ComboDisplay : Control
{
	[Export] public Label StreakLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }

	private int _streak;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged += OnComboChanged;
		}
		else
		{
			GD.PushError("ComboDisplay: GameEvents.Instance is null, ComboChanged not connected");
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
		Visible = false;
	}

	private void OnComboChanged(int streak, ComboTier tier, ComboTier nextTier)
	{
		if (tier == null)
		{
			return;
		}

		Visible = streak > 0;
		StreakLabel.Text = streak.ToString();

		if (streak > _streak)
		{
			Animations.Stop();
			Animations.Play("pop");
		}

		_streak = streak;
	}
}
