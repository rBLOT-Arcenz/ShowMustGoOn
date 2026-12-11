using Godot;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Economy;

public partial class Money : Node
{
    [Export] public Fame Fame { get; set; }
    [Export] public UpgradeInventory Inventory { get; set; }

    [Export] public float IncomePerSpectatorPerSecond { get; set; } = 1f;

    public Stat Balance { get; private set; }

    public override void _Ready()
    {
        Balance = new Stat(0f, 0f, 100_000_000f);
        if (Fame == null)
        {
            GD.PushError("Fame is null");
        }
    }

    public override void _Process(double delta)
    {
        if (Fame == null)
        {
            return;
        }

        Balance.Add(GetIncomePerSecond() * (float)delta);
    }

    public bool TrySpend(float amount)
    {
        if (amount < 0)
        {
            return false;
        }

        if (Balance.Value < amount)
        {
            return false;
        }

        Balance.Remove(amount);
        return  true;
    }

    private float GetMultiplier()
    {
        if (Inventory == null)
        {
            return 1f;
        }

        return Inventory.GetStat(UpgradeStat.MoneyGain);
    }

    public float GetIncomePerSecond()
    {
        if (Fame == null)
        {
            return 0f;
        }
        
        return Fame.Spectators.Value * IncomePerSpectatorPerSecond * GetMultiplier();
    }
}
