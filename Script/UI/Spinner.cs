using Godot;

namespace ShowMustGoOn.UI;

public partial class Spinner : Node2D
{
	[Export] public float DegreesPerSecond { get; private set; } = 70f;

	public override void _Process(double delta)
	{
		double seconds = Time.GetTicksMsec() / 1000.0;
		RotationDegrees = (float)(seconds * DegreesPerSecond % 360.0);
	}
}
