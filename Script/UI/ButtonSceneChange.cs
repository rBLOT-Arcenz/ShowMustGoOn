using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ButtonSceneChange : Node
{
	[Export] public BaseButton Button { get; private set; }
	[Export(PropertyHint.File, "*.tscn")] public string ScenePath { get; private set; } = "";

	public override void _Ready()
	{
		if (Button == null)
		{
			GD.PushError("ButtonSceneChange: Button is null, scene cannot change");
			return;
		}

		Button.Pressed += OnPressed;
	}

	private void OnPressed()
	{
		Error error = GetTree().ChangeSceneToFile(ScenePath);
		if (error != Error.Ok)
		{
			GD.PushError("ButtonSceneChange: cannot load scene '" + ScenePath + "' (" + error + ")");
		}
	}
}
