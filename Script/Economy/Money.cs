using Godot;
using ShowMustGoOn.Upgrades;

namespace ShowMustGoOn.Economy;

public partial class Money : Node
{
    [Export] public EconomyTuning Tuning { get; set; }
    [Export] public Fame Fame { get; set; }
    [Export] public UpgradeInventory Inventory { get; set; }

    public Stat Balance { get; private set; }

    public override void _Ready()
    {
        if (Tuning == null)
        {
            GD.PushError("Tuning is null, creating one...");
            Tuning = new EconomyTuning();
        }
        
        Balance = new Stat(0f, 0f, Tuning.MaxMoney);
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
        
        return Fame.Spectators.Value * Tuning.IncomePerSpectatorPerSecond * GetMultiplier();
    }
}
