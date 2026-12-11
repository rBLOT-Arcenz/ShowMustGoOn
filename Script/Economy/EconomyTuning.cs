using Godot;

namespace ShowMustGoOn.Economy;

[GlobalClass]
public partial class EconomyTuning : Resource
{
	[ExportGroup("Combo")]
	[Export] public Godot.Collections.Array<ComboTier> ComboTiers { get; set; } = new();
	[Export] public int TiersLostOnMiss { get; set; } = 1;

	[ExportGroup("Public")]
	[Export] public float MaxSpectators { get; set; } = 5000f;
	[Export(PropertyHint.Range, "0,1,0.01")] public float RetentionPerSecond { get; set; } = 0.75f;
	[Export] public float SpectatorsLostOnMiss { get; set; } = 0f;

	[ExportGroup("Money")]
	[Export] public float MaxMoney { get; set; } = 1_000_000f;
	[Export] public float IncomePerSpectatorPerSecond { get; set; } = 1f;
}
