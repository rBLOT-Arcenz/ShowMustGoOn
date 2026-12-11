using Godot;

namespace ShowMustGoOn.UI;

public partial class StatCounter : PanelContainer
{
	[Export] public string Title { get; set; } = "";
	[Export] public Texture2D Icon { get; set; }

	[Export] public TextureRect IconRect { get; set; }
	[Export] public Label TitleLabel { get; set; }
	[Export] public Label ValueLabel { get; set; }
	[Export] public Label RateLabel { get; set; }
	
	public override void _Ready()
	{
		TitleLabel.Text = Title;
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
			RateLabel.SetVisible(false);
			return;
		}
		RateLabel.SetVisible(true);
		RateLabel.Text = text;
	}
	
}
