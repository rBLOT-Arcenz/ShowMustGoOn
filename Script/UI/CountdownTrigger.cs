using Godot;
using ShowMustGoOn.Core;

namespace ShowMustGoOn.UI;

[GlobalClass]
public partial class CountdownTrigger : Node
{
	[Export] public Countdown Countdown { get; private set; }

	[ExportGroup("Concert")]
	[Export] public string ConcertTitle { get; private set; } = "PRÉPAREZ-VOUS AU SHOW";
	[Export] public float ConcertDuration { get; private set; } = 5f;

	[ExportGroup("Music")]
	[Export] public string MusicTitle { get; private set; } = "PLACE AU NOUVEAU SON";
	[Export] public Godot.Collections.Array<float> MusicDurations { get; private set; } = new() { 9f, 4f };

	private int _music;

	public override void _EnterTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ConcertStarted += OnConcertStarted;
			GameEvents.Instance.MusicChanged += OnMusicChanged;
			GameEvents.Instance.MusicTransitionStarted += OnMusicTransitionStarted;
		}
		else
		{
			GD.PushError("CountdownTrigger: GameEvents.Instance is null, signals not connected");
		}
	}

	public override void _ExitTree()
	{
		if (GameEvents.Instance != null)
		{
			GameEvents.Instance.ConcertStarted -= OnConcertStarted;
			GameEvents.Instance.MusicChanged -= OnMusicChanged;
			GameEvents.Instance.MusicTransitionStarted -= OnMusicTransitionStarted;
		}
	}

	private void OnConcertStarted()
	{
		Countdown.Begin(ConcertTitle, ConcertDuration);
	}

	private void OnMusicChanged(int music)
	{
		_music = music;
	}

	private void OnMusicTransitionStarted()
	{
		int index = _music - 1;
		if (index < 0 || index >= MusicDurations.Count)
		{
			GD.PushError("CountdownTrigger: no duration for music " + _music);
			return;
		}

		Countdown.Begin(MusicTitle, MusicDurations[index]);
	}
}
