using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class MusicianButton : TextureButton
{
	[Export] public Instruments Instrument { get; private set; }
	[Export] public XpBar XpBar { get; private set; }
	[Export] public float HitInset { get; private set; } = 40f;

	private bool _isUnlocked;
	private bool _isSelected;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
			GameEvents.Instance.InstrumentUnlocked += OnInstrumentUnlocked;
			GameEvents.Instance.MusicianXpChanged += OnMusicianXpChanged;
			GameEvents.Instance.MusicianXpGained += OnMusicianXpGained;
		}
		else
		{
			GD.PushError("MusicianButton: GameEvents.Instance is null, Instrument signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
			GameEvents.Instance.InstrumentUnlocked -= OnInstrumentUnlocked;
			GameEvents.Instance.MusicianXpChanged -= OnMusicianXpChanged;
			GameEvents.Instance.MusicianXpGained -= OnMusicianXpGained;
		}
	}

	public override void _Ready()
	{
		Pressed += OnPressed;
		MouseEntered += OnMouseEntered;
		ApplyState();
	}

	public override bool _HasPoint(Vector2 point)
	{
		Rect2 hitArea = new Rect2(HitInset, 0f, Size.X - HitInset * 2f, Size.Y);
		return hitArea.HasPoint(point);
	}

	private void OnMouseEntered()
	{
		if (!Disabled)
		{
			GameEvents.Instance?.EmitInstrumentHovered(Instrument);
		}
	}

	private void OnPressed()
	{
		GameEvents.Instance?.EmitInstrumentSelected(Instrument);
	}

	private void OnInstrumentChanged(Instruments instrument)
	{
		_isSelected = instrument == Instrument;
		ApplyState();
	}

	private void OnInstrumentUnlocked(Instruments instrument)
	{
		if (instrument != Instrument)
		{
			return;
		}

		_isUnlocked = true;
		ApplyState();
	}

	private void OnMusicianXpChanged(Instruments instrument, int level, int xpInLevel, int xpToNextLevel)
	{
		if (instrument != Instrument || XpBar == null)
		{
			return;
		}

		XpBar.SetProgress(level, xpInLevel, xpToNextLevel);
	}

	private void OnMusicianXpGained(Instruments instrument, int amount)
	{
		if (instrument != Instrument || XpBar == null)
		{
			return;
		}

		XpBar.ShowGain(amount);
	}

	private void ApplyState()
	{
		Visible = _isUnlocked;
		Disabled = !_isUnlocked || _isSelected;
	}
}
