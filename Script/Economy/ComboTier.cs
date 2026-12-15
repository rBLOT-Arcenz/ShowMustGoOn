using Godot;

namespace ShowMustGoOn.Economy;

[GlobalClass]
public partial class ComboTier : Resource
{
	[Export] public int Threshold { get; private set; }
	[Export] public float Multiplier { get; private set; } = 1f;
	[Export] public string Label { get; private set; } = "";
	[Export] public Color Color { get; private set; } = Colors.White;
}
