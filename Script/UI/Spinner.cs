using Godot;

namespace ShowMustGoOn.UI;

public partial class Spinner : Node2D
{
	[Export] public float DegreesPerSecond { get; private set; } = 15f;

	public override void _Process(double delta)
	{
		RotationDegrees += DegreesPerSecond * (float)delta;
	}
}
