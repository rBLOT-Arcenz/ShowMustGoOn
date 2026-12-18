using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class FlyingPopup : PathFollow2D
{
	[Signal]
	public delegate void ArrivedEventHandler();

	[Export] public AnimationPlayer Animations { get; private set; }

	public override void _Ready()
	{
		Animations.AnimationFinished += OnAnimationFinished;
	}

	public void Fly()
	{
		Animations.Play("fly");
	}

	private void OnAnimationFinished(StringName animation)
	{
		EmitSignal(SignalName.Arrived);
		QueueFree();
	}
}
