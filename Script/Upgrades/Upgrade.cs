using Godot;

namespace ShowMustGoOn.Upgrades;

[GlobalClass]
public partial class Upgrade : Resource
{
	[Export] public string DisplayName { get; set; } = "";
	[Export] public Texture2D Icon { get; set; }
	[Export(PropertyHint.MultilineText)] public string Description { get; set; } = "";
	[Export] public UpgradeStat Target { get; set; }
	[Export] public float BaseMultiplier { get; set; } = 1f;
	[Export] public Godot.Collections.Array<UpgradeLevel> Levels { get; set; } = new();
}
