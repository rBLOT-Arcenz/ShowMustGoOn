using Godot;

namespace ShowMustGoOn.Economy;

public partial class Money : Node
{
	[Export] public EconomyTuning Tuning { get; private set; }
	[Export] public Fame Fame { get; private set; }

	private Stat _balance;

	public IReadOnlyStat Balance { get { return _balance; } }

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("Money: Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}

		_balance = new Stat(Tuning.StartingMoney, 0f, Tuning.MaxMoney);
		if (Fame == null)
		{
			GD.PushError("Money: Fame is null, there will be no income");
		}
	}

	public override void _Process(double delta)
	{
		if (Fame == null)
		{
			return;
		}

		_balance.Add(GetIncomePerSecond() * (float)delta);
	}

	public bool TrySpend(float amount)
	{
		if (amount < 0)
		{
			return false;
		}

		if (_balance.Value < amount)
		{
			return false;
		}

		_balance.Remove(amount);
		return true;
	}

	public float GetIncomePerSecond()
	{
		if (Fame == null)
		{
			return 0f;
		}

		return Fame.Spectators.Value * Tuning.IncomePerSpectatorPerSecond;
	}
}
