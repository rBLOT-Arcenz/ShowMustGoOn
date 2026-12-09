using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Debug;

public partial class DebugJudgementLogger : Node
{
	public override void _EnterTree()
	{
		GameEvents.Instance.NoteJudged += OnNoteJudged;
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
			GameEvents.Instance.NoteJudged -= OnNoteJudged;
	}

	private void OnNoteJudged(Judgement judgement)
	{
		GD.Print(judgement.ToString());
	}
}
