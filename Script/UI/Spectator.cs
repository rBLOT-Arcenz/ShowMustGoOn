using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class Spectator : Sprite2D
{
	[Export] public AnimationPlayer Animations { get; private set; }
	[Export] public float MinSpeed { get; private set; } = 0.85f;
	[Export] public float MaxSpeed { get; private set; } = 1.15f;

	public override void _Ready()
	{
		SetVisible(false);
		Animations.SpeedScale = (float)GD.RandRange(MinSpeed, MaxSpeed);
	}

	public void Arrive()
	{
		SetVisible(true);
		Animations.Play("arrive");
		Animations.Queue("idle");
	}

	public void Leave()
	{
		Animations.Play("leave");
	}
}
