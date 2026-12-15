using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class NoteBurstSpawner : Node2D
{
	[Export] public PackedScene BurstScene { get; private set; }
	[Export] public Node2D NotesParent { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged += OnNoteJudged;
		}
		else
		{
			GD.PushError("NoteBurstSpawner: GameEvents.Instance is null, NoteJudged not connected");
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
		if (BurstScene == null || NotesParent == null)
		{
			GD.PushError("NoteBurstSpawner: BurstScene or NotesParent is null");
		}
	}

	private void OnNoteJudged(Judgement judgement, Instruments musician)
	{
		if (BurstScene == null || NotesParent == null)
		{
			return;
		}

		NoteMovement note = FindOldestNote();
		if (note == null)
		{
			return;
		}

		NoteBurst burst = BurstScene.Instantiate<NoteBurst>();
		AddChild(burst);
		burst.GlobalPosition = note.GlobalPosition;

		NoteSkin skin = note.GetNodeOrNull<NoteSkin>("Skin");
		if (skin != null)
		{
			burst.CopyLook(skin.Key);
		}

		burst.Play(judgement);
	}

	private NoteMovement FindOldestNote()
	{
		foreach (Node child in NotesParent.GetChildren())
		{
			if (child is NoteMovement note && !note.IsQueuedForDeletion())
			{
				return note;
			}
		}

		return null;
	}
}
