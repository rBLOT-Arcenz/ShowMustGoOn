using Godot;

namespace ShowMustGoOn.Upgrades;

[GlobalClass]
public partial class Upgrade : Resource
{
	[Export] public string DisplayName { get; private set; } = "";
	[Export] public Texture2D Icon { get; private set; }
	[Export(PropertyHint.MultilineText)] public string Description { get; private set; } = "";
	[Export] public string EffectText { get; private set; } = "";
	[Export] public Texture2D EffectIcon { get; private set; }
	[Export] public Texture2D EffectSecondIcon { get; private set; }
	[Export] public Texture2D EffectTriggerIcon { get; private set; }
	[Export] public UpgradeCategory Category { get; private set; }
	[Export] public UpgradeStat Target { get; private set; }
	[Export] public float BaseMultiplier { get; private set; } = 1f;
	[Export] public bool HasPurchaseHint { get; private set; }
	[Export] public Godot.Collections.Array<UpgradeLevel> Levels { get; private set; } = new();
}
