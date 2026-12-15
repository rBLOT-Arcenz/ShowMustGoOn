using Godot;

namespace ShowMustGoOn.UI;

public partial class StatCounter : Control
{
	[Export] public Texture2D Icon { get; private set; }
	[Export] public Control RateBubble { get; private set; }
	[Export] public TextureRect IconRect { get; private set; }
	[Export] public Label ValueLabel { get; private set; }
	[Export] public Label RateLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }
	
	public override void _Ready()
	{
		if (Icon != null)
		{
			IconRect.Texture = Icon;
		}
	}

	public void SetValue(string text)
	{
		ValueLabel.Text = text;
	}

	public void SetRate(string text)
	{
		if (text == "")
		{
			RateBubble.SetVisible(false);
			return;
		}
		RateBubble.SetVisible(true);
		RateLabel.Text = text;
	}

	public void Bump()
	{
		Animations.Stop();
		Animations.Play("bump");
	}
}
