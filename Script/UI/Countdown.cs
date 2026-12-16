using Godot;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class Countdown : Control
{
	[Export] public Label TitleLabel { get; private set; }
	[Export] public Label NumberLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }

	private float _timeLeft;
	private int _shownNumber;

	public override void _Ready()
	{
		Visible = false;
		SetProcess(false);
	}

	public override void _Process(double delta)
	{
		_timeLeft -= (float)delta;
		if (_timeLeft <= 0f)
		{
			SetProcess(false);
			Animations.Play("leave");
			return;
		}

		int number = Mathf.CeilToInt(_timeLeft);
		if (number != _shownNumber)
		{
			ShowNumber(number);
			Animations.Play("tick");
		}
	}

	public void Begin(string title, float duration)
	{
		if (duration <= 0f)
		{
			return;
		}

		TitleLabel.Text = title;
		_timeLeft = duration;
		ShowNumber(Mathf.CeilToInt(duration));
		Visible = true;
		SetProcess(true);
		Animations.Stop();
		Animations.Play("show");
	}

	private void ShowNumber(int number)
	{
		_shownNumber = number;
		NumberLabel.Text = number.ToString();
	}
}
