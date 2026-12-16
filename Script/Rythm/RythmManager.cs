using FMOD;
using Godot;
using ShowMustGoOn.Core;
using ShowMustGoOn.Economy;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

public partial class RythmManager : Node
{
	MusicResource currentMusic;
	RythmSampleResource currentRythm;
	double currentTimer = 0;
	float timeForNoteToReachJudgement;
	int currentSpawnedIndex = 0;
	PackedScene notePackedScene;
	PackedScene debugNotePackedScene;
	List<NoteMovement> notesToArrive = new List<NoteMovement>();
	Instruments currentlyPlayerInstrument;
	double elapsedTimeInCurrentMusic = 0;
	int currentMusicId = 0;
	bool inTransition = false;
	bool musicLaunched = false;
	
	
	public Node fmodManager;


	[Export] float startTimer = 5f;
	[Export] public Node2D noteSpawn;
	[Export] public Node2D noteLine;
	[Export] public string noteRessource = "res://Scene/BasicNote.tscn";
	Godot.Collections.Dictionary<Judgement, float> judgementsTimings;
	[Export] public Godot.Collections.Array<MusicResource> musics = new Godot.Collections.Array<MusicResource>();
	Dictionary<int, int> musicLevels = new Dictionary<int, int> 
	{
		{0, 1},
		{1, 3},
		{2, 5}
	};
	[Export] public bool debugMode = true;
	[Export] public bool useTwoInputs = false;
	[Export] public string debugNoteResource = "res://Script/Rythm/DebugRythmPlaceholder.tscn";
	[Export] public AudioStreamPlayer2D perfectPlayer;
	[Export] public AudioStreamPlayer2D goodPlayer;

	public Dictionary<int, float> transitionTimeBetweenMusics = new Dictionary<int, float>
	{
		{1, 12},
		{2, 6.8582f}
	};

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		fmodManager = GetNode("/root/FmodManager");

		GameEvents.Instance.InstrumentChanged += OnInstrumentChanged;
		GameEvents.Instance.MusicChanged += ChangeMusic;
		GameEvents.Instance.MusicianLevelChanged += InstrumentLevelUp;
		GameEvents.Instance.InstrumentUnlocked += InstrumentUnlocked;
		GameEvents.Instance.ConcertStarted += LaunchConcert;
		GameEvents.Instance.ComboChanged += onComboChanged;
		notePackedScene = GD.Load<PackedScene>(noteRessource);
		debugNotePackedScene = GD.Load<PackedScene>(debugNoteResource);
		currentMusic = musics[0];

		// Test

		if (debugMode)
		{
			fmodManager.Call("ChangeUnlockInstrumentLevel", 3);
			fmodManager.Call("ChangeGuitarLevel", 3);
			fmodManager.Call("ChangeBassLevel", 2);
			fmodManager.Call("ChangeSynthLevel", 2);
			fmodManager.Call("ChangeDrumsLevel", 2);
		}

		//

