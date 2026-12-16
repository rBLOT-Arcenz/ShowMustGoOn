using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class EndTransition : CanvasLayer
{
	[Export] public AnimationPlayer Animations { get; private set; }
	[Export] public PackedScene EndScene { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ShowEnded += OnShowEnded;
		}
		else
		{
			GD.PushError("EndTransition: GameEvents.Instance is null, ShowEnded not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ShowEnded -= OnShowEnded;
		}
	}

	public override void _Ready()
	{
		if (EndScene == null)
		{
			GD.PushError("EndTransition: EndScene is null, the game will stay on a black screen");
		}

		Animations.AnimationFinished += OnAnimationFinished;
	}

	private void OnShowEnded()
	{
		Animations.Play("fade_out");
	}

	private void OnAnimationFinished(StringName animation)
	{
		if (animation == "fade_out" && EndScene != null)
		{
			GetTree().ChangeSceneToPacked(EndScene);
		}
	}
}
