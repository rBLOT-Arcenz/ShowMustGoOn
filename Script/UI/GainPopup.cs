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

	public void Fly(float amount, bool isBonus)
	{
		AmountLabel.Text = "+" + NumberFormat.FormatGain(amount);

		if (isBonus)
		{
			Animations.Play("bonus");
		}
		else
		{
			Animations.Play("base");
		}
	}

	private void OnAnimationFinished(StringName animation)
	{
		EmitSignal(SignalName.Arrived);
		QueueFree();
	}
}
