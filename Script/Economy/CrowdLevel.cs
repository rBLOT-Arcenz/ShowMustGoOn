using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.Economy;

public partial class CrowdLevel : Node
{
	[Export] public EconomyTuning Tuning { get; private set; }
	[Export] public int MaxLevel { get; private set; } = 10;

	private int _level;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsChanged += OnSpectatorsChanged;
		}
		else
		{
			GD.PushError("CrowdLevel: GameEvents.Instance is null, SpectatorsChanged not connected");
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
			GD.PushError("CrowdLevel: Tuning is null, creating one...");
			Tuning = new EconomyTuning();
		}
	}

	private void OnSpectatorsChanged(float spectators)
	{
		int level = ComputeLevel(spectators);
		if (level == _level)
		{
			return;
		}

		_level = level;
		GameEvents.Instance?.EmitCrowdLevelChanged(level, MaxLevel);
	}

	private int ComputeLevel(float spectators)
	{
		if (spectators < 1f)
		{
			return 0;
		}

		float fill = Mathf.Log(1f + spectators) / Mathf.Log(1f + Tuning.FullRoomSpectators);
		return Mathf.Clamp(Mathf.FloorToInt(fill * MaxLevel), 0, MaxLevel);
	}
}
