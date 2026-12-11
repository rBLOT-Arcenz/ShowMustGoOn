using System.Collections.Generic;
using Godot;

namespace ShowMustGoOn.Upgrades;

public partial class UpgradeInventory : Node
{
	private readonly Dictionary<Upgrade, int> _levels = new();

	public void Register(Upgrade upgrade)
	{
		_levels.TryAdd(upgrade, 0);
	}

	public int GetLevel(Upgrade upgrade)
	{
		return _levels.GetValueOrDefault(upgrade);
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

	public float GetMultiplier(Upgrade upgrade)
	{
		int level = GetLevel(upgrade);
		if (level == 0)
		{
			return upgrade.BaseMultiplier;
		}

		return upgrade.Levels[level - 1].Multiplier;
	}

	public float GetStat(UpgradeStat stat)
	{
		float value = 1f;
		foreach (Upgrade upgrade in _levels.Keys)
		{
			if (upgrade.Target == stat)
			{
				value *= GetMultiplier(upgrade);
			}
		}

		return value;
	}

	public void AddLevel(Upgrade upgrade)
	{
		if (!IsMaxed(upgrade))
		{
			_levels[upgrade] = GetLevel(upgrade) + 1;
		}
	}
}
