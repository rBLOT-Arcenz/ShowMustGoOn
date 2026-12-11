using Godot;
using Godot.Collections;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class ShopPanel : VBoxContainer
{
	[Export] public PackedScene CardScene { get; private set; }

	public void Build(Shop shop, UpgradeInventory inventory)
	{
		Array<Node> children = GetChildren();
		foreach (Node child in children)
		{
			child.QueueFree();
		}

		foreach (Upgrade upgrade in shop.Upgrades)
		{
			ShopCard card = CardScene.Instantiate<ShopCard>();
			card.Name = upgrade.DisplayName;
			AddChild(card);
			card.Setup(shop, inventory, upgrade);
		}
	}
}
