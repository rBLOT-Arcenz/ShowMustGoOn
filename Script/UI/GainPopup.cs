using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class GainPopup : FlyingPopup
{
	[Export] public Label AmountLabel { get; private set; }

	public void ShowAmount(float amount)
	{
		AmountLabel.Text = "+" + NumberFormat.FormatGain(amount);
	}
}
