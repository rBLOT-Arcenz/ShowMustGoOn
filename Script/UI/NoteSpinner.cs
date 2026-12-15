using Godot;

namespace ShowMustGoOn.UI;

public partial class NoteSpinner : Node2D
{
	[Export] public NoteMovement Note { get; private set; }
	[Export] public float DegreesPerSecond { get; private set; } = 15f;

	public override void _Process(double delta)
	{
		if (Note == null)
		{
			return;
		}

		GlobalRotationDegrees = -Note.perfectTiming * DegreesPerSecond;
	}
}
