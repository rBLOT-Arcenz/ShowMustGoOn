using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

public partial class HitFeedback : Node
{
	[Export] public AnimationPlayer Animations { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged += OnNoteJudged;
		}
		else
		{
			GD.PushError("HitFeedback: GameEvents.Instance is null, NoteJudged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged -= OnNoteJudged;
		}
	}

	public override void _Ready()
	{
		if (Animations == null)
		{
			GD.PushError("HitFeedback: Animations is null");
		}
	}

	private void OnNoteJudged(Judgement judgement, Instruments musician)
	{
		switch (judgement)
		{
			case Judgement.Perfect:
				PlayFromStart("perfect");
				break;
			case Judgement.Good:
				PlayFromStart("good");
				break;
			case Judgement.Miss:
				PlayFromStart("miss");
				break;
		}
	}

	private void PlayFromStart(string animation)
	{
		if (Animations == null)
		{
			return;
		}

		Animations.Play("RESET");
		Animations.Advance(0);
		Animations.Play(animation);
	}
}
