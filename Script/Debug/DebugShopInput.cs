using Godot;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Debug;

public partial class DebugShopInput : Node
{
	[Export] public Shop Shop { get; private set; }
	[Export] public UpgradeInventory Inventory { get; private set; }

	public override void _Ready()
	{
		if (!OS.IsDebugBuild())
		{
			QueueFree();
		}
	}

	public override void _UnhandledInput(InputEvent evt)
	{
		if (evt.IsActionPressed("debug_buy_1"))
		{
			Buy(0);
		}
		else if (evt.IsActionPressed("debug_buy_2"))
		{
			Buy(1);
		}
		else if (evt.IsActionPressed("debug_buy_3"))
		{
			Buy(2);
		}
	}

	private void Buy(int index)
	{
		if (Shop == null || Inventory == null || index >= Shop.Upgrades.Count)
		{
			return;
		}

		Upgrade upgrade = Shop.Upgrades[index];
		if (Inventory.IsMaxed(upgrade))
		{
			GD.Print($"{upgrade.DisplayName}: MAX");
			return;
		}

		float cost = Inventory.GetNextLevel(upgrade).Cost;
		if (Shop.TryBuy(upgrade))
		{
			GD.Print($"{upgrade.DisplayName}: level {Inventory.GetLevel(upgrade)} x{Inventory.GetMultiplier(upgrade)} (-{cost})");
		}
		else
		{
			GD.Print($"{upgrade.DisplayName}: not enough money ({cost} needed)");
		}
	}
}
