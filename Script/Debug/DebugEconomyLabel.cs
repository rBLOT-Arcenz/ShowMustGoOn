using Godot;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.Debug;

public partial class DebugEconomyLabel : Label
{
	[Export] public Fame Fame { get; set; }
	[Export] public Money Money { get; set; }

	public override void _Process(double delta)
	{
		if (Fame == null || Money == null)
			return;

		Text = $"Spectators: {Fame.Spectators.Value:F0}\nMoney: {Money.Balance.Value:F2}";
	}
}