		judgementsTimings = MetricsResourceHolder.metrics.judgementsTimings;
	}

	public override void _ExitTree()
	{
		GameEvents.Instance.InstrumentChanged -= OnInstrumentChanged;
		GameEvents.Instance.MusicChanged -= ChangeMusic;
		GameEvents.Instance.MusicianLevelChanged -= InstrumentLevelUp;
		GameEvents.Instance.InstrumentUnlocked -= InstrumentUnlocked;
		GameEvents.Instance.ConcertStarted -= LaunchConcert;
		GameEvents.Instance.ComboChanged -= onComboChanged;
	}

	public void onComboChanged(int streak, ComboTier tier, ComboTier nextTier)
	{
		if (tier.Multiplier >= 5)
		{
			fmodManager.Call("ChangeGuitarLevel", musicLevels[currentMusicId] + 1);
			fmodManager.Call("ChangeDrumsLevel", musicLevels[currentMusicId] + 1);
			fmodManager.Call("ChangeBassLevel", musicLevels[currentMusicId] + 1);
			fmodManager.Call("ChangeSynthLevel", musicLevels[currentMusicId] + 1);
		}
		else
		{
			fmodManager.Call("ChangeGuitarLevel", musicLevels[currentMusicId]);
			fmodManager.Call("ChangeDrumsLevel", musicLevels[currentMusicId]);
			fmodManager.Call("ChangeBassLevel", musicLevels[currentMusicId]);
			fmodManager.Call("ChangeSynthLevel", musicLevels[currentMusicId]);
		}
	}

	public void InstrumentUnlocked(Instruments instruments)
	{
		fmodManager.Call("ChangeUnlockInstrumentLevel", (int)instruments);

	}

	public void InstrumentLevelUp(Instruments instrument, int level)
	{
		return;
		switch (instrument)
		{
			case Instruments.Guitar:
				fmodManager.Call("ChangeGuitarLevel", musicLevels[currentMusicId] + 1);
				break;
			case Instruments.Drums:
				fmodManager.Call("ChangeDrumsLevel", musicLevels[currentMusicId] + 1);
				break;
			case Instruments.Bass:
				fmodManager.Call("ChangeBassLevel", musicLevels[currentMusicId] + 1);
				break;
			case Instruments.Synth:
				fmodManager.Call("ChangeSynthLevel", musicLevels[currentMusicId] + 1);
				break;

		}
	}

	public async void ChangeMusic(int music)
	{
		currentMusicId = music;
		currentSpawnedIndex = 0;

		fmodManager.Call("ChangeGuitarLevel", musicLevels[currentMusicId]);
		fmodManager.Call("ChangeDrumsLevel", musicLevels[currentMusicId]);
		fmodManager.Call("ChangeBassLevel", musicLevels[currentMusicId]);
		fmodManager.Call("ChangeSynthLevel", musicLevels[currentMusicId]);

		if (notesToArrive.Count > 0)
		{
			currentTimer = -transitionTimeBetweenMusics[music] - (notesToArrive[notesToArrive.Count - 1].perfectTiming * 1.1) + timeForNoteToReachJudgement;
			await Task.Delay((int)(notesToArrive[notesToArrive.Count - 1].perfectTiming * 1000));
		}
		else
		{
			currentTimer = -transitionTimeBetweenMusics[music] + timeForNoteToReachJudgement;
		}

		inTransition = true;
		elapsedTimeInCurrentMusic = 0;

		GameEvents.Instance.EmitMusicTransitionStarted();

		fmodManager.Call("ChangeMusic", music);
		foreach (NoteMovement nm in notesToArrive)
		{
			nm.QueueFree();
		}
		notesToArrive.Clear();

		currentMusic = musics[music];
		currentRythm = currentMusic.instrumentsSample[currentlyPlayerInstrument];
		timeForNoteToReachJudgement = Mathf.Abs(noteSpawn.Position.X - noteLine.Position.X) / currentMusic.noteSpeed;

		await Task.Delay((int)(Math.Abs(currentTimer) * 1000));

		inTransition = false;
		elapsedTimeInCurrentMusic = 0;
	}

	public void OnInstrumentChanged(Instruments instru)
	{
		ChangeRythm(instru);
	}
	public void ChangeRythm(Instruments instru, bool start = false)
	{
		if(!start)
		{
			if (instru == currentlyPlayerInstrument)
			{
				return;
			}
		}

		currentlyPlayerInstrument = instru;
		fmodManager.Call("ChangeCurrentSelectedInstrument", (int)currentlyPlayerInstrument);
		currentRythm = currentMusic.instrumentsSample[instru];
		if (!start)
		{
			//GD.Print(currentTimer + "%" + currentRythm.duration + "=" + currentTimer % currentRythm.duration);
			//GD.Print(elapsedTimeInCurrentMusic + "%" + currentRythm.duration + "=" + elapsedTimeInCurrentMusic % currentRythm.duration);
			if (!inTransition)
			{
				currentTimer = elapsedTimeInCurrentMusic % currentRythm.duration;
				currentSpawnedIndex = currentRythm.findNextNoteId(currentTimer);
			}
			
		}
		else
		{
			currentTimer = -startTimer;
		}
	}

	void LaunchConcert()
	{
		musicLaunched = true;
		timeForNoteToReachJudgement = Mathf.Abs(noteSpawn.Position.X - noteLine.Position.X) / currentMusic.noteSpeed;
		ChangeRythm(Instruments.Guitar, true);
		LaunchMusic();
	}

	async void LaunchMusic()
	{
		await Task.Delay((int)(Math.Abs(currentTimer) * 1000));
		elapsedTimeInCurrentMusic = 0;
		await Task.Delay((int)(timeForNoteToReachJudgement * 1000 * 0.9));
		//GD.Print("SAUCISSE");
		fmodManager.Call("PlayMusic");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (musicLaunched)
		{
			//GD.Print(elapsedTimeInCurrentMusic + " " + currentTimer + " " + currentRythm.notesTimings[currentRythm.findNextNoteId(currentTimer)]);
			if (currentTimer >= 0)
				currentTimer = (currentTimer + delta) % currentRythm.duration;
			else
				currentTimer += delta;
			elapsedTimeInCurrentMusic += delta;

			foreach (NoteMovement nm in notesToArrive)
			{
				nm.perfectTiming -= (float)delta;
			}

			if (notesToArrive.Count > 0)
			{
				NoteMovement nm = notesToArrive[0];

				if (nm.perfectTiming < 0 - judgementsTimings[Judgement.Good])
				{
					GameEvents.Instance.EmitNoteJudged(Judgement.Miss, nm.instrument);
					DestroyNoteZero();
				}

				else if (Input.IsActionJustPressed("rythmPress_1") || Input.IsActionJustPressed("rythmPress_2"))
				{
					bool rightInput = true;
					if (Input.IsActionJustPressed("rythmPress_1")) { rightInput = false; }

					if (IsGoodTiming(nm, Judgement.Perfect, rightInput))
					{
						fmodManager.Call("PlayPerfectSound");

						perfectPlayer.Play();
						(perfectPlayer.GetStreamPlayback() as AudioStreamPlaybackInteractive).SwitchToClip(currentMusicId);

						GameEvents.Instance.EmitNoteJudged(Judgement.Perfect, nm.instrument);
						DestroyNoteZero();
					}
					else if (IsGoodTiming(nm, Judgement.Good, rightInput))
					{
						fmodManager.Call("PlayGoodSound");

						goodPlayer.Play();
						(goodPlayer.GetStreamPlayback() as AudioStreamPlaybackInteractive).SwitchToClip(currentMusicId);

						GameEvents.Instance.EmitNoteJudged(Judgement.Good, nm.instrument);
						DestroyNoteZero();
					}
					else if (IsGoodTiming(nm, Judgement.Miss, rightInput))
					{
						GameEvents.Instance.EmitNoteJudged(Judgement.Miss, nm.instrument);
						DestroyNoteZero();
					}
				}
			}
		

			if (currentSpawnedIndex < currentRythm.notesTimings.Length /*&& currentTimer <= currentRythm.notesTimings[currentRythm.notesTimings.Length-1]*/)
			{
				if (currentSpawnedIndex < currentRythm.notesTimings.Length - 1)
				{
					if (currentTimer >= currentRythm.notesTimings[currentSpawnedIndex] && currentTimer < currentRythm.notesTimings[currentSpawnedIndex + 1])
					{
						SpawnNote();
						currentSpawnedIndex++;
					}
				}
				else
				{
					if (currentTimer >= currentRythm.notesTimings[currentSpawnedIndex])
					{
						SpawnNote();
						currentSpawnedIndex++;
					}
				}
			}

			if (currentTimer >= currentRythm.notesTimings[currentRythm.notesTimings.Length - 1])
			{
				currentSpawnedIndex = 0;
			}


			// Test
			if (debugMode)
			{
				//if (Input.IsActionJustPressed("debug_next_musician")) { ChangeRythm(currentlyPlayerInstrument + 1, false); }
				if (Input.IsActionJustPressed("debug_next_musician")) { ChangeMusic(1); }
				if (Input.IsActionJustPressed("debug_previous_musician")) { ChangeRythm(currentlyPlayerInstrument - 1, false); }
			}
			//

		}

	}

	bool IsGoodTiming(NoteMovement nm, Judgement judgement, bool isRightInput)
	{
		return (Mathf.Abs(nm.perfectTiming) < judgementsTimings[judgement]) && (!useTwoInputs || (useTwoInputs && (isRightInput == nm.isRightNote)));
	}

	void DestroyNote(NoteMovement nm)
	{
		notesToArrive.Remove(nm);
		nm.QueueFree();
	}

	void DestroyNoteZero()
	{
		notesToArrive[0].QueueFree();
		notesToArrive.RemoveAt(0);
	}

	void SpawnNote()
	{
		NoteMovement noteInstance = notePackedScene.Instantiate() as NoteMovement;
		noteSpawn.AddChild(noteInstance);
		notesToArrive.Add(noteInstance);
		noteInstance.Init(currentMusic.noteSpeed, timeForNoteToReachJudgement, useTwoInputs, currentlyPlayerInstrument);
	}
}

public enum Judgement
{
	Perfect,
	Good,
	Miss
}

public enum Instruments
{
	Guitar,
	Drums,
	Bass,
	Synth
}
