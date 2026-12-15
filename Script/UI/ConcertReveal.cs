using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ConcertReveal : Node
{
	[Export] public Godot.Collections.Array<CanvasItem> Items { get; private set; } = new();

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ConcertStarted += OnConcertStarted;
		}
		else
		{
			GD.PushError("ConcertReveal: GameEvents.Instance is null, ConcertStarted not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ConcertStarted -= OnConcertStarted;
		}
	}

	public override void _Ready()
	{
		SetItemsVisible(false);
	}

	private void OnConcertStarted()
	{
		SetItemsVisible(true);
	}

	private void SetItemsVisible(bool visible)
	{
		foreach (CanvasItem item in Items)
		{
			item.Visible = visible;
		}
	}
}
