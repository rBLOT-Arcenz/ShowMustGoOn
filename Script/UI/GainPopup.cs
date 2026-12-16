using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class GainPopup : PathFollow2D
{
	[Signal]
	public delegate void ArrivedEventHandler();

	[Export] public Label AmountLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }

	public override void _Ready()
	{
		Animations.AnimationFinished += OnAnimationFinished;
	}

	public void Fly(float amount)
	{
		AmountLabel.Text = "+" + NumberFormat.FormatGain(amount);
		Animations.Play("fly");
	}

	private void OnAnimationFinished(StringName animation)
	{
		EmitSignal(SignalName.Arrived);
		QueueFree();
	}
}
