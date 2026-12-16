using Godot;

namespace ShowMustGoOn.Economy;

[GlobalClass]
public partial class EconomyTuning : Resource
{
	[ExportGroup("Combo")]
	[Export] public Godot.Collections.Array<ComboTier> ComboTiers { get; private set; } = new();
	[Export] public int TiersLostOnMiss { get; private set; } = 1;

	[ExportGroup("Public")]
	[Export] public float MaxSpectators { get; private set; } = 5000f;
	[Export(PropertyHint.Range, "0,1,0.01")] public float RetentionPerSecond { get; private set; } = 0.75f;
	[Export] public float SpectatorsLostOnMiss { get; private set; } = 0f;
	[Export] public float FullRoomSpectators { get; private set; } = 1000f;
	[Export] public float SpectatorsToEndShow { get; private set; } = 1000f;

	[ExportGroup("Money")]
	[Export] public float StartingMoney { get; private set; } = 0f;
	[Export] public float MaxMoney { get; private set; } = 1_000_000f;
	[Export] public float IncomePerSpectatorPerSecond { get; private set; } = 1f;
}
