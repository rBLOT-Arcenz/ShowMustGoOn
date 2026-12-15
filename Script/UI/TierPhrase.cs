using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

public partial class TierPhrase : Label
{
	[Export] public AnimationPlayer Animations { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboTierReached += OnComboTierReached;
			GameEvents.Instance.NoteJudged += OnNoteJudged;
		}
		else
		{
			GD.PushError("TierPhrase: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboTierReached -= OnComboTierReached;
			GameEvents.Instance.NoteJudged -= OnNoteJudged;
		}
	}

	private void OnComboTierReached(ComboTier tier)
	{
		Text = tier.Label;
		LabelSettings.SetStackedShadowColor(0, tier.Color);
		Animations.Stop();
		Animations.Play("show");
	}

	private void OnNoteJudged(Judgement judgement, Instruments musician)
	{
		if (judgement == Judgement.Miss)
		{
			Animations.Play("RESET");
		}
	}
}
