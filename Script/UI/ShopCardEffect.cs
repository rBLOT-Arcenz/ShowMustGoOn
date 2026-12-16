using Godot;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.UI;

public partial class ShopCardEffect : HBoxContainer
{
	[Export] public Label MainLabel { get; private set; }
	[Export] public TextureRect IconRect { get; private set; }
	[Export] public TextureRect SecondIconRect { get; private set; }
	[Export] public Label SeparatorLabel { get; private set; }
	[Export] public TextureRect TriggerIconRect { get; private set; }

	public void Refresh(Upgrade upgrade, UpgradeInventory inventory)
	{
		UpgradeLevel nextLevel = inventory.GetNextLevel(upgrade);

		MainLabel.Text = GetMainText(upgrade, nextLevel, inventory.GetMultiplier(upgrade));
		MainLabel.Visible = MainLabel.Text != "";
		IconRect.Texture = GetIcon(upgrade, nextLevel);
		IconRect.Visible = IconRect.Texture != null;
		SecondIconRect.Texture = upgrade.EffectSecondIcon;
		SecondIconRect.Visible = upgrade.EffectSecondIcon != null;
		TriggerIconRect.Texture = upgrade.EffectTriggerIcon;
		TriggerIconRect.Visible = upgrade.EffectTriggerIcon != null;
		SeparatorLabel.Visible = TriggerIconRect.Visible;
	}

	private static string GetMainText(Upgrade upgrade, UpgradeLevel nextLevel, float currentMultiplier)
	{
		if (upgrade.Target != UpgradeStat.None)
		{
			if (nextLevel == null)
			{
				return NumberFormat.FormatMultiplier(currentMultiplier);
			}

			return NumberFormat.FormatMultiplier(nextLevel.Multiplier);
		}

		if (nextLevel == null || nextLevel.EffectText == "")
		{
			return upgrade.EffectText;
		}

		return nextLevel.EffectText;
	}

	private static Texture2D GetIcon(Upgrade upgrade, UpgradeLevel nextLevel)
	{
		if (nextLevel == null || nextLevel.EffectIcon == null)
		{
			return upgrade.EffectIcon;
		}

		return nextLevel.EffectIcon;
	}
}
