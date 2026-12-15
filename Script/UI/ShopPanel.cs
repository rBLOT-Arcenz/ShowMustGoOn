using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class ShopPanel : Control
{
	[Export] public PackedScene CardScene { get; private set; }
	[Export] public Container StatCards { get; private set; }
	[Export] public Container GameplayCards { get; private set; }

	private Shop _shop;
	private UpgradeInventory _inventory;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased += OnUpgradePurchased;
		}
		else
		{
			GD.PushError("ShopPanel: GameEvents.Instance is null, UpgradePurchased not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased -= OnUpgradePurchased;
		}
	}

	public void Build(Shop shop, UpgradeInventory inventory)
	{
		_shop = shop;
		_inventory = inventory;

		if (shop.OpeningUpgrade != null)
		{
			ShowCards(new Godot.Collections.Array<Upgrade> { shop.OpeningUpgrade });
		}
		else
		{
			ShowCards(shop.Upgrades);
		}
	}

	private void OnUpgradePurchased(Upgrade upgrade, int level)
	{
		if (_shop != null && upgrade == _shop.OpeningUpgrade)
		{
			ShowCards(_shop.Upgrades);
		}
	}

	private void ShowCards(Godot.Collections.Array<Upgrade> upgrades)
	{
		Clear(StatCards);
		Clear(GameplayCards);

		foreach (Upgrade upgrade in upgrades)
		{
			AddCard(upgrade);
		}
	}

	private void AddCard(Upgrade upgrade)
	{
		ShopCard card = CardScene.Instantiate<ShopCard>();
		card.Name = upgrade.DisplayName;
		GetCards(upgrade.Category).AddChild(card);
		card.Setup(_shop, _inventory, upgrade);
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
