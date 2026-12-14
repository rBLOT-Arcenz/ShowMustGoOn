using Godot;

namespace ShowMustGoOn.UI;

public partial class XpBar : Control
{
	[Export] public TextureProgressBar Bar { get; private set; }
	[Export] public Label LevelLabel { get; private set; }

	public override void _Ready()
	{
		if (Bar == null)
		{
			GD.PushError("XpBar: Bar is null");
		}

		if (LevelLabel == null)
		{
			GD.PushError("XpBar: LevelLabel is null");
		}
	}

	public void SetProgress(int level, int xpInLevel, int xpToNextLevel)
	{
		if (Bar != null)
		{
			if (xpToNextLevel == 0)
			{
				Bar.MaxValue = 1;
				Bar.Value = 1;
			}
			else
			{
				Bar.MaxValue = xpToNextLevel;
				Bar.Value = xpInLevel;
			}
		}

		if (LevelLabel != null)
		{
			LevelLabel.Text = "LVL " + level;
		}
	}
}
