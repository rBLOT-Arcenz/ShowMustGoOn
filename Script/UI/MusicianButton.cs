using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class MusicianButton : TextureButton
{
	[Export] public Instruments Instrument { get; private set; }

	public override void _Ready()
	{
		Pressed += OnPressed;
	}

	private void OnPressed()
	{
		if (GameEvents.Instance == null)
		{
			return;
		}

		GameEvents.Instance.EmitInstrumentSelected(Instrument);
	}
}
