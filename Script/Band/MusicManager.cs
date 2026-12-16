using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Band;

[GlobalClass]
public partial class MusicManager : Node
{
	[Export] public Upgrade MusicUpgrade { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased += OnUpgradePurchased;
		}
		else
		{
			GD.PushError("MusicManager: GameEvents.Instance is null, UpgradePurchased not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased -= OnUpgradePurchased;
		}
	}

	public override void _Ready()
	{
		if (MusicUpgrade == null)
		{
			GD.PushError("MusicManager: MusicUpgrade is null, buying a music will not change it");
		}
	}

	private void OnUpgradePurchased(Upgrade upgrade, int level)
	{
		if (upgrade == MusicUpgrade)
		{
			GameEvents.Instance?.EmitMusicChanged(level);
		}
	}
}
