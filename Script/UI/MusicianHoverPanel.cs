using System.Collections.Generic;
using Godot;
using ShowMustGoOn.Band;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

public partial class MusicianHoverPanel : Control
{
	[Export] public BandLook Look { get; private set; }
	[Export] public Godot.Collections.Array<MusicianButton> Musicians { get; private set; } = new();
	[Export] public Label NameLabel { get; private set; }
	[Export] public Label LevelLabel { get; private set; }
	[Export] public Control LevelStar { get; private set; }
	[Export] public TextureRect IconRect { get; private set; }
	[Export] public Control SwitchHint { get; private set; }
	[Export] public Label SwitchLabel { get; private set; }
	[Export] public string PlayText { get; private set; } = "CLIC POUR JOUER";
	[Export] public string SwitchText { get; private set; } = "CLIC POUR SWITCH";
	[Export] public AnimationPlayer Animations { get; private set; }

	private readonly Dictionary<Instruments, int> _levels = new();
	private readonly HashSet<Instruments> _atMaxLevel = new();
	private MusicianButton _hovered;
	private Instruments? _selected;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
			GameEvents.Instance.MusicianXpChanged += OnMusicianXpChanged;
		}
		else
		{
			GD.PushError("MusicianHoverPanel: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
			GameEvents.Instance.MusicianXpChanged -= OnMusicianXpChanged;
		}
	}

	public override void _Ready()
	{
		Visible = false;

		foreach (MusicianButton musician in Musicians)
		{
			musician.MouseEntered += () => ShowFor(musician);
			musician.MouseExited += () => HideFor(musician);
		}
	}

	private void ShowFor(MusicianButton musician)
	{
		MusicianLook look = Look.Get(musician.Instrument);
		if (look == null)
		{
			return;
		}

		_hovered = musician;
		NameLabel.Text = look.DisplayName;
		IconRect.Texture = look.Icon;
		SwitchHint.Visible = musician.Instrument != _selected;
		SwitchLabel.Text = _selected == null ? PlayText : SwitchText;
		ShowLevel();

		Position = musician.Position + new Vector2(musician.Size.X * 0.5f, 0f);
		Animations.Stop();
		Animations.Play("show");
	}

	private void HideFor(MusicianButton musician)
	{
		if (_hovered == null || musician != _hovered)
		{
			return;
		}

		_hovered = null;
		Animations.Play("hide");
	}

	private void ShowLevel()
	{
		if (!_levels.TryGetValue(_hovered.Instrument, out int level))
		{
			return;
		}

		bool isMax = _atMaxLevel.Contains(_hovered.Instrument);
		LevelLabel.Text = NumberFormat.FormatLevel(level, isMax);
		LevelStar.Visible = !isMax;
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		_selected = instrument;
		HideFor(_hovered);
	}

	private void OnMusicianXpChanged(Instruments instrument, int level, int xpInLevel, int xpToNextLevel)
	{
		_levels[instrument] = level;

		if (xpToNextLevel == 0)
		{
			_atMaxLevel.Add(instrument);
		}

		if (_hovered != null && _hovered.Instrument == instrument)
		{
			ShowLevel();
		}
	}
}
