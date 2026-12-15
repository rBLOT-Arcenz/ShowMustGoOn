using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class BarShake : Node
{
	[Export] public Node2D Target { get; private set; }

	private Vector2 _restPosition;
	private Vector2 _strength;
	private float _duration;
	private float _timeLeft;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.NoteJudged += OnNoteJudged;
		}
		else
		{
			GD.PushError("BarShake: GameEvents.Instance is null, NoteJudged not connected");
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
		if (Target == null)
		{
			GD.PushError("BarShake: Target is null");
			return;
		}

		_restPosition = Target.Position;
	}

	public override void _Process(double delta)
	{
		if (Target == null || _timeLeft <= 0f)
		{
			return;
		}

		_timeLeft -= (float)delta;
		if (_timeLeft <= 0f)
		{
			Target.Position = _restPosition;
			return;
		}

		float fade = _timeLeft / _duration;
		Vector2 direction = new Vector2((float)GD.RandRange(-1.0, 1.0), (float)GD.RandRange(-1.0, 1.0));
		Target.Position = _restPosition + direction * _strength * fade * fade;
	}

	private void OnNoteJudged(Judgement judgement, Instruments musician)
	{
		switch (judgement)
		{
			case Judgement.Perfect:
				Shake(new Vector2(3f, 7f), 0.18f);
				break;
			case Judgement.Good:
				Shake(new Vector2(1.5f, 3.5f), 0.14f);
				break;
			case Judgement.Miss:
				Shake(new Vector2(14f, 4f), 0.3f);
				break;
		}
	}

	private void Shake(Vector2 strength, float duration)
	{
		_strength = strength;
		_duration = duration;
		_timeLeft = duration;
	}
}
