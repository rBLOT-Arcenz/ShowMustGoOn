using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class Money : Node
{
	[Export] public EconomyTuning Tuning { get; private set; }
	[Export] public Fame Fame { get; private set; }
	[Export] public float EarningInterval { get; private set; } = 1f;

	private Stat _balance;
	private bool increaseBalancePaused = false;
	private float _sinceEarning;

	public IReadOnlyStat Balance { get { return _balance; } }

	public override void _Ready()
	{
		GameEvents.Instance.MusicTransitionStarted += PauseBalanceIncrease;
		GameEvents.Instance.NoteScored += ResumeBalanceIncrease;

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

    public override void _ExitTree()
    {
        GameEvents.Instance.MusicTransitionStarted -= PauseBalanceIncrease;
        GameEvents.Instance.NoteScored -= ResumeBalanceIncrease;
    }

	public override void _Process(double delta)
	{
		if (Fame == null || increaseBalancePaused)
		{
			return;
		}

		_balance.Add(GetIncomePerSecond() * (float)delta);
		AnnounceEarning((float)delta);
	}

	private void AnnounceEarning(float delta)
	{
		if (GetIncomePerSecond() < 1f)
		{
			return;
		}

		_sinceEarning += delta;
		if (_sinceEarning < EarningInterval)
		{
			return;
		}

		_sinceEarning = 0f;
		GameEvents.Instance.EmitMoneyEarned();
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
		if (Fame == null ||increaseBalancePaused)
		{
			return 0f;
		}

		return Fame.Spectators.Value * Tuning.IncomePerSpectatorPerSecond;
    }

    void PauseBalanceIncrease()
    {
		increaseBalancePaused = true;
    }

    void ResumeBalanceIncrease(Judgement judgement, Instruments musician, float comboMultiplier)
    {
		if (increaseBalancePaused) 
		{
			increaseBalancePaused = false;
		}
    }
}
