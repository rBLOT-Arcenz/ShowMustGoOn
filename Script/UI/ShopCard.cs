using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class ShopCard : Button
{
	private enum CardState
	{
		Affordable,
		Unaffordable,
		Maxed
	}

	[Signal]
	public delegate void AffordableChangedEventHandler(bool isAffordable);

	[Export] public TextureRect IconRect { get; private set; }
	[Export] public Label TitleLabel { get; private set; }
	[Export] public ShopCardEffect Effect { get; private set; }
	[Export] public Label CostLabel { get; private set; }
	[Export] public Label RankLabel { get; private set; }

	[Export] public Material UnaffordableMaterial { get; private set; }
	[Export] public Material MaxedMaterial { get; private set; }
	[Export] public Material MaxedIconMaterial { get; private set; }
	[Export] public Godot.Collections.Array<CanvasItem> PriceItems { get; private set; } = new();
	[Export] public Godot.Collections.Array<CanvasItem> MaxedItems { get; private set; } = new();
	[Export] public AnimationPlayer Animations { get; private set; }

	private Shop _shop;
	private UpgradeInventory _inventory;
	private Upgrade _upgrade;
	private CardState? _state;
	private bool _isMouseOver;
	private bool _isHoverShown;

	public bool HasPurchaseHint { get { return _upgrade.HasPurchaseHint; } }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased += OnUpgradePurchased;
		}
		else
		{
			GD.PushError("ShopCard: GameEvents.Instance is null, UpgradePurchased not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased -= OnUpgradePurchased;
		}
	}

	public override void _Ready()
	{
		Pressed += OnPressed;
		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
	}

	public override void _Process(double delta)
	{
		if (_shop == null || _inventory == null)
		{
			return;
		}

		CardState state = ComputeState();
		if (state == _state)
		{
			return;
		}

		CardState? previousState = _state;
		_state = state;
		ApplyState(state);
		EmitSignal(SignalName.AffordableChanged, state == CardState.Affordable);

		if (previousState == CardState.Unaffordable && state == CardState.Affordable)
		{
			GameEvents.Instance?.EmitUpgradeAffordable(_upgrade);
		}
	}

	public void Setup(Shop shop, UpgradeInventory inventory, Upgrade upgrade)
	{
		_shop = shop;
		_inventory = inventory;
		_upgrade = upgrade;

		TitleLabel.Text = upgrade.DisplayName;
		if (upgrade.Icon != null)
		{
			IconRect.Texture = upgrade.Icon;
		}

		Refresh();
	}

	private void Refresh()
	{
		RankLabel.Text = "lvl " + _inventory.GetLevel(_upgrade);
		if (!_inventory.IsMaxed(_upgrade))
		{
			CostLabel.Text = NumberFormat.Format(_inventory.GetNextLevel(_upgrade).Cost);
		}
		Effect.Refresh(_upgrade, _inventory);
	}

	private CardState ComputeState()
	{
		if (_inventory.IsMaxed(_upgrade))
		{
			return CardState.Maxed;
		}

		return _shop.CanBuy(_upgrade) ? CardState.Affordable : CardState.Unaffordable;
	}

	private void ApplyState(CardState state)
	{
		switch (state)
		{
			case CardState.Affordable:
				Disabled = false;
				Material = null;
				Animations.Play("scale");
				Animations.Queue("call");
				break;
			case CardState.Unaffordable:
				Disabled = true;
				Material = UnaffordableMaterial;
				Animations.Play("RESET");
				break;
			case CardState.Maxed:
				Disabled = true;
				Material = MaxedMaterial;
				IconRect.UseParentMaterial = false;
				IconRect.Material = MaxedIconMaterial;
				SetItemsVisible(PriceItems, false);
				SetItemsVisible(MaxedItems, true);
				Animations.Play("RESET");
				break;
		}

		UpdateHover();
	}

	private static void SetItemsVisible(Godot.Collections.Array<CanvasItem> items, bool visible)
	{
		foreach (CanvasItem item in items)
		{
			item.Visible = visible;
		}
	}

	private void UpdateHover()
	{
		bool shouldShow = _isMouseOver && _state == CardState.Affordable;
		if (shouldShow == _isHoverShown)
		{
			return;
		}

		_isHoverShown = shouldShow;
		if (shouldShow)
		{
			Animations.Play("hover");
			GameEvents.Instance?.EmitUpgradeHovered(_upgrade);
		}
		else
		{
			Animations.PlayBackwards("hover");
			if (_state == CardState.Affordable)
			{
				Animations.Queue("call");
			}
		}
	}

	private void OnPressed()
	{
		_shop.TryBuy(_upgrade);
	}

	private void OnMouseEntered()
	{
		_isMouseOver = true;
		UpdateHover();
	}

	private void OnMouseExited()
	{
		_isMouseOver = false;
		UpdateHover();
	}

	private void OnUpgradePurchased(Upgrade upgrade, int level)
	{
		if (_upgrade == upgrade)
		{
			Refresh();
		}
	}
}
