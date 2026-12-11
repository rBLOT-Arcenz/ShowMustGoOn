using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class ShopCard : Button
{
	[Export] public TextureRect IconRect { get; private set; }
	[Export] public Label TitleLabel { get; private set; }
	[Export] public Label EffectLabel { get; private set; }
	[Export] public Label DescriptionLabel { get; private set; }
	[Export] public Label CostLabel { get; private set; }
	[Export] public Label RankLabel { get; private set; }

	[Export] public Color AffordableColor { get; private set; } = new Color(0.4f, 1f, 0.4f);
	[Export] public Color UnaffordableColor { get; private set; } = new Color(1f, 0.35f, 0.35f);
	[Export(PropertyHint.Range, "0,1,0.05")] public float UnaffordableAlpha { get; private set; } = 0.45f;

	private enum CardState
	{
		Affordable,
		Unaffordable,
		Maxed
	}

	private Shop _shop;
	private UpgradeInventory _inventory;
	private Upgrade _upgrade;
	private CardState? _state;

	public void Setup(Shop shop, UpgradeInventory inventory, Upgrade upgrade)
	{
		_shop = shop;
		_inventory = inventory;
		_upgrade = upgrade;
		
		TitleLabel.SetText(upgrade.DisplayName);
		DescriptionLabel.SetText(upgrade.Description);
		if (upgrade.Icon != null)
		{
			IconRect.Texture = upgrade.Icon;    
		}
		
		Refresh();
	}

	private void Refresh()
	{
		RankLabel.SetText("lvl " + _inventory.GetLevel(_upgrade));
		if (_inventory.IsMaxed(_upgrade))
		{
			CostLabel.SetText("MAX");
		}
		else
		{
			CostLabel.SetText(NumberFormat.Format(_inventory.GetNextLevel(_upgrade).Cost) + " €");
		}
		EffectLabel.SetText(FormatEffect());
	}

	private string FormatEffect()
	{
		float multiplier;
		
		if (_inventory.IsMaxed(_upgrade))
		{
			multiplier = _inventory.GetMultiplier(_upgrade);
		}
		else
		{
			multiplier = _inventory.GetNextLevel(_upgrade).Multiplier;
		}
		
		switch (_upgrade.Target)
		{
			case UpgradeStat.SpectatorGain:
				return ("Public x" + multiplier.ToString("0.##"));
			case UpgradeStat.PerfectGain:
				return ("Perfect x" + multiplier.ToString("0.##"));
			default:
				return "";
		}
	}

	public override void _Ready()
	{
		Pressed += OnPressed;
	}

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased += OnUpgradePurchased;
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.UpgradePurchased -= OnUpgradePurchased;
		}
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

		_state = state;
		ApplyState(state);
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
		Disabled = state != CardState.Affordable;

		switch (state)
		{
			case CardState.Affordable:
				Modulate = Colors.White;
				CostLabel.AddThemeColorOverride("font_color", AffordableColor);
				break;
			case CardState.Unaffordable:
				Modulate = new Color(1f, 1f, 1f, UnaffordableAlpha);
				CostLabel.AddThemeColorOverride("font_color", UnaffordableColor);
				break;
			case CardState.Maxed:
				Modulate = Colors.White;
				CostLabel.RemoveThemeColorOverride("font_color");
				break;
		}
	}

	private void OnPressed()
	{
		_shop.TryBuy(_upgrade);
	}
	
	private void OnUpgradePurchased(Upgrade upgrade, int level)
	{
		if (_upgrade == upgrade)
		{
			Refresh();
		}
	}
}
