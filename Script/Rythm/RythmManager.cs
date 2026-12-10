using Godot;
using ShowMustGoOn.Core;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;

public partial class RythmManager : Node
{
	RythmSampleResource currentRythm;
	double currentTimer = 0;
	float timeForNoteToReachJudgement;
	int currentSpawnedIndex = 0;
	PackedScene notePackedScene;
	List<NoteMovement> notesToArrive = new List<NoteMovement>();

	[Export] float startTimer = 1f;
	[Export] public Node2D noteSpawn;
	[Export] public Node2D noteLine;
	[Export] public string noteRessource = "res://Scene/BasicNote.tscn";
	[Export] Godot.Collections.Dictionary<Judgement, float> judgementsTimings;
	[Export] public string debugSamplePath = "res://Sample/TestSample.tres";
	[Export] public bool debugMode = true;
	[Export] public bool useTwoInputs = true;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		notePackedScene = GD.Load<PackedScene>(noteRessource);

		// Test
		currentRythm = GD.Load<RythmSampleResource>(debugSamplePath);
		//

		judgementsTimings = MetricsResourceHolder.metrics.judgementsTimings;

		currentTimer = -startTimer;
		timeForNoteToReachJudgement = Mathf.Abs(noteSpawn.Position.X - noteLine.Position.X) / currentRythm.noteSpeed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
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
		noteInstance.Init(currentRythm.noteSpeed, timeForNoteToReachJudgement);
	}
}

public enum Judgement
{
	Perfect,
	Good,
	Miss
}
