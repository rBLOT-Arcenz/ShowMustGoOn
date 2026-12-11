using Godot;
using ShowMustGoOn.Economy;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Debug;

public partial class DebugEconomyLabel : Label
{
	[Export] public Fame Fame { get; set; }
	[Export] public Money Money { get; set; }
	[Export] public Combo Combo { get; set; }
	[Export] public UpgradeInventory Inventory { get; set; }

	public override void _Process(double delta)
	{
		if (Fame == null || Money == null)
			return;

		Text = $"Spectators: {Fame.Spectators.Value:F0}\nMoney: {Money.Balance.Value:F2}";

		if (Combo?.Streak != null)
			Text += $"\nCombo: {Combo.Streak.Value:F0} {Combo.Label} x{Combo.Multiplier}";

		if (Inventory != null)
			Text += $"\nSpectators x{Inventory.GetStat(UpgradeStat.SpectatorGain)}  Money x{Inventory.GetStat(UpgradeStat.MoneyGain)}  Perfect x{Inventory.GetStat(UpgradeStat.PerfectGain)}";
	}
}
