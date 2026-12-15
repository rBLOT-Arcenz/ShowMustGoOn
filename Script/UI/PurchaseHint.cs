using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class PurchaseHint : Node
{
	[Export] public ShopCard Card { get; private set; }
	[Export] public InputPrompt Prompt { get; private set; }

	public override void _Ready()
	{
		Card.AffordableChanged += OnAffordableChanged;
		Card.Pressed += OnCardPressed;
	}

	private void OnAffordableChanged(bool isAffordable)
	{
		if (isAffordable && Card.HasPurchaseHint)
		{
			Prompt.Appear();
		}
		else
		{
			Prompt.Leave();
		}
	}

	private void OnCardPressed()
	{
		Prompt.Leave();
		Card.AffordableChanged -= OnAffordableChanged;
		Card.Pressed -= OnCardPressed;
	}
}
