using Godot;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Debug;

public partial class DebugShopInput : Node
{
	[Export] public Shop Shop { get; set; }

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
		if (Shop == null || index >= Shop.Upgrades.Count)
		{
			return;
		}

		Upgrade upgrade = Shop.Upgrades[index];
		if (Shop.IsMaxed(upgrade))
		{
			GD.Print($"{upgrade.DisplayName}: MAX");
			return;
		}

		float cost = Shop.GetNextLevel(upgrade).Cost;
		if (Shop.TryBuy(upgrade))
		{
			GD.Print($"{upgrade.DisplayName}: level {Shop.GetLevel(upgrade)} x{Shop.GetMultiplier(upgrade)} (-{cost})");
		}
		else
		{
			GD.Print($"{upgrade.DisplayName}: not enough money ({cost} needed)");
		}
	}
}
