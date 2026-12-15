using Godot;

namespace ShowMustGoOn.Band;

[GlobalClass]
public partial class BandTuning : Resource
{
	[ExportGroup("Xp")]
	[Export] public float BaseExp { get; private set; } = 30f;
	[Export] public float IncExp { get; private set; } = 0.5f;
	[Export] public int MaxLevel { get; private set; } = 6;

	[ExportGroup("Musicians")]
	[Export] public Godot.Collections.Dictionary<Instruments, int> StartingLevelPerMusician { get; private set; } = new();

	public int[] GetXpPerLevel()
	{
		int[] xpPerLevel = new int[MaxLevel - 1];

		for (int i = 0; i < xpPerLevel.Length; i++)
		{
			int level = i + 1;
			xpPerLevel[i] = Mathf.RoundToInt(Mathf.Pow(BaseExp, 1+IncExp * (level-1)));
		}

		return xpPerLevel;
	}
}
