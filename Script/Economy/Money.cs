using Godot;

namespace ShowMustGoOn.Economy;

public partial class Money : Node
{
    [Export] public Fame Fame { get; set; }

    [Export] public float IncomePerSpectatorPerSecond { get; set; } = 0.1f;

    public Stat Balance { get; private set; }

    public override void _Ready()
    {
        Balance = new Stat();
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

        float deltaFloat = (float)delta;
        Balance.Add(Fame.Spectators.Value * IncomePerSpectatorPerSecond * GetMultiplier() * deltaFloat);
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

    //TODO : Multiplier
    private float GetMultiplier()
    {
        return 1.0f;
    }
}
