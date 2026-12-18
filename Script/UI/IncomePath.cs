using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class IncomePath : Path2D
{
	[Export] public PackedScene PopupScene { get; private set; }
	[Export] public StatCounter Counter { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.MoneyEarned += OnMoneyEarned;
		}
		else
		{
			GD.PushError("IncomePath: GameEvents.Instance is null, MoneyEarned not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.MoneyEarned -= OnMoneyEarned;
		}
	}

	private void OnMoneyEarned()
	{
		FlyingPopup popup = PopupScene.Instantiate<FlyingPopup>();
		AddChild(popup);
		popup.Arrived += Counter.Bump;
		popup.Fly();
	}
}
