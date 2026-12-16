using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class Crowd : Node2D
{
	[Export] public Godot.Collections.Array<Spectator> Spectators { get; private set; } = new();

	[ExportGroup("Timing")]
	[Export] public float ArrivalDelay { get; private set; } = 0.12f;
	[Export] public float Patience { get; private set; } = 1.5f;
	[Export] public float DepartureDelay { get; private set; } = 1.5f;
	[Export] public float EmptyingDelay { get; private set; } = 0.08f;

	private int _present;
	private int _expected;
	private float _delay;
	private float _boredom;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.CrowdLevelChanged += OnCrowdLevelChanged;
		}
		else
		{
			GD.PushError("Crowd: GameEvents.Instance is null, CrowdLevelChanged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.CrowdLevelChanged -= OnCrowdLevelChanged;
		}
	}

	public override void _Process(double delta)
	{
		UpdateBoredom((float)delta);

		_delay -= (float)delta;
		if (_delay > 0f)
		{
			return;
		}

		if (_present < _expected)
		{
			LetIn();
		}
		else if (WantsToLeave())
		{
			LetOut();
		}
	}

	private void OnCrowdLevelChanged(int level, int maxLevel)
	{
		_expected = Mathf.CeilToInt(Spectators.Count * (float)level / maxLevel);
	}

	private void UpdateBoredom(float delta)
	{
		if (_present > _expected)
		{
			_boredom += delta;
		}
		else
		{
			_boredom = 0f;
		}
	}

	private bool WantsToLeave()
	{
		if (_present <= _expected)
		{
			return false;
		}

		return _expected == 0 || _boredom > Patience;
	}

	private void LetIn()
	{
		Spectators[_present].Arrive();
		_present++;
		_delay = ArrivalDelay;
	}

	private void LetOut()
	{
		_delay = GetDepartureDelay();
		_present--;
		Spectators[_present].Leave();
	}

	private float GetDepartureDelay()
	{
		if (_expected == 0)
		{
			return EmptyingDelay;
		}

		return DepartureDelay / (_present - _expected);
	}
}
