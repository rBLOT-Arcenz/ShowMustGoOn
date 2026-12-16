using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;

namespace ShowMustGoOn.UI;

public partial class ComboSplash : Control
{
	[Export] public BandLook Look { get; private set; }
	[Export] public TextureRect Portrait { get; private set; }
	[Export] public TextureRect Background { get; private set; }
	[Export] public Label ComboLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }
	[Export] public Timer Cooldown { get; private set; }

	private Instruments _instrument;
	private bool _isMaxCombo;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ComboChanged += OnComboChanged;
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		}
		else
		{
			GD.PushError("ComboSplash: GameEvents.Instance is null, signals not connected");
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
		Visible = false;
		Animations.AnimationFinished += OnAnimationFinished;
	}

	private void OnAnimationFinished(StringName animation)
	{
		if (animation == "show")
		{
			GameEvents.Instance?.EmitComboSplashHidden();
		}
	}

	private void OnComboChanged(int streak, ComboTier tier, ComboTier nextTier)
	{
		bool isMaxCombo = tier != null && nextTier == null;

		if (isMaxCombo && !_isMaxCombo)
		{
			TryShow(tier);
		}
		else if (!isMaxCombo)
		{
			Leave();
		}

		_isMaxCombo = isMaxCombo;
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		_instrument = instrument;
		Leave();
	}

	private void TryShow(ComboTier tier)
	{
		if (!Cooldown.IsStopped())
		{
			return;
		}

		MusicianLook musician = Look.Get(_instrument);
		if (musician == null || musician.Splash == null)
		{
			return;
		}

		Portrait.Texture = musician.Splash;
		Background.Texture = musician.SplashBackground;
		ComboLabel.Text = "COMBO " + NumberFormat.FormatMultiplier(tier.Multiplier);
		ComboLabel.LabelSettings.SetStackedShadowColor(0, musician.Color);

		Cooldown.Start();
		Animations.Stop();
		Animations.Play("show");
		GameEvents.Instance?.EmitComboSplashShown(_instrument);
	}

	private void Leave()
	{
		if (Animations.CurrentAnimation == "show")
		{
			Animations.Play("leave");
			GameEvents.Instance?.EmitComboSplashHidden();
		}
	}
}
