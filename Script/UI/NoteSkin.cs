using Godot;
using ShowMustGoOn.Band;

namespace ShowMustGoOn.UI;

public partial class NoteSkin : Node
{
	[Export] public Node2D Key { get; private set; }
	[Export] public TextureRect IconRect { get; private set; }

	public void Apply(MusicianLook musician)
	{
		Key.SelfModulate = musician.Color;
		IconRect.Texture = musician.Icon;
	}
}
