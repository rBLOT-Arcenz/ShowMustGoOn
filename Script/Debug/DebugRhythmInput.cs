using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Debug;

public partial class DebugRhythmInput : Node
{
	public override void _Ready()
	{
		if (!OS.IsDebugBuild())
		{
			QueueFree();
		}
	}
	public override void _UnhandledInput(InputEvent evt)
	{
		if (evt.IsActionPressed("debug_judge_perfect"))
		{
			GameEvents.Instance.EmitNoteJudged(Judgement.Perfect);
		}
		else if (evt.IsActionPressed("debug_judge_good"))
		{
			GameEvents.Instance.EmitNoteJudged(Judgement.Good);
		}
		else if (evt.IsActionPressed("debug_judge_miss"))
		{
			GameEvents.Instance.EmitNoteJudged(Judgement.Miss);
		}
	}
}
