using Godot;

namespace ShowMustGoOn.UI;

public partial class NoteBurst : Node2D
{
	[Export] public AnimationPlayer Animations { get; private set; }
	[Export] public Node2D Ghost { get; private set; }

	public override void _Ready()
	{
		if (Animations == null)
		{
			GD.PushError("NoteBurst: Animations is null");
			return;
		}

		Animations.AnimationFinished += OnAnimationFinished;
	}

	public void CopyLook(Node2D key)
	{
		Ghost.SelfModulate = key.SelfModulate;
		Ghost.GlobalRotation = key.GlobalRotation;
	}

	public void Play(Judgement judgement)
	{
		if (Animations == null)
		{
			return;
		}

		switch (judgement)
		{
			case Judgement.Perfect:
				Animations.Play("perfect");
				break;
			case Judgement.Good:
				Animations.Play("good");
				break;
			case Judgement.Miss:
				Animations.Play("miss");
				break;
		}
	}

	private void OnAnimationFinished(StringName animation)
	{
		QueueFree();
	}
}
