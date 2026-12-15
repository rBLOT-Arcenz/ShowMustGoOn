using Godot;
using System;
using ShowMustGoOn.Core;

public partial class InputTuto : Node
{
	[Export] private int MaxSucessInput = 2;
	private int _compteur;
	public override void _Ready()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged += OnNoteJuged;
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged -= OnNoteJuged;
		}
	}

	private void OnNoteJuged(Judgement judgement, Instruments musician)
	{
		if (judgement != Judgement.Miss)
		{
			_compteur++;
			if (_compteur >= MaxSucessInput)
			{
				QueueFree();
			}
		}
	}
}
