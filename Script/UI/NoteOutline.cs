using Godot;

namespace ShowMustGoOn.UI;

public partial class NoteOutline : Sprite2D
{
	[Export] public NoteMovement Note { get; private set; }
	[Export] public float StartScale { get; private set; } = 1.7f;
	[Export] public float ClosingPower { get; private set; } = 3f;

	private float _travelTime;

	public override void _Process(double delta)
	{
		if (Note == null)
		{
			return;
		}

		if (_travelTime <= 0f)
		{
			_travelTime = Note.perfectTiming;
			return;
		}

		float remaining = Mathf.Clamp(Note.perfectTiming / _travelTime, 0f, 1f);
		float openness = 1f - Mathf.Pow(1f - remaining, ClosingPower);
		Scale = Vector2.One * Mathf.Lerp(1f, StartScale, openness);
	}
}
