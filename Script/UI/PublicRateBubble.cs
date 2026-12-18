using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class PublicRateBubble : TextureRect
{
	[Export] public Label RateLabel { get; private set; }
	[Export] public float Smoothing { get; private set; } = 1f;
	[Export] public float RefreshInterval { get; private set; } = 0.25f;
	[Export] public Color LossColor { get; private set; } = new Color(1f, 0.42f, 0.45f);

	private float _spectators;
	private float _previousSpectators;
	private float _rate;
	private float _sinceRefresh;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsChanged += OnSpectatorsChanged;
		}
		else
		{
			GD.PushError("PublicRateBubble: GameEvents.Instance is null, SpectatorsChanged not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.SpectatorsChanged -= OnSpectatorsChanged;
		}
	}

	public override void _Ready()
	{
		ShowRate();
	}

	public override void _Process(double delta)
	{
		float step = (float)delta;
		if (step <= 0f)
		{
			return;
		}

		float instantRate = (_spectators - _previousSpectators) / step;
		_previousSpectators = _spectators;
		_rate = Mathf.Lerp(_rate, instantRate, 1f - Mathf.Exp(-step / Smoothing));

		_sinceRefresh += step;
		if (_sinceRefresh < RefreshInterval)
		{
			return;
		}

		_sinceRefresh = 0f;
		ShowRate();
	}

	private void OnSpectatorsChanged(float spectators)
	{
		_spectators = spectators;
	}

	private void ShowRate()
	{
		if (_rate <= -1f)
		{
			RateLabel.Text = "-" + NumberFormat.FormatCompact(-_rate) + "/s";
			Modulate = LossColor;
			return;
		}

		RateLabel.Text = "+" + NumberFormat.FormatCompact(Mathf.Max(_rate, 0f)) + "/s";
		Modulate = Colors.White;
	}
}
