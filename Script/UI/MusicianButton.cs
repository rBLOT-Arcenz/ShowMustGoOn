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
		}
	}

	public override void _Ready()
	{
		Pressed += OnPressed;
		ApplyState();
		PlayIdle();
	}

	public override bool _HasPoint(Vector2 point)
	{
		Rect2 hitArea = new Rect2(HitInset, 0f, Size.X - HitInset * 2f, Size.Y);
		return hitArea.HasPoint(point);
	}

	private void PlayIdle()
	{
		if (Material is ShaderMaterial idleMaterial)
		{
			idleMaterial.SetShaderParameter("is_playing", true);
		}
	}

	private void OnPressed()
	{
		if (GameEvents.Instance == null)
		{
			return;
		}

		GameEvents.Instance.EmitInstrumentSelected(Instrument);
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

	private void ApplyState()
	{
		Disabled = !_isUnlocked || _isSelected;

		if (!_isUnlocked)
		{
			SetVisible(false);
			return;
		}
		else if (_isSelected)
		{
			//Selected
		}
		else
		{
			//Available;
		}
		SetVisible(true);
	}
}
