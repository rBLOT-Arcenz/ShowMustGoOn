using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class Combo : Node
{
	[Export] public int[] Thresholds { get; set; } = { 0, 5, 15, 30 };
	[Export] public float[] Multipliers { get; set; } = { 1f, 2f, 3f, 5f };
	[Export] public string[] Labels { get; set; } = { "", "WOW !", "IT ROCKS !", "LOVE YOU !" };

	public Stat Streak { get; private set; }
	public float Multiplier { get; private set; } = 1f;
	public string Label { get; private set; } = "";

	public override void _Ready()
	{
		Streak = new Stat();
		GameEvents.Instance.NoteJudged += OnNoteJudged;

		if (Thresholds.Length != Multipliers.Length || Thresholds.Length != Labels.Length)
		{
			GD.PushError("Invalid number of thresholds, Multipliers and labels");
		}
	}

	public override void _ExitTree()
	{
		GameEvents.Instance.NoteJudged -= OnNoteJudged;
	}

	private void OnNoteJudged(Judgement judgement)
	{
	}

	private void UpdateTier()
	{
	}
}
