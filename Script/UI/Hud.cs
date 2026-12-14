using Godot;
using ShowMustGoOn.Economy;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class Hud : CanvasLayer
{
	[Export] public Money Money { get; private set; }
	[Export] public Fame Fame { get; private set; }
	[Export] public StatCounter CashCounter { get; private set; }
	[Export] public StatCounter PublicCounter { get; private set; }
	[Export] public Shop Shop { get; private set; }
	[Export] public UpgradeInventory Inventory { get; private set; }
	[Export] public ShopPanel ShopPanel { get; private set; }

	public override void _Ready()
	{
		if (Shop != null && Inventory != null && ShopPanel != null)
		{
			ShopPanel.Build(Shop, Inventory);
		}

		if (PublicCounter != null)
		{
			PublicCounter.SetRate("");
		}
	}

	public override void _Process(double delta)
	{
		if (Money == null || Fame == null || CashCounter == null || PublicCounter == null)
		{
			return;
		}

		CashCounter.SetValue(NumberFormat.FormatCompact(Money.Balance.Value) + " €");
		CashCounter.SetRate("+" + NumberFormat.FormatCompact(Money.GetIncomePerSecond()) + "/s");

		PublicCounter.SetValue(NumberFormat.FormatCompact(Fame.Spectators.Value));
	}
}
