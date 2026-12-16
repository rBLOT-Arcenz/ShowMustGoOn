using Godot;

namespace ShowMustGoOn.Upgrades;

[GlobalClass]
public partial class UpgradeLevel : Resource
{
	[Export] public float Cost { get; private set; }
	[Export] public float Multiplier { get; private set; } = 1f;

	[ExportGroup("Requirement")]
	[Export] public int RequiredMusicians { get; private set; }
	[Export] public int RequiredLevel { get; private set; }
}
