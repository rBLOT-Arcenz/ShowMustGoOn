using Godot;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class ShopPanel : Control
{
	[Export] public PackedScene CardScene { get; private set; }
	[Export] public Container StatCards { get; private set; }
	[Export] public Container GameplayCards { get; private set; }

	public void Build(Shop shop, UpgradeInventory inventory)
	{
		Clear(StatCards);
		Clear(GameplayCards);

		foreach (Upgrade upgrade in shop.Upgrades)
		{
			ShopCard card = CardScene.Instantiate<ShopCard>();
			card.Name = upgrade.DisplayName;
			GetCards(upgrade.Category).AddChild(card);
			card.Setup(shop, inventory, upgrade);
		}
	}

	private Container GetCards(UpgradeCategory category)
	{
		switch (category)
		{
			case UpgradeCategory.Gameplay:
				return GameplayCards;
			default:
				return StatCards;
		}
	}

	private void Clear(Container cards)
	{
		foreach (Node child in cards.GetChildren())
		{
			child.QueueFree();
		}
	}
}
