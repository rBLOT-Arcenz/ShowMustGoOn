using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class PublicGoalBar : Control
{
	[Export] public EconomyTuning Tuning { get; private set; }
	[Export] public TextureProgressBar Bar { get; private set; }
	[Export] public Label ValueLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }
	[Export] public string GoalReachedText { get; private set; } = "OBJECTIF REMPLI";

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsChanged += OnSpectatorsChanged;
		}
		else
		{
			GD.PushError("PublicGoalBar: GameEvents.Instance is null, SpectatorsChanged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsChanged -= OnSpectatorsChanged;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("PublicGoalBar: Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}

		Bar.MaxValue = Tuning.SpectatorsToEndShow;
		ShowSpectators(0f);
	}

	public void Bump()
	{
		Animations.Stop();
		Animations.Play("bump");
	}

	private void OnSpectatorsChanged(float spectators)
	{
		ShowSpectators(spectators);
	}

	private void ShowSpectators(float spectators)
	{
		Bar.Value = spectators;

		if (spectators >= Tuning.SpectatorsToEndShow)
		{
			ValueLabel.Text = GoalReachedText;
			return;
		}

		ValueLabel.Text = NumberFormat.FormatCompact(spectators) + " / " + NumberFormat.FormatCompact(Tuning.SpectatorsToEndShow);
	}
}
