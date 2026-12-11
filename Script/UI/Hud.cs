using Godot;
using ShowMustGoOn.Economy;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class Hud : CanvasLayer
{
	[Export] public Money Money { get; set; }
	[Export] public Fame Fame { get; set; }
	[Export] public StatCounter CashCounter { get; set; }
	[Export] public StatCounter PublicCounter { get; set; }
	[Export] public Shop Shop { get; set; }
	[Export] public UpgradeInventory Inventory { get; set; }
	[Export] public ShopPanel ShopPanel { get; set; }

	public override void _Ready()
	{
		if (Shop != null && Inventory != null && ShopPanel != null)
		{
			ShopPanel.Build(Shop, Inventory);
		}
	}

	public override void _Process(double delta)
	{
		if (Money == null || Fame == null || CashCounter == null || PublicCounter == null)
		{
			return;
		}
		
		CashCounter.SetValue(NumberFormat.Format(Money.Balance.Value) + " €");
		CashCounter.SetRate("+" + NumberFormat.Format(Money.GetIncomePerSecond()) + "/s");

		PublicCounter.SetValue(NumberFormat.Format(Fame.Spectators.Value));
		PublicCounter.SetRate("");
	}
}
