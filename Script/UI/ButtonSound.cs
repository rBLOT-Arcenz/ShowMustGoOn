using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ButtonSound : Node
{
	[Export] public BaseButton Button { get; private set; }

	public override void _Ready()
	{
		if (Button == null)
		{
			GD.PushError("ButtonSound: Button is null, no hover or click sound");
			return;
		}

		Button.MouseEntered += OnMouseEntered;
		Button.Pressed += OnPressed;
	}

	private void OnMouseEntered()
	{
		GameEvents.Instance?.EmitMenuButtonHovered();
	}

	private void OnPressed()
	{
		GameEvents.Instance?.EmitMenuButtonPressed();
	}
}
