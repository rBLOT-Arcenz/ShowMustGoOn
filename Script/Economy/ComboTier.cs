using Godot;

namespace ShowMustGoOn.Economy;

[GlobalClass]
public partial class ComboTier : Resource
{
	[Export] public int Threshold { get; set; }
	[Export] public float Multiplier { get; set; } = 1f;
	[Export] public string Label { get; set; } = "";
}
