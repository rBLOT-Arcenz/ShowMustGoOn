using Godot;

namespace ShowMustGoOn.Band;

[GlobalClass]
public partial class MusicianLook : Resource
{
	[Export] public string DisplayName { get; private set; } = "";
	[Export] public Color Color { get; private set; } = Colors.White;
	[Export] public Texture2D Icon { get; private set; }
	[Export] public Texture2D Splash { get; private set; }
	[Export] public Texture2D SplashBackground { get; private set; }
}
