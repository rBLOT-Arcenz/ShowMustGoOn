using Godot;

namespace ShowMustGoOn.Band;

[GlobalClass]
public partial class BandTuning : Resource
{
	[ExportGroup("Xp")]
	[Export] public int XpPerGood { get; private set; } = 1;
	[Export] public int XpPerPerfect { get; private set; } = 3;
	[Export] public int[] XpPerLevel { get; private set; } = { 20, 20, 20, 20, 20, 20, 20, 20, 20 };

	[ExportGroup("Musicians")]
	[Export] public Godot.Collections.Dictionary<Instruments, int> StartingLevelPerMusician { get; private set; } = new();
}
