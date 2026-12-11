using Godot;
using ShowMustGoOn.Core;
using System.Collections.Generic;

public partial class RythmManager : Node
{
	MusicResource currentMusic;
	RythmSampleResource currentRythm;
	double currentTimer = 0;
	float timeForNoteToReachJudgement;
	int currentSpawnedIndex = 0;
	PackedScene notePackedScene;
	List<NoteMovement> notesToArrive = new List<NoteMovement>();
	Instruments currentlyPlayerInstrument = Instruments.Guitar;
	
	
	[Export] public Node2D fmodManager;


	[Export] float startTimer = 1f;
	[Export] public Node2D noteSpawn;
	[Export] public Node2D noteLine;
	[Export] public string noteRessource = "res://Scene/BasicNote.tscn";
	[Export] Godot.Collections.Dictionary<Judgement, float> judgementsTimings;
	[Export] public string debugMusicPath = "res://Sample/TestSample.tres";
	[Export] public bool debugMode = true;
	[Export] public bool useTwoInputs = false;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		notePackedScene = GD.Load<PackedScene>(noteRessource);

		// Test

		if (debugMode)
		{
            currentMusic = GD.Load<MusicResource>(debugMusicPath);
			fmodManager.Call("ChangeInstrumentLevel", 3);
        }

		//

		judgementsTimings = MetricsResourceHolder.metrics.judgementsTimings;

		currentTimer = -startTimer;
		timeForNoteToReachJudgement = Mathf.Abs(noteSpawn.Position.X - noteLine.Position.X) / currentMusic.noteSpeed;
	}

	public void ChangeRythm(Instruments instru)
	{

	}

	public override void _PhysicsProcess(double delta)
	{
		currentTimer += delta;

		foreach (NoteMovement nm in notesToArrive)
		{
			nm.perfectTiming -= (float)delta;
		}

		if (notesToArrive.Count > 0)
		{
			NoteMovement nm = notesToArrive[0];

			if (nm.perfectTiming < 0 - judgementsTimings[Judgement.Good])
			{
				GameEvents.Instance.EmitNoteJudged(Judgement.Miss);
				DestroyNoteZero();
			}

			else if (Input.IsActionJustPressed("rythmPress_1") || Input.IsActionJustPressed("rythmPress_2"))
			{
				bool rightInput = true;
				if (Input.IsActionJustPressed("rythmPress_1")) { rightInput = false; }

				if (IsGoodTiming(nm, Judgement.Perfect, rightInput))
				{
					fmodManager.Call("PlayPerfectSound");

                    GameEvents.Instance.EmitNoteJudged(Judgement.Perfect);
					DestroyNoteZero();
				}
				else if (IsGoodTiming(nm, Judgement.Good, rightInput))
				{
					GameEvents.Instance.EmitNoteJudged(Judgement.Good);
					DestroyNoteZero();
				}
				else if (IsGoodTiming(nm, Judgement.Miss, rightInput))
				{
					GameEvents.Instance.EmitNoteJudged(Judgement.Miss);
					DestroyNoteZero();
				}
			}
		}
		
		if (currentTimer >= currentRythm.duration)
		{
			currentTimer = 0;
			currentSpawnedIndex = 0;
		}

		if (currentSpawnedIndex < currentRythm.notesTimings.Length)
		{
			if (currentTimer >= currentRythm.notesTimings[currentSpawnedIndex])
			{
				SpawnNote();
				currentSpawnedIndex++;
			}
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
		noteInstance.Init(currentMusic.noteSpeed, timeForNoteToReachJudgement, useTwoInputs);
	}
}

public enum Judgement
{
	Perfect,
	Good,
	Miss
}
