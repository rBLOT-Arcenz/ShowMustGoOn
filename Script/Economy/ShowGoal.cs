using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

[GlobalClass]
public partial class ShowGoal : Node
{
	[Export] public EconomyTuning Tuning { get; private set; }

	private bool _isReached;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsChanged += OnSpectatorsChanged;
		}
		else
		{
			GD.PushError("ShowGoal: GameEvents.Instance is null, SpectatorsChanged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsChanged -= OnSpectatorsChanged;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("ShowGoal: Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}
	}

	private void OnSpectatorsChanged(float spectators)
	{
		if (_isReached || spectators < Tuning.SpectatorsToEndShow)
		{
			return;
		}

		_isReached = true;
		GameEvents.Instance?.EmitShowEnded();
	}
}
