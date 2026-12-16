using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class ComboAura : Node2D
{
	[Export] public BandLook Look { get; private set; }
	[Export] public CanvasItem Ring { get; private set; }
	[Export] public CanvasItem Gauge { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }

	private Color _ringColor;
	private Color _gaugeColor;
	private Instruments _instrument;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged += OnComboChanged;
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		}
		else
		{
			GD.PushError("ComboAura: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged -= OnComboChanged;
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
		}
	}

	public override void _Ready()
	{
		_ringColor = Ring.SelfModulate;
		_gaugeColor = Gauge.SelfModulate;
		Visible = false;
	}

	private void OnComboChanged(int streak, ComboTier tier, ComboTier nextTier)
	{
		bool isMaxTier = tier != null && nextTier == null;
		if (isMaxTier == Visible)
		{
			return;
		}

		if (isMaxTier)
		{
			TurnOn();
		}
		else
		{
			TurnOff();
		}
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		_instrument = instrument;

		if (Visible)
		{
			Paint();
		}
	}

	private void TurnOn()
	{
		Visible = true;
		Paint();
		Animations.Play("appear");
		Animations.Queue("loop");
	}

	private void TurnOff()
	{
		Visible = false;
		Ring.SelfModulate = _ringColor;
		Gauge.SelfModulate = _gaugeColor;
		Animations.Stop();
	}

	private void Paint()
	{
		MusicianLook musician = Look.Get(_instrument);
		if (musician != null)
		{
			Modulate = musician.Color;
			Ring.SelfModulate = musician.Color;
			Gauge.SelfModulate = musician.Color;
		}
	}
}
