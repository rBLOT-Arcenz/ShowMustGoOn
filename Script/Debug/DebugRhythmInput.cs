using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Debug;

public partial class DebugRhythmInput : Node
{
	[Export] public BandManager BandManager { get; private set; }
	[Export] public float RepeatInterval { get; private set; } = 0.3f;

	private double _cooldown;

	public override void _Ready()
	{
		if (!OS.IsDebugBuild())
		{
			QueueFree();
		}
	}

	public override void _Process(double delta)
	{
		_cooldown -= delta;

		Check("debug_judge_perfect", Judgement.Perfect);
		Check("debug_judge_good", Judgement.Good);
		Check("debug_judge_miss", Judgement.Miss);
	}

	private void Check(string action, Judgement judgement)
	{
		bool isRepeating = Input.IsActionPressed(action) && _cooldown <= 0;
		if (!Input.IsActionJustPressed(action) && !isRepeating)
		{
			return;
		}

		_cooldown = RepeatInterval;
		GameEvents.Instance?.EmitNoteJudged(judgement, BandManager.Current);
	}
}
