using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class RingPress : Node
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
			GD.PushError("RingPress: GameEvents.Instance is null, NoteJudged not connected");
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
			GD.PushError("RingPress: Animations is null");
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (Animations == null)
		{
			return;
		}

		if (@event.IsActionPressed("rythmPress_1") || @event.IsActionPressed("rythmPress_2"))
		{
			Animations.Play("RESET");
			Animations.Advance(0);
			Animations.Play("press");
		}
	}

	private void OnNoteJudged(Judgement judgement, Instruments musician)
	{
		if (Animations == null)
		{
			return;
		}

		Animations.Play("RESET");
		Animations.Advance(0);
	}
}
