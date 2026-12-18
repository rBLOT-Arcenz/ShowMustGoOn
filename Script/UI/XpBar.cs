using Godot;
using ShowMustGoOn.Band;

namespace ShowMustGoOn.UI;

public partial class XpBar : Control
{
	[Export] public TextureProgressBar Bar { get; private set; }
	[Export] public Control LevelText { get; private set; }
	[Export] public Label LevelLabel { get; private set; }
	[Export] public Label MaxLabel { get; private set; }
	[Export] public TextureRect Outline { get; private set; }
	[Export] public Label GainLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }
	[Export] public Label MultiplicatorLevel { get; private set; }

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

		if (LevelText == null)
		{
			GD.PushError("XpBar: LevelText is null");
		}

		if (MaxLabel == null)
		{
			GD.PushError("XpBar: MaxLabel is null");
		}

		if (Outline == null)
		{
			GD.PushError("XpBar: Outline is null");
		}

		if (GainLabel == null)
		{
			GD.PushError("XpBar: GainLabel is null");
		}

		if (Animations == null)
		{
			GD.PushError("XpBar: Animations is null");
		}
	}

	public void SetColor(Color color)
	{
		if (Bar != null)
		{
			Bar.TintProgress = color;
		}

		if (LevelLabel != null)
		{
			LevelLabel.SelfModulate = color;
		}

		if (MaxLabel != null)
		{
			MaxLabel.SelfModulate = color;
		}

		if (Outline != null)
		{
			Outline.SelfModulate = color;
		}
		if (MultiplicatorLevel != null)
		{
			MultiplicatorLevel.AddThemeColorOverride("font_shadow_color", color);
		}
	}

	public void SetOutlined(bool isOutlined)
	{
		if (Outline != null)
		{
			Outline.Visible = isOutlined;
		}
	}

	public void SetProgress(int level, int xpInLevel, int xpToNextLevel)
	{
		bool isMax = xpToNextLevel == 0;
		MultiplicatorLevel.Text = "x" + level;

		if (Bar != null)
		{
			if (isMax)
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
			LevelLabel.Text = level.ToString();
		}

		if (LevelText != null)
		{
			LevelText.Visible = !isMax;
		}

		if (MaxLabel != null)
		{
			MaxLabel.Visible = isMax;
		}
	}

	public void ShowGain(int amount)
	{
		if (GainLabel == null || Animations == null)
		{
			return;
		}

		GainLabel.Text = "+" + amount;
		Animations.Stop();
		Animations.Play("gain");
	}
}
