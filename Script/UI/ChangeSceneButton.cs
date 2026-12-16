using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ChangeSceneButton : Button
{
	[Export(PropertyHint.File, "*.tscn")] public string ScenePath { get; private set; } = "";

	public override void _Pressed()
	{
		Error error = GetTree().ChangeSceneToFile(ScenePath);
		if (error != Error.Ok)
		{
			GD.PushError("ChangeSceneButton: cannot load scene '" + ScenePath + "' (" + error + ")");
		}
	}
}
