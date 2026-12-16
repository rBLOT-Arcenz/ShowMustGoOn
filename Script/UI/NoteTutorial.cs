using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class NoteTutorial : Node
{
	[Export] public InputPrompt Prompt { get; private set; }
	[Export] public int HitsToLearn { get; private set; } = 3;

	private int _hits;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged += OnNoteJudged;
		}
		else
		{
			GD.PushError("NoteTutorial: GameEvents.Instance is null, NoteJudged not connected");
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
		Prompt.Appear();
	}

	private void OnNoteJudged(Judgement judgement, Instruments musician)
	{
		if (judgement == Judgement.Miss)
		{
			return;
		}

		_hits++;
		if (_hits >= HitsToLearn)
		{
			Prompt.Leave();
			GameEvents.Instance.NoteJudged -= OnNoteJudged;
		}
	}
}
