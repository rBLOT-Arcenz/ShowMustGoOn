using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class BarTrail : TextureProgressBar
{
	[Export] public Range Source { get; private set; }
	[Export] public float CatchUpTime { get; private set; } = 1f;

	public override void _Process(double delta)
	{
		MaxValue = Source.MaxValue;
		Value = Mathf.Lerp(Value, Source.Value, 1.0 - Mathf.Exp(-delta / CatchUpTime));
	}
}
