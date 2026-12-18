using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class GainPath : Path2D
{
	[Export] public Instruments Musician { get; private set; }
	[Export] public PackedScene PopupScene { get; private set; }
	[Export] public PublicGoalBar GoalBar { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsGained += OnSpectatorsGained;
		}
		else
		{
			GD.PushError("GainPath: GameEvents.Instance is null, SpectatorsGained not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsGained -= OnSpectatorsGained;
		}
	}

	private void OnSpectatorsGained(Instruments musician, float amount)
	{
		if (musician != Musician)
		{
			return;
		}

		GainPopup popup = PopupScene.Instantiate<GainPopup>();
		AddChild(popup);
		popup.Arrived += GoalBar.Bump;
		popup.ShowAmount(amount);
		popup.Fly();
	}
}
