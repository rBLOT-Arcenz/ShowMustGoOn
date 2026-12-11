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

		Text = $"Spectators: {Fame.Spectators.Value:F0}\nMoney: {Money.Balance.Value:F0} (+{Money.GetIncomePerSecond():F0}/s)";

		if (Combo?.Streak != null)
			Text += $"\nCombo: {Combo.Streak.Value:F0} {Combo.Label} x{Combo.Multiplier}";

		if (Inventory != null)
			Text += $"\nSpectators x{Inventory.GetStat(UpgradeStat.SpectatorGain)}  Perfect x{Inventory.GetStat(UpgradeStat.PerfectGain)}";
	}
}
