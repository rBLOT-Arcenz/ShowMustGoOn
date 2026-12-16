using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

public partial class LevelUpSplash : Control
{
	[Export] public BandLook Look { get; private set; }
	[Export] public BandTuning Tuning { get; private set; }
	[Export] public TextureRect Portrait { get; private set; }
	[Export] public TextureRect Background { get; private set; }
	[Export] public Label TitleLabel { get; private set; }
	[Export] public Label LevelLabel { get; private set; }
	[Export] public AnimationPlayer Animations { get; private set; }

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.MusicianLevelChanged += OnMusicianLevelChanged;
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		}
		else
		{
			GD.PushError("LevelUpSplash: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.MusicianLevelChanged -= OnMusicianLevelChanged;
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
		}
	}

	public override void _Ready()
	{
		if (Tuning == null)
		{
			GD.PushError("LevelUpSplash: Tuning is null, creating one...");
			Tuning = new BandTuning();
		}

		Visible = false;
	}

	private void OnMusicianLevelChanged(Instruments instrument, int level)
	{
		MusicianLook musician = Look.Get(instrument);
		if (musician == null || musician.Splash == null)
		{
			return;
		}

		Portrait.Texture = musician.Splash;
		Background.Texture = musician.SplashBackground;
		LevelLabel.Text = NumberFormat.FormatLevel(level, level >= Tuning.MaxLevel);
		TitleLabel.LabelSettings.SetStackedShadowColor(0, musician.Color);

		Animations.Stop();
		Animations.Play("show");
		GameEvents.Instance?.EmitComboSplashShown(instrument);
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		Leave();
	}

	private void Leave()
	{
		if (Animations.CurrentAnimation == "show")
		{
			Animations.Play("leave");
		}
	}
}
