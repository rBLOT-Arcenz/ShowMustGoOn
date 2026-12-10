using System.Collections.Generic;
using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.Upgrades;

public partial class Shop : Node
{
	[Export] public Money Money { get; set; }
	[Export] public Godot.Collections.Array<Upgrade> Upgrades { get; set; } = new();

	private readonly Dictionary<Upgrade, int> _ownedLevels = new();

	public int GetLevel(Upgrade upgrade)
	{
		return _ownedLevels.GetValueOrDefault(upgrade);
	}

	public bool IsMaxed(Upgrade upgrade)
	{
		return GetLevel(upgrade) >= upgrade.Levels.Count;
	}

	public UpgradeLevel GetNextLevel(Upgrade upgrade)
	{
		if (IsMaxed(upgrade))
		{
			return null;
		}

		return upgrade.Levels[GetLevel(upgrade)];
	}

	public bool CanBuy(Upgrade upgrade)
	{
		if (IsMaxed(upgrade) || Money == null)
		{
			return false;
		}

		return Money.Balance.Value >= GetNextLevel(upgrade).Cost;
	}

	public bool TryBuy(Upgrade upgrade)
	{
		if (!CanBuy(upgrade))
		{
			return false;
		}

		if (!Money.TrySpend(GetNextLevel(upgrade).Cost))
		{
			return false;
		}

		int newLevel = GetLevel(upgrade) + 1;
		_ownedLevels[upgrade] = newLevel;
		GameEvents.Instance?.EmitUpgradePurchased(upgrade, newLevel);
		return true;
	}

	public float GetMultiplier(Upgrade upgrade)
	{
		int level = GetLevel(upgrade);
		if (level == 0)
		{
			return 1f;
		}

		return upgrade.Levels[level - 1].Multiplier;
	}

	public float GetStat(UpgradeStat stat)
	{
		float value = 1f;
		foreach (Upgrade upgrade in Upgrades)
		{
			if (upgrade != null && upgrade.Target == stat)
			{
				value *= GetMultiplier(upgrade);
			}
		}

		return value;
	}
}
