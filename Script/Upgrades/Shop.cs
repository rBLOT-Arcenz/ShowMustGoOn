using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.Upgrades;

public partial class Shop : Node
{
	[Export] public Money Money { get; private set; }
	[Export] public UpgradeInventory Inventory { get; private set; }
	[Export] public Upgrade OpeningUpgrade { get; private set; }
	[Export] public Godot.Collections.Array<Upgrade> Upgrades { get; private set; } = new();

	public override void _Ready()
	{
		if (Inventory == null)
		{
			GD.PushError("Inventory is null");
			return;
		}

		if (OpeningUpgrade != null)
		{
			Inventory.Register(OpeningUpgrade);
		}

		foreach (Upgrade upgrade in Upgrades)
		{
			if (upgrade != null)
			{
				Inventory.Register(upgrade);
			}
		}
	}

	public bool CanBuy(Upgrade upgrade)
	{
		if (Money == null || Inventory == null || Inventory.IsMaxed(upgrade))
		{
			return false;
		}

		return Money.Balance.Value >= Inventory.GetNextLevel(upgrade).Cost;
	}

	public bool TryBuy(Upgrade upgrade)
	{
		if (!CanBuy(upgrade))
		{
			return false;
		}

		if (!Money.TrySpend(Inventory.GetNextLevel(upgrade).Cost))
		{
			return false;
		}

		Inventory.AddLevel(upgrade);
		GameEvents.Instance?.EmitUpgradePurchased(upgrade, Inventory.GetLevel(upgrade));
		return true;
	}
}
