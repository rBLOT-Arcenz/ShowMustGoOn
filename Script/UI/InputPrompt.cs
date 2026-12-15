using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class InputPrompt : Node2D
{
	[Export] public Texture2D ReleasedTexture { get; private set; }
	[Export] public Texture2D PressedTexture { get; private set; }
	[Export] public Sprite2D ReleasedSprite { get; private set; }
	[Export] public Sprite2D PressedSprite { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }

	private bool _isShown;

	public override void _Ready()
	{
		ReleasedSprite.Texture = ReleasedTexture;
		PressedSprite.Texture = PressedTexture;
	}

	public void Appear()
	{
		if (_isShown)
		{
			return;
		}

		_isShown = true;
		Animations.Play("appear");
		Animations.Queue("press");
	}

	public void Leave()
	{
		if (!_isShown)
		{
			return;
		}

		_isShown = false;
		Animations.Play("leave");
	}
}
