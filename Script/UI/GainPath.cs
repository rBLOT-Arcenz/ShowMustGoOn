using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class GainPath : Path2D
{
	[Export] public GainSource Source { get; private set; }
	[Export] public bool IsBonus { get; private set; }
	[Export] public PackedScene PopupScene { get; private set; }
	[Export] public StatCounter Counter { get; private set; }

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

	private void OnSpectatorsGained(GainSource source, float amount)
	{
		if (source != Source)
		{
			return;
		}

		GainPopup popup = PopupScene.Instantiate<GainPopup>();
		AddChild(popup);
		popup.Arrived += Counter.Bump;
		popup.Fly(amount, IsBonus);
	}
}
