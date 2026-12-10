using Godot;
using Microsoft.VisualBasic;
using System;

[GlobalClass]
public partial class RythmSampleResource : Resource
{
	[Export] public float duration;
	[Export] public float[] notesTimings;
	[Export] public float noteSpeed = 1;

	public RythmSampleResource() : this(0, null, 0) { }

	public RythmSampleResource(float Duration, float[] NotesTimings, float NoteSpeed)
	{
		duration = Duration;
		notesTimings = NotesTimings ?? System.Array.Empty<float>();
		noteSpeed = NoteSpeed;
	}

	public float findNearestNotePreciseTiming(float timing)
	{
		float result = -1;
		float currentMinDifference = float.MaxValue;
		if (timing > duration)
		{
			timing = timing % duration;
		}

		for (int i = 0; i < notesTimings.Length; i++)
		{
			if (Mathf.Abs(timing - notesTimings[i]) < currentMinDifference)
			{
				currentMinDifference = Mathf.Abs(timing - notesTimings[i]);
				result = notesTimings[i];
			}
		}

		return result;
	}
}
